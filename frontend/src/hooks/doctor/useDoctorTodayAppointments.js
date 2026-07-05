import { useCallback, useEffect, useRef, useState } from 'react';
import {
  getAuthHeaders,
  getAppointmentValue,
  mapCompletedSessionLog,
  mapTodayAppointment,
  fetchPatientsByIds,
} from '../../services/doctorDashboardService.jsx';
import { getAppointmentBaseUrl, userBaseUrl } from '../../services/doctorDashboardService.jsx';
import { fallbackSpecialties } from './helpers';

export default function useDoctorTodayAppointments({
  professionalData,
  setProfessionalData,
  specialtiesList,
  patients,
  currentView,
  triggerAlert,
}) {
  const [dailyAppointments, setDailyAppointments] = useState([]);
  const [loadingAppointments, setLoadingAppointments] = useState(true);
  const [sessionLogs, setSessionLogs] = useState([]);
  const previousViewRef = useRef('dashboard');

  const loadTodayAppointments = useCallback(async (options = {}) => {
    const { silent = false } = options;
    const headers = getAuthHeaders();

    if (!silent) {
      setLoadingAppointments(true);
    }

    try {
      let resolvedProfessionalData = professionalData;

      if (!resolvedProfessionalData) {
        const professionalResponse = await fetch(`${userBaseUrl}/api/v1/users/me`, { headers });
        if (!professionalResponse.ok) {
          throw new Error('No se pudo obtener el profesional logueado.');
        }

        resolvedProfessionalData = await professionalResponse.json();
        setProfessionalData(resolvedProfessionalData);
      }

      const professionalId = resolvedProfessionalData.professionalId ?? resolvedProfessionalData.ProfessionalId;
      if (!professionalId) {
        throw new Error('El usuario logueado no tiene un profesional asociado.');
      }

      const appointmentsResponse = await fetch(`${getAppointmentBaseUrl()}/professionals/${professionalId}/appointments/today`, { headers });
      if (!appointmentsResponse.ok) {
        throw new Error('No se pudieron cargar los turnos del dia.');
      }

      const appointmentsData = await appointmentsResponse.json();
      const resolvedSpecialties = specialtiesList.length > 0 ? specialtiesList : fallbackSpecialties;
      const patientsById = await fetchPatientsByIds(
        appointmentsData.map((appointment) => getAppointmentValue(appointment, 'patientId')),
        headers,
        patients,
      );
      const mappedAppointments = appointmentsData.map((appointment) => (
        mapTodayAppointment(appointment, resolvedProfessionalData, resolvedSpecialties, patientsById)
      ));

      setDailyAppointments(mappedAppointments.filter((appointment) => appointment.workflowStatus === 'Pendiente'));
      setSessionLogs(
        mappedAppointments
          .filter((appointment) => appointment.workflowStatus === 'Realizado')
          .map(mapCompletedSessionLog),
      );
    } catch (error) {
      setDailyAppointments([]);
      setSessionLogs([]);
      triggerAlert(error.message, 'danger');
    } finally {
      if (!silent) {
        setLoadingAppointments(false);
      }
    }
  }, [patients, professionalData, setProfessionalData, specialtiesList, triggerAlert]);

  useEffect(() => {
    loadTodayAppointments();
  }, [loadTodayAppointments]);

  useEffect(() => {
    const handleWindowFocus = () => {
      if (currentView === 'dashboard') {
        loadTodayAppointments({ silent: true });
      }
    };

    window.addEventListener('focus', handleWindowFocus);
    return () => window.removeEventListener('focus', handleWindowFocus);
  }, [currentView, loadTodayAppointments]);

  useEffect(() => {
    const previousView = previousViewRef.current;

    if (
      currentView === 'dashboard'
      && ['metrics', 'session-history', 'medical-history'].includes(previousView)
    ) {
      loadTodayAppointments({ silent: true });
    }

    previousViewRef.current = currentView;
  }, [currentView, loadTodayAppointments]);

  return {
    dailyAppointments,
    loadingAppointments,
    sessionLogs,
    loadTodayAppointments,
  };
}
