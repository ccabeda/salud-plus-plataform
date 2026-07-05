import { useEffect, useRef, useState } from 'react';
import { markTodayPatientAppointmentsAsAssisted } from '../../services/appointmentService';
import { getStoredAuthUser } from '../../services/authStorageService';
import { getAuthToken, hasAnyRole } from '../../utils/auth';
import './TodayPatientAssistancePage.css';

const ASSISTANCE_PATH = '/todayPatientAssistance';

export default function TodayPatientAssistancePage() {
  const hasRequestedRef = useRef(false);
  const user = getStoredAuthUser();
  const patientName = [user?.name, user?.surname].filter(Boolean).join(' ');
  const [status, setStatus] = useState({
    type: 'loading',
    message: 'Procesando tu asistencia...',
  });

  useEffect(() => {
    const token = getAuthToken();

    if (!token) {
      sessionStorage.setItem('postLoginRedirectPath', ASSISTANCE_PATH);
      window.location.replace('/login');
      return;
    }

    if (!hasAnyRole(token, ['Patient'])) {
      setStatus({
        type: 'forbidden',
        message: 'Este acceso está disponible solo para pacientes.',
      });
      return;
    }

    if (hasRequestedRef.current) {
      return;
    }

    hasRequestedRef.current = true;
    setStatus({
      type: 'loading',
      message: 'Procesando tu asistencia...',
    });

    markTodayPatientAppointmentsAsAssisted(token)
      .then((message) => {
        setStatus({
          type: 'success',
          message,
        });
      })
      .catch(() => {
        setStatus({
          type: 'error',
          message: 'No se pudo procesar tu asistencia. Intentá nuevamente o avisá en recepción.',
        });
      });
  }, []);

  const isLoading = status.type === 'loading';
  const isError = status.type === 'error';
  const iconClass = {
    loading: 'bi-arrow-repeat',
    success: 'bi-check-circle-fill',
    forbidden: 'bi-shield-lock-fill',
    error: 'bi-exclamation-triangle-fill',
  }[status.type];

  const handleRetry = () => {
    hasRequestedRef.current = false;
    setStatus({
      type: 'loading',
      message: 'Procesando tu asistencia...',
    });

    const token = getAuthToken();
    if (!token || !hasAnyRole(token, ['Patient'])) {
      setStatus({
        type: 'forbidden',
        message: 'Este acceso está disponible solo para pacientes.',
      });
      return;
    }

    hasRequestedRef.current = true;
    markTodayPatientAppointmentsAsAssisted(token)
      .then((message) => {
        setStatus({
          type: 'success',
          message,
        });
      })
      .catch(() => {
        setStatus({
          type: 'error',
          message: 'No se pudo procesar tu asistencia. Intentá nuevamente o avisá en recepción.',
        });
      });
  };

  return (
    <main className="patient-assistance-page">
      <section className="patient-assistance-card">
        <div className="patient-assistance-brand">
          <img src="/Salud_Icono.png" alt="Salud+" />
          <strong>Salud<span>+</span></strong>
        </div>

        <div className={`patient-assistance-state patient-assistance-${status.type}`}>
          <div className={`patient-assistance-icon ${isLoading ? 'is-spinning' : ''}`}>
            <i className={`bi ${iconClass}`} />
          </div>
          <h1>Asistencia diaria</h1>
          {patientName && (
            <span className="patient-assistance-name">
              Paciente: {patientName}
            </span>
          )}
          <p>{status.message}</p>
        </div>

        <div className="patient-assistance-actions">
          <a className="btn patient-assistance-primary" href="/user">
            Ir a mi panel
          </a>
          {isError && (
            <button className="btn patient-assistance-secondary" type="button" onClick={handleRetry}>
              Reintentar
            </button>
          )}
        </div>
      </section>
    </main>
  );
}
