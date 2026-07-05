import { useEffect, useState } from 'react';
import {
  fetchPatientsByIds,
  getAppointmentValue,
  getAuthHeaders,
} from '../../services/doctorDashboardService.jsx';
import {
  createSpecialAppointment,
  fetchMonthlyAppointmentsByProfessional,
  fetchProfessionalAgenda,
} from '../../services/appointmentService';
import { getAuthToken } from '../../services/authStorageService';
import { flattenCalendarAppointments, mapCalendarAppointment } from './helpers';

export default function useDoctorCalendar({
  professionalData,
  user,
  specialtiesList,
  patients,
}) {
  const [doctorCalendarDate, setDoctorCalendarDate] = useState(new Date());
  const [doctorCalendarMonth, setDoctorCalendarMonth] = useState(new Date());
  const [doctorCalendarAppointments, setDoctorCalendarAppointments] = useState([]);
  const [doctorCalendarAgenda, setDoctorCalendarAgenda] = useState([]);
  const [loadingDoctorCalendar, setLoadingDoctorCalendar] = useState(false);
  const [doctorCalendarError, setDoctorCalendarError] = useState('');
  const [isCreatingCalendarBlock, setIsCreatingCalendarBlock] = useState(false);
  const [calendarReloadKey, setCalendarReloadKey] = useState(0);

  useEffect(() => {
    const professionalId = Number(
      professionalData?.professionalId
      ?? professionalData?.ProfessionalId
      ?? user?.professionalId
      ?? user?.ProfessionalId,
    );
    const token = getAuthToken();

    if (!Number.isFinite(professionalId) || !token) {
      setDoctorCalendarAppointments([]);
      setLoadingDoctorCalendar(false);
      setDoctorCalendarError('');
      return;
    }

    let isMounted = true;
    const year = doctorCalendarMonth.getFullYear();
    const month = doctorCalendarMonth.getMonth() + 1;
    const headers = getAuthHeaders();

    setLoadingDoctorCalendar(true);
    setDoctorCalendarError('');

    Promise.all([
      fetchMonthlyAppointmentsByProfessional(professionalId, year, month, token),
      fetchProfessionalAgenda(professionalId, token),
    ])
      .then(async ([data, agenda]) => {
        const currentMonthAppointments = flattenCalendarAppointments(data);

        const patientsById = await fetchPatientsByIds(
          currentMonthAppointments
            .map((appointment) => getAppointmentValue(appointment, 'patientId'))
            .filter((patientId) => Number(patientId) > 0),
          headers,
          patients,
        );
        const mappedAppointments = currentMonthAppointments.map((appointment) => (
          mapCalendarAppointment(appointment, professionalData, specialtiesList, patientsById)
        ));

        if (isMounted) {
          setDoctorCalendarAppointments(mappedAppointments);
          setDoctorCalendarAgenda(Array.isArray(agenda) ? agenda : []);
        }
      })
      .catch((error) => {
        if (isMounted) {
          setDoctorCalendarAppointments([]);
          setDoctorCalendarAgenda([]);
          setDoctorCalendarError(error.message || 'No se pudieron cargar los turnos del mes.');
        }
      })
      .finally(() => {
        if (isMounted) {
          setLoadingDoctorCalendar(false);
        }
      });

    return () => {
      isMounted = false;
    };
  }, [professionalData, user, specialtiesList, doctorCalendarMonth, patients, calendarReloadKey]);

  const handleDoctorCalendarMonthChange = (date) => {
    setDoctorCalendarMonth((prev) => {
      if (
        prev.getFullYear() === date.getFullYear()
        && prev.getMonth() === date.getMonth()
      ) {
        return prev;
      }

      return date;
    });
  };

  const handleCreateCalendarBlock = async ({ startAt, endAt, reason }) => {
    const professionalId = Number(
      professionalData?.professionalId
      ?? professionalData?.ProfessionalId
      ?? user?.professionalId
      ?? user?.ProfessionalId,
    );
    const token = getAuthToken();

    if (!Number.isFinite(professionalId) || !token) {
      throw new Error('No se pudo identificar al profesional logueado.');
    }

    try {
      setIsCreatingCalendarBlock(true);
      await createSpecialAppointment({
        professionalId,
        startAt,
        endAt,
        reason,
      }, token);
      setCalendarReloadKey((current) => current + 1);
    } finally {
      setIsCreatingCalendarBlock(false);
    }
  };

  return {
    doctorCalendarDate,
    setDoctorCalendarDate,
    doctorCalendarAppointments,
    doctorCalendarAgenda,
    loadingDoctorCalendar,
    doctorCalendarError,
    handleDoctorCalendarMonthChange,
    handleCreateCalendarBlock,
    isCreatingCalendarBlock,
  };
}
