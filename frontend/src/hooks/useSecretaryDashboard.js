import { useCallback, useEffect, useState } from 'react';
import { clearAuthSession } from '../services/authStorageService';
import { deleteCurrentUserAccount } from '../services/accountService';
import useSecretaryPatients from './useSecretaryPatients';
import useSecretaryAppointments from './useSecretaryAppointments';
import useSecretaryAvailability from './useSecretaryAvailability';
import useSecretaryDirectory from './useSecretaryDirectory';
import {
  months,
  getAuthToken,
  getStoredUser,
  appointmentDisciplineMap,
  appointmentBaseUrl,
  getTomorrowDateInput,
  parseDateInput,
  toDateInput,
  appointmentsOverlap,
  isAppointmentStillActive,
  formatReservedRange,
  getApiErrorMessage,
} from '../services/secretaryDashboardService';

export default function useSecretaryDashboard() {
  const [storedUser, setStoredUser] = useState(getStoredUser);
  const userName = storedUser?.name ?? storedUser?.email ?? 'Secretaria';
  const [currentView, setCurrentView] = useState('dashboard');
  const [alert, setAlert] = useState(null);
  const [appointmentData, setAppointmentData] = useState({
    date: getTomorrowDateInput(),
    startTime: '',
    durationMinutes: '30',
    patientLevel: 'Inicial'
  });
  const [isReservingAppointment, setIsReservingAppointment] = useState(false);
  const [isDeletingOwnAccount, setIsDeletingOwnAccount] = useState(false);
  const [selectedPatientActiveAppointments, setSelectedPatientActiveAppointments] = useState([]);

  const triggerAlert = useCallback((message, type = 'success') => {
    setAlert({ message, type });
    setTimeout(() => setAlert(null), 5000);
  }, []);
  const {
    patients,
    searchPatientQuery,
    setSearchPatientQuery,
    showPatientResults,
    setShowPatientResults,
    selectedPatient,
    setSelectedPatient,
    showNewPatientForm,
    setShowNewPatientForm,
    newPatientData,
    newPatientErrors,
    searchedPatients,
    updateNewPatientField,
    handlePatientSearchFocus,
    handlePatientSearchChange,
    handlePatientSelect,
    handleCreatePatientSubmit,
  } = useSecretaryPatients(triggerAlert);
  const {
    specialtiesList,
    doctorsList,
    selectedSpecialtyId,
    selectedSpecialityId,
    selectedDoctorId,
    setSelectedDoctorId,
    filteredSpecialities,
    filteredDoctors,
    selectedDoctor,
    selectedDiscipline,
    selectedSpeciality,
    handleSpecialtyChange,
    handleSpecialityChange,
  } = useSecretaryDirectory(triggerAlert);

  const {
    appointments,
    selectedMonthIndex,
    selectedYear,
    appointmentFilters,
    appliedAppointmentFilters,
    handleFilterModeChange,
    handleFilterFieldChange,
    handleApplyFilters,
    handleClearFilters,
    filterNotice,
    handleMonthPrev,
    handleMonthNext,
    loadAppointments,
    handleMarkAttendance,
    handleCancelAppointment,
    handleRescheduleAppointment,
    isProcessingAppointment,
  } = useSecretaryAppointments(specialtiesList, triggerAlert);
  const { availableTimes, professionalAgenda, monthAvailability, isLoadingAvailability, setAvailabilityMonthDate, refreshAvailability } = useSecretaryAvailability({
    selectedDoctorId,
    selectedSpecialtyId,
    appointmentData,
    setAppointmentData,
    triggerAlert,
  });

  const handleLogout = () => {
    clearAuthSession();
    window.location.href = '/login';
  };

  useEffect(() => {
    const patientId = Number(selectedPatient?.id);
    const token = getAuthToken();

    if (!Number.isFinite(patientId) || !token) {
      setSelectedPatientActiveAppointments([]);
      return undefined;
    }

    const controller = new AbortController();

    fetch(`${appointmentBaseUrl()}/patients/${patientId}/appointments`, {
      headers: {
        Authorization: `Bearer ${token}`
      },
      signal: controller.signal,
    })
      .then(response => (response.ok ? response.json() : []))
      .then(data => {
        const appointments = Array.isArray(data) ? data : [];
        setSelectedPatientActiveAppointments(appointments.filter(appointment => isAppointmentStillActive(appointment)));
      })
      .catch(error => {
        if (error.name !== 'AbortError') {
          setSelectedPatientActiveAppointments([]);
        }
      });

    return () => controller.abort();
  }, [selectedPatient]);

  const handleSidebarNavigation = (view) => {
    if (view === 'patients') {
      setCurrentView('profile');
      return;
    }

    if (view === 'settings' || view === 'patient-search' || view === 'calendar' || view === 'payments') {
      setCurrentView(view);
      return;
    }

    setCurrentView('dashboard');
  };

  const handleRegisterAppointment = async (e) => {
    e.preventDefault();
    if (isReservingAppointment) {
      return;
    }

    let patientToReserve = selectedPatient;
    if (!patientToReserve && searchPatientQuery.trim() !== '') {
      const normalizedQuery = searchPatientQuery.trim().toLowerCase();
      patientToReserve = patients.find(patient => (
        patient.name.toLowerCase() === normalizedQuery ||
        patient.email?.toLowerCase() === normalizedQuery
      ));

      if (patientToReserve) {
        setSelectedPatient(patientToReserve);
        setSearchPatientQuery(patientToReserve.name);
        setShowPatientResults(false);
      }
    }

    if (!patientToReserve) {
      triggerAlert('Por favor busque y seleccione un paciente o cree uno nuevo.', 'danger');
      return;
    }
    if (!selectedSpecialityId) {
      triggerAlert('Por favor seleccione una especialidad.', 'danger');
      return;
    }
    const doc = doctorsList.find(d => d.id === selectedDoctorId);
    if (!doc) {
      triggerAlert('Doctor no válido.', 'danger');
      return;
    }

    const discipline = appointmentDisciplineMap[selectedSpecialtyId];
    if (!discipline) {
      triggerAlert('Disciplina no soportada por el microservicio de turnos.', 'danger');
      return;
    }

    if (!appointmentData.startTime) {
      triggerAlert('No hay horarios disponibles para ese profesional en la fecha elegida.', 'danger');
      return;
    }

    const startAtDate = new Date(`${appointmentData.date}T${appointmentData.startTime}:00`);
    const endAtDate = new Date(startAtDate);
    endAtDate.setMinutes(endAtDate.getMinutes() + Number(appointmentData.durationMinutes));
    const startAt = startAtDate.toISOString();
    const endAt = endAtDate.toISOString();
    const patientId = Number(patientToReserve.id);
    const professionalId = Number(doc.id);

    if (!Number.isFinite(patientId) || !Number.isFinite(professionalId)) {
      triggerAlert('Paciente o médico sin ID válido para crear el turno real.', 'danger');
      return;
    }

    const payload = {
      patientId,
      professionalId,
      startAt,
      endAt,
      patientLevel: appointmentData.patientLevel,
      discipline
    };

    try {
      setIsReservingAppointment(true);
      const token = getAuthToken();
      const patientAppointmentsResponse = await fetch(`${appointmentBaseUrl()}/patients/${patientId}/appointments`, {
        headers: {
          ...(token ? { Authorization: `Bearer ${token}` } : {})
        }
      });

      if (patientAppointmentsResponse.ok) {
        const patientAppointments = await patientAppointmentsResponse.json();
        const conflictingPatientAppointment = patientAppointments.find(appointment => (
          isAppointmentStillActive(appointment) &&
          appointmentsOverlap(
            appointment.startAt ?? appointment.StartAt,
            appointment.endAt ?? appointment.EndAt,
            startAt,
            endAt
          )
        ));

        if (conflictingPatientAppointment) {
          triggerAlert(`El paciente ya tiene reservado un turno de ${formatReservedRange(conflictingPatientAppointment)}.`, 'danger');
          return;
        }
      }

      const response = await fetch(`${appointmentBaseUrl()}/appointments`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          ...(token ? { Authorization: `Bearer ${token}` } : {})
        },
        body: JSON.stringify(payload)
      });

      if (!response.ok) {
        throw new Error(await getApiErrorMessage(response, 'No se pudo reservar el turno.'));
      }

      await loadAppointments();
      refreshAvailability();
      triggerAlert(`Turno reservado para ${patientToReserve.name} con ${doc.name}`);
    } catch (err) {
      triggerAlert(err.message, 'danger');
    } finally {
      setIsReservingAppointment(false);
    }
  };

  const selectedPatientAppointments = selectedPatient
    ? appointments.filter(appointment => appointment.patientName === selectedPatient.name)
    : [];
  const selectedDoctorAppointments = selectedDoctor
    ? appointments.filter(appointment => appointment.doctorName === selectedDoctor.name)
    : [];
  const canReserveAppointment = Boolean(selectedPatient && selectedDoctor && selectedSpecialityId);

  const handleDeleteOwnAccount = async () => {
    try {
      setIsDeletingOwnAccount(true);
      await deleteCurrentUserAccount();
    } catch (error) {
      triggerAlert(error.message, 'danger');
      setIsDeletingOwnAccount(false);
    }
  };

  const handleAppointmentAttendance = async (appointmentId) => {
    try {
      await handleMarkAttendance(appointmentId);
      triggerAlert('Asistencia marcada con éxito.');
    } catch (error) {
      triggerAlert(error.message, 'danger');
      throw error;
    }
  };

  const handleAppointmentReschedule = async (appointmentId, startAt, endAt) => {
    try {
      await handleRescheduleAppointment(appointmentId, startAt, endAt);
      triggerAlert('Turno reagendado con éxito.');
    } catch (error) {
      triggerAlert(error.message, 'danger');
      throw error;
    }
  };

  return {
    months,
    parseDateInput,
    toDateInput,
    storedUser,
    setStoredUser,
    userName,
    currentView,
    setCurrentView,
    alert,
    setAlert,
    patients,
    showNewPatientForm,
    setShowNewPatientForm,
    searchPatientQuery,
    showPatientResults,
    selectedPatient,
    selectedSpecialtyId,
    selectedSpecialityId,
    selectedDoctorId,
    setSelectedDoctorId,
    appointmentData,
    setAppointmentData,
    availableTimes,
    professionalAgenda,
    monthAvailability,
    isLoadingAvailability,
    setAvailabilityMonthDate,
    isReservingAppointment,
    isDeletingOwnAccount,
    newPatientData,
    newPatientErrors,
    appointments,
    selectedMonthIndex,
    selectedYear,
    appointmentFilters,
    appliedAppointmentFilters,
    handleFilterModeChange,
    handleFilterFieldChange,
    handleApplyFilters,
    handleClearFilters,
    filterNotice,
    filteredSpecialities,
    filteredDoctors,
    doctorsList,
    selectedDoctor,
    selectedDiscipline,
    selectedSpeciality,
    selectedPatientAppointments,
    selectedPatientActiveAppointments,
    selectedDoctorAppointments,
    canReserveAppointment,
    searchedPatients,
    specialtiesList,
    handleLogout,
    updateNewPatientField,
    handleSidebarNavigation,
    handleMonthPrev,
    handleMonthNext,
    handleAppointmentAttendance,
    handleAppointmentReschedule,
    handleCancelAppointment,
    isProcessingAppointment,
    handleCreatePatientSubmit,
    handleRegisterAppointment,
    handleDeleteOwnAccount,
    handlePatientSearchFocus,
    handlePatientSearchChange,
    handlePatientSelect,
    handleSpecialtyChange,
    handleSpecialityChange,
  };
}
