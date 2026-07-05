import { useMemo, useRef, useState } from 'react';
import { fetchProfessionalsByIds } from '../services/accountService';
import { fetchActiveAppointmentsByPatient } from '../services/appointmentService';
import { getAuthToken } from '../services/authStorageService';
import { createPayment, getPaymentDetails } from '../services/clinicService';

const levelLabels = {
  Bronze: 'Bronce',
  Silver: 'Plata',
  Gold: 'Oro',
  Platinum: 'Platino',
  bronze: 'Bronce',
  silver: 'Plata',
  gold: 'Oro',
  platinum: 'Platino',
};

const formatLevel = (level) => levelLabels[level] ?? level ?? 'Sin nivel';

const getValue = (source, ...keys) => {
  for (const key of keys) {
    if (source?.[key] !== undefined && source?.[key] !== null) {
      return source[key];
    }
  }

  return undefined;
};

const getPatientDisplayName = (patient) => (
  `${patient?.name ?? patient?.Name ?? ''} ${patient?.surname ?? patient?.Surname ?? ''}`.trim()
  || patient?.email
  || patient?.Email
  || 'Paciente'
);

const todayDateKey = () => {
  const today = new Date();
  return `${today.getFullYear()}-${String(today.getMonth() + 1).padStart(2, '0')}-${String(today.getDate()).padStart(2, '0')}`;
};

const hasExplicitTimezone = (value) => /(?:Z|[+-]\d{2}:?\d{2})$/i.test(value);

const parseAppointmentDateTime = (value) => {
  if (!value) {
    return new Date(NaN);
  }

  if (value instanceof Date) {
    return value;
  }

  if (typeof value === 'string' && value.includes('T') && !hasExplicitTimezone(value)) {
    return new Date(`${value}Z`);
  }

  return new Date(value);
};

const getDateKey = (value) => {
  if (!value) {
    return '';
  }

  const date = parseAppointmentDateTime(value);

  if (Number.isNaN(date.getTime())) {
    return '';
  }

  return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
};

const getProfessionalName = (professional) => {
  const name = professional?.fullName
    ?? professional?.FullName
    ?? `${professional?.name ?? professional?.Name ?? ''} ${professional?.surname ?? professional?.Surname ?? ''}`.trim();

  return name || 'Profesional asignado';
};

const getProfessionalSpecialty = (professional) => (
  professional?.specialityName
  ?? professional?.SpecialityName
  ?? professional?.specialtyName
  ?? professional?.SpecialtyName
  ?? professional?.disciplineName
  ?? professional?.DisciplineName
  ?? 'Especialidad a confirmar'
);

const normalizeAppointment = (appointment, patient, professional) => {
  const id = getValue(appointment, 'id', 'Id', 'appointmentId', 'AppointmentId');
  const professionalId = Number(getValue(appointment, 'professionalId', 'ProfessionalId'));
  const patientId = Number(getValue(appointment, 'patientId', 'PatientId') ?? patient?.patientId ?? patient?.PatientId ?? patient?.id);

  return {
    id,
    appointmentId: id,
    patientId,
    patientName: getPatientDisplayName(patient),
    patientEmail: patient?.email ?? patient?.Email ?? '',
    professionalId,
    professionalName: professional ? getProfessionalName(professional) : 'Profesional asignado',
    specialty: professional ? getProfessionalSpecialty(professional) : 'Especialidad a confirmar',
    clinicId: getValue(appointment, 'clinicId', 'ClinicId'),
    startAt: getValue(appointment, 'startAt', 'StartAt'),
    endAt: getValue(appointment, 'endAt', 'EndAt'),
    asistence: Boolean(getValue(appointment, 'asistence', 'Asistence')),
  };
};

const normalizePaymentDetails = (data, appointment) => {
  const amount = Number(
    getValue(data, 'price', 'Price', 'appointmentAmount', 'AppointmentAmount')
    ?? appointment?.appointmentAmount
    ?? 0
  );
  const rawDiscount = Number(getValue(data, 'discount', 'Discount') ?? 0);
  const discount = rawDiscount > 0 && rawDiscount <= 100
    ? amount * (rawDiscount / 100)
    : rawDiscount;
  const finalPrice = Number(getValue(data, 'finalPrice', 'FinalPrice', 'amount', 'Amount') ?? (amount - discount));

  return {
    appointment,
    patientLevel: formatLevel(getValue(data, 'patientLevel', 'PatientLevel', 'level', 'Level')),
    isFree: Boolean(getValue(data, 'isFree', 'IsFree') ?? finalPrice <= 0),
    price: finalPrice,
    discount,
    discountPercentage: rawDiscount,
    originalPrice: amount,
  };
};

export default function useSecretaryPayment({ patients = [], storedUser, triggerAlert } = {}) {
  const [patientId, setPatientId] = useState('');
  const [appointments, setAppointments] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const [selectedAppointment, setSelectedAppointment] = useState(null);
  const [paymentDetails, setPaymentDetails] = useState(null);
  const [isConfirmingPayment, setIsConfirmingPayment] = useState(false);
  const [paymentSuccess, setPaymentSuccess] = useState('');
  const confirmingPaymentRef = useRef(false);

  const selectedPatient = useMemo(
    () => patients.find(patient => String(patient.id) === String(patientId)) ?? null,
    [patients, patientId]
  );

  const searchAppointments = async (nextPatientId = patientId) => {
    const patient = patients.find(item => String(item.id) === String(nextPatientId));

    setPatientId(nextPatientId);
    setSelectedAppointment(null);
    setPaymentDetails(null);
    setPaymentSuccess('');

    if (!patient) {
      setAppointments([]);
      setError('Seleccioná un paciente para consultar sus turnos.');
      return;
    }

    try {
      setLoading(true);
      setError('');

      const token = getAuthToken();
      const resolvedPatientId = Number(patient.patientId ?? patient.PatientId ?? patient.id);
      const activeAppointments = await fetchActiveAppointmentsByPatient(resolvedPatientId, token);
      const pendingPaymentAppointments = (Array.isArray(activeAppointments) ? activeAppointments : [])
        .filter(appointment => getDateKey(getValue(appointment, 'startAt', 'StartAt')) === todayDateKey());
      const professionalIds = [
        ...new Set(pendingPaymentAppointments
          .map(appointment => Number(getValue(appointment, 'professionalId', 'ProfessionalId')))
          .filter(Number.isFinite)),
      ];
      let professionalsById = {};

      if (professionalIds.length > 0) {
        const professionalsResponse = await fetchProfessionalsByIds(professionalIds);
        const professionals = Array.isArray(professionalsResponse)
          ? professionalsResponse
          : (professionalsResponse?.data ?? professionalsResponse?.Data ?? []);

        professionalsById = Object.fromEntries(
          professionals.map(professional => [
            Number(professional.professionalId ?? professional.ProfessionalId ?? professional.id ?? professional.Id),
            professional,
          ])
        );
      }

      setAppointments(pendingPaymentAppointments.map(appointment => {
        const professionalId = Number(getValue(appointment, 'professionalId', 'ProfessionalId'));
        return normalizeAppointment(appointment, patient, professionalsById[professionalId]);
      }));
    } catch (requestError) {
      setAppointments([]);
      setError(requestError.message || 'No se pudieron cargar los turnos del paciente.');
    } finally {
      setLoading(false);
    }
  };

  const selectAppointment = async (appointment) => {
    setSelectedAppointment(appointment);
    setPaymentDetails(null);
    setPaymentSuccess('');

    try {
      setLoading(true);
      setError('');
      const token = getAuthToken();

      const details = await getPaymentDetails(appointment.id, token);
      setPaymentDetails(normalizePaymentDetails(details, appointment));
    } catch (requestError) {
      setError(requestError.message || 'No se pudo obtener el detalle del pago.');
    } finally {
      setLoading(false);
    }
  };

  const confirmPayment = async () => {
    if (confirmingPaymentRef.current) {
      return;
    }

    if (!selectedAppointment || !paymentDetails) {
      setError('Seleccioná un turno para pagar.');
      return;
    }

    const clinicId = Number(
      selectedAppointment.clinicId
      ?? selectedAppointment.ClinicId
      ?? storedUser?.clinicId
      ?? storedUser?.ClinicId
      ?? 1
    );

    const payload = {
      patientId: Number(selectedAppointment.patientId ?? selectedAppointment.PatientId ?? selectedPatient?.id),
      professionalId: Number(selectedAppointment.professionalId ?? selectedAppointment.ProfessionalId),
      clinicId,
      appointmentId: selectedAppointment.appointmentId ?? selectedAppointment.AppointmentId ?? selectedAppointment.id,
      appointmentAmount: Number(paymentDetails.originalPrice ?? paymentDetails.price ?? 0),
      createdAt: new Date().toISOString(),
    };

    try {
      confirmingPaymentRef.current = true;
      setIsConfirmingPayment(true);
      setError('');

      await createPayment(payload, getAuthToken());

      setAppointments(currentAppointments => currentAppointments.filter(appointment => (
        String(appointment.id) !== String(payload.appointmentId)
      )));
      setSelectedAppointment(null);
      setPaymentDetails(null);
      setPaymentSuccess('Pago confirmado correctamente.');
      triggerAlert?.('Pago confirmado correctamente.');
    } catch (requestError) {
      setError(requestError.message || 'No se pudo confirmar el pago.');
    } finally {
      confirmingPaymentRef.current = false;
      setIsConfirmingPayment(false);
    }
  };

  return {
    patientId,
    setPatientId,
    selectedPatient,
    appointments,
    loading,
    error,
    selectedAppointment,
    paymentDetails,
    isConfirmingPayment,
    paymentSuccess,
    setError,
    searchAppointments,
    selectAppointment,
    confirmPayment,
  };
}
