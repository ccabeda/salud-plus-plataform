import { useEffect, useState } from 'react';
import {
  getAppointmentBaseUrl,
  disciplineMapping,
  getAuthHeaders,
  getResponseItems,
  parseApiError,
} from '../../services/doctorDashboardService.jsx';
import {
  buildFallbackSessionDetails,
  findCompletedSessionMatch,
  normalizeAttachedFilesResponse,
  normalizeMetricsSession,
  normalizeSessionDiscipline,
} from './helpers';

const getMetricsResponseSessions = (data) => {
  if (Array.isArray(data)) return data;
  return data?.sessions ?? data?.Sessions ?? getResponseItems(data);
};

const getMetricsResponseWorseningAlert = (data, sessions) => Boolean(
  data?.hasWorseningAlert
  ?? data?.HasWorseningAlert
  ?? data?.isPatientWorseningAlert
  ?? data?.IsPatientWorseningAlert
  ?? data?.worseningAlert
  ?? data?.WorseningAlert
  ?? sessions.some(session => (
    session?.hasWorseningAlert
    ?? session?.HasWorseningAlert
    ?? session?.isPatientWorseningAlert
    ?? session?.IsPatientWorseningAlert
    ?? session?.worseningAlert
    ?? session?.WorseningAlert
  ))
);

export default function useDoctorMetrics({
  currentView,
  selectedAppointment,
  professionalData,
  user,
  sessionLogs,
  getAppointmentDiscipline,
  triggerAlert,
}) {
  const [completedSessionDetails, setCompletedSessionDetails] = useState(null);
  const [loadingCompletedSessionDetails, setLoadingCompletedSessionDetails] = useState(false);
  const [metricsHistory, setMetricsHistory] = useState([]);
  const [loadingMetrics, setLoadingMetrics] = useState(false);
  const [hasWorseningAlert, setHasWorseningAlert] = useState(false);

  useEffect(() => {
    const isMetricsContext = currentView === 'metrics' || currentView === 'session-history';

    if (!isMetricsContext || !selectedAppointment) {
      setMetricsHistory([]);
      setHasWorseningAlert(false);
      setLoadingMetrics(false);
      return;
    }

    const patientId = Number(selectedAppointment.patientId);
    const professionalId = Number(
      professionalData?.professionalId
      ?? professionalData?.ProfessionalId
      ?? user?.professionalId
      ?? user?.ProfessionalId,
    );

    if (!Number.isFinite(patientId) || !Number.isFinite(professionalId)) {
      setMetricsHistory([]);
      setHasWorseningAlert(false);
      return;
    }

    const discipline = getAppointmentDiscipline(selectedAppointment);
    const controller = new AbortController();
    const headers = getAuthHeaders();

    setLoadingMetrics(true);
    setMetricsHistory([]);
    setHasWorseningAlert(false);
    setCompletedSessionDetails(null);
    setLoadingCompletedSessionDetails(false);

    fetch(`${getAppointmentBaseUrl()}/patients/${patientId}/sessions?professionalId=${professionalId}`, {
      headers,
      signal: controller.signal,
    })
      .then(async (res) => {
        if (!res.ok) {
          const errorText = await parseApiError(res);
          throw new Error(errorText);
        }

        return res.json();
      })
      .then((data) => {
        const sessions = getMetricsResponseSessions(data);
        const responseHasWorseningAlert = getMetricsResponseWorseningAlert(data, sessions);

        setHasWorseningAlert(responseHasWorseningAlert);
        setMetricsHistory(sessions.map((session) => normalizeMetricsSession(session, discipline)));
      })
      .catch((error) => {
        if (error.name === 'AbortError') {
          return;
        }

        setMetricsHistory([]);
        setHasWorseningAlert(false);
        triggerAlert(error.message || 'No se pudieron cargar las metricas del paciente.', 'danger');
      })
      .finally(() => {
        setLoadingMetrics(false);
      });

    return () => controller.abort();
  }, [currentView, selectedAppointment, professionalData, user, getAppointmentDiscipline, triggerAlert]);

  const handleViewCompletedSessionDetails = async (log) => {
    const professionalId = Number(
      professionalData?.professionalId
      ?? professionalData?.ProfessionalId
      ?? user?.professionalId
      ?? user?.ProfessionalId,
    );
    const patientId = Number(log.patientId);
    const sessionId = log.id;
    const resolvedDiscipline = normalizeSessionDiscipline(log.discipline);
    const baseDetails = {
      ...log.details,
      id: sessionId,
      appointmentId: log.appointmentId,
      patientId,
      patientName: log.patientName,
      discipline: resolvedDiscipline,
      result: log.result,
      generalEvolution: log.evolution,
      startAt: log.startAt,
      endAt: log.endAt,
      timestamp: log.timestamp,
      attachedFiles: [],
    };

    setCompletedSessionDetails(baseDetails);
    setLoadingCompletedSessionDetails(true);

    try {
      if (!Number.isFinite(patientId) || !Number.isFinite(professionalId)) {
        throw new Error('No se pudo identificar el paciente o el profesional.');
      }

      const headers = getAuthHeaders();
      const sessionsResponse = await fetch(`${getAppointmentBaseUrl()}/patients/${patientId}/sessions?professionalId=${professionalId}`, {
        headers,
      });

      if (!sessionsResponse.ok) {
        const errorText = await parseApiError(sessionsResponse);
        throw new Error(errorText);
      }

      const sessionsData = await sessionsResponse.json();
      const sessions = getMetricsResponseSessions(sessionsData);
      const matchedSession = findCompletedSessionMatch(sessions, log);
      const normalizedSession = matchedSession
        ? normalizeMetricsSession(matchedSession, resolvedDiscipline)
        : normalizeMetricsSession(log.details, resolvedDiscipline);
      let attachedFiles = [];

      if (sessionId) {
        const filesResponse = await fetch(`${getAppointmentBaseUrl()}/patients/${patientId}/sessions/${sessionId}/attached-files`, {
          headers,
        });

        if (filesResponse.ok) {
          attachedFiles = normalizeAttachedFilesResponse(await filesResponse.json());
        }
      }

      setCompletedSessionDetails({
        ...baseDetails,
        ...normalizedSession,
        id: normalizedSession.id ?? sessionId,
        patientId,
        patientName: log.patientName,
        discipline: normalizedSession.discipline ?? resolvedDiscipline,
        result: normalizedSession.result ?? log.result,
        generalEvolution: normalizedSession.generalEvolution ?? log.evolution,
        timestamp: log.timestamp,
        attachedFiles,
      });
    } catch (error) {
      triggerAlert(error.message || 'No se pudo cargar el detalle de la sesion.', 'danger');
    } finally {
      setLoadingCompletedSessionDetails(false);
    }
  };

  const handleLoadInlineCompletedSession = async (selectedAppointment) => {
    return buildFallbackSessionDetails(
      selectedAppointment,
      sessionLogs,
      getAppointmentDiscipline,
      disciplineMapping,
    );
  };

  const handleCloseCompletedSessionDetails = () => {
    setCompletedSessionDetails(null);
    setLoadingCompletedSessionDetails(false);
  };

  return {
    metricsHistory,
    loadingMetrics,
    hasWorseningAlert,
    completedSessionDetails,
    loadingCompletedSessionDetails,
    handleViewCompletedSessionDetails,
    handleCloseCompletedSessionDetails,
    handleLoadInlineCompletedSession,
  };
}
