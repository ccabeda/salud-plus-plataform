import { useState } from 'react';
import Sidebar from './components/Sidebar/Sidebar';
import Header from './components/Header/Header';
import PatientAppointmentCalendar from './components/Patient/PatientAppointmentCalendar';
import PatientExercisePanel from './components/Patient/PatientExercisePanel';
import QrScanner from './components/Patient/QrScanner';
import UserSettingsForm from './components/UserSettingsForm/UserSettingsForm';
import usePatientDashboard from './hooks/usePatientDashboard';
import './pages/Dashboard/SharedDashboard.css';

const patientMenuItems = [
  { id: 'dashboard', icon: 'bi-grid-fill', label: 'Panel Principal' },
  { id: 'qr-scanner', icon: 'bi-qr-code-scan', label: 'Escanear QR' },
  { id: 'exercises', icon: 'bi-joystick', label: 'Mis Ejercicios' },
  { id: 'calendar', icon: 'bi-calendar3', label: 'Agenda y Citas' },
  { id: 'patients', icon: 'bi-person-circle', label: 'Mi Perfil' },
];

export default function UserDashboard() {
  const {
    currentView,
    setCurrentView,
    user,
    setUser,
    alert,
    setAlert,
    patientLevelPresentation,
    loadingPatientPoints,
    patientPointsError,
    loadingUpcomingAppointments,
    upcomingAppointmentsError,
    calendarDate,
    nextAppointment,
    patientPointsValue,
    currentMonthAppointments,
    hasPendingExercise,
    setHasPendingExercise,
    userName,
    attendedAppointmentsCount,
    handleNavigation,
    handleLogout,
    handleCalendarDateChange,
    handleCalendarMonthChange,
  } = usePatientDashboard();

  const {
    level: nivel,
    benefit: beneficio,
    badgeColor,
    borderRankColor,
    badgeStyle,
    borderStyle,
    progressBarClassName,
    progressBarStyle,
    maxPoints: maxPuntosNivel,
    progressPercentage: porcentajeProgreso,
  } = patientLevelPresentation;

  const [showQrScanner, setShowQrScanner] = useState(false);
  const resolvedProgressBarStyle = { width: `${porcentajeProgreso}%`, ...(progressBarStyle ?? {}) };
  const resolvedPatientMenuItems = patientMenuItems.map((item) => (
    item.id === 'exercises'
      ? { ...item, hasNotification: hasPendingExercise }
      : item
  ));

  const handleSidebarNav = (viewId) => {
    if (viewId === 'qr-scanner') {
      setShowQrScanner(true);
      return;
    }
    handleNavigation(viewId);
  };

  const mensajeAliento = (() => {
    if (loadingUpcomingAppointments || loadingPatientPoints) {
      return '';
    }

    if (upcomingAppointmentsError && patientPointsError) {
      return '';
    }

    if (attendedAppointmentsCount <= 0) {
      return '';
    }

    if (nextAppointment && attendedAppointmentsCount >= 5) {
      return `Increible. Ya registraste ${attendedAppointmentsCount} asistencias y tu proximo turno es ${nextAppointment.dateLabel} a las ${nextAppointment.timeLabel}.`;
    }

    if (nextAppointment) {
      if (nivel !== 'Sin nivel' && patientPointsValue > 0) {
        return `Llevas ${attendedAppointmentsCount} asistencias registradas, ya alcanzaste el rango ${nivel} y tu proximo turno es ${nextAppointment.dateLabel} a las ${nextAppointment.timeLabel}.`;
      }

      return `Llevas ${attendedAppointmentsCount} asistencias registradas y tu proximo turno ya esta programado para ${nextAppointment.dateLabel} a las ${nextAppointment.timeLabel}.`;
    }

    if (nivel !== 'Sin nivel' && patientPointsValue > 0) {
      return `Ya registraste ${attendedAppointmentsCount} asistencias, acumulaste ${patientPointsValue} puntos y hoy estas en rango ${nivel}.`;
    }

    if (patientPointsValue > 0) {
      return `Ya registraste ${attendedAppointmentsCount} asistencias y acumulaste ${patientPointsValue} puntos en tu cuenta.`;
    }

    return `Ya registraste ${attendedAppointmentsCount} asistencias en Salud+.`;
  })();

  return (
    <>
      <Sidebar
        onNavigate={handleSidebarNav}
        activeItem={currentView === 'profile' || currentView === 'settings' ? 'patients' : currentView}
        menuItems={resolvedPatientMenuItems}
      />

      <div className="flex-fill d-flex flex-column overflow-hidden vh-100 user-dashboard-wrapper">
        <Header userName={userName} onLogout={handleLogout} onHomeClick={() => setCurrentView('dashboard')} />

        <main className="flex-fill p-4 overflow-y-auto bg-workspace">
          <div className="container-fluid h-100 d-flex align-items-start justify-content-center">
            {alert && (
              <div className={`alert alert-${alert.type} alert-dismissible fade show shadow-sm position-absolute top-0 mt-3`} role="alert">
                <strong>Error: </strong>{alert.message}
                <button type="button" className="btn-close" onClick={() => setAlert(null)} aria-label="Close"></button>
              </div>
            )}

            {currentView === 'profile' ? (
              <section className="dashboard-center-panel dashboard-profile-panel">
                <div className="dashboard-logo-mark">
                  <i className="bi bi-person-circle" />
                </div>
                <h1>Datos del paciente</h1>
                <div className="dashboard-divider" />
                <dl className="dashboard-profile-list">
                  <div>
                    <dt>Nombre</dt>
                    <dd>{`${user?.name ?? ''} ${user?.surname ?? ''}`.trim() || 'Paciente'}</dd>
                  </div>
                  <div>
                    <dt>Email</dt>
                    <dd>{user?.email ?? 'Sin email registrado'}</dd>
                  </div>
                  <div>
                    <dt>Rol</dt>
                    <dd>Paciente</dd>
                  </div>
                </dl>
                <button className="btn btn-salud dashboard-submit-button" type="button" onClick={() => setCurrentView('settings')}>Configurar perfil</button>
                <button className="btn btn-outline-secondary dashboard-submit-button" type="button" onClick={handleLogout}>Cerrar sesion</button>
              </section>
            ) : currentView === 'settings' ? (
              <section className="admin-page-section settings-page-section w-100">
                <button className="admin-back-button" type="button" onClick={() => setCurrentView('dashboard')}>
                  <i className="bi bi-arrow-left" /> Volver al inicio
                </button>
                <div className="settings-form-shell">
                  <UserSettingsForm user={user} accountLabel="paciente" onUserUpdated={setUser} />
                </div>
              </section>
            ) : currentView === 'calendar' ? (
              <section className="w-100 d-flex flex-column">
                <PatientAppointmentCalendar
                  selectedDate={calendarDate}
                  onDateChange={handleCalendarDateChange}
                  onMonthChange={handleCalendarMonthChange}
                  appointments={currentMonthAppointments}
                  loading={loadingUpcomingAppointments}
                  error={upcomingAppointmentsError}
                />
              </section>
            ) : currentView === 'exercises' ? (
              <section className="w-100 d-flex flex-column">
                <PatientExercisePanel onPendingExerciseChange={setHasPendingExercise} />
              </section>
            ) : (
              <div className="container-fluid patient-dashboard-container">
                <div className="row g-4 patient-dashboard-row">
                  <div className="col-12">
                    <div className="card shadow-sm border-0 rounded-4 p-4 bg-white patient-dashboard-card d-flex flex-column">
                      {mensajeAliento && (
                        <div className="alert alert-success border-0 shadow-sm rounded-4 p-3 mb-4 bg-opacity-10 d-flex align-items-center gap-3" style={{ backgroundColor: '#e8f5e9' }}>
                          <div>
                            <h6 className="fw-bold mb-1 text-success">Un mensaje del equipo Salud+</h6>
                            <p className="mb-0 small text-dark">{mensajeAliento}</p>
                          </div>
                        </div>
                      )}

                      <div className="d-flex flex-column gap-4 w-100">
                        <div className="row g-4">
                          <div className="col-12">
                            <div className={`card shadow-sm border-0 border-start border-4 ${borderRankColor} rounded-3 bg-white h-100`} style={borderStyle}>
                              <div className="card-body p-4 d-flex flex-column justify-content-between">
                                <div>
                                  <div className="d-flex justify-content-between align-items-center mb-3">
                                    <div className="d-flex align-items-center gap-2">
                                      <i className="bi bi-trophy-fill text-warning fs-5"></i>
                                      <h5 className="card-title mb-0 fw-bold text-dark">Mi Nivel y Logros</h5>
                                    </div>
                                    <span className={`badge ${badgeColor} rounded-pill px-3 py-2 fw-bold text-uppercase`} style={badgeStyle}>
                                      {nivel}
                                    </span>
                                  </div>

                                  <div className="row g-3 align-items-center mb-3">
                                    <div className="col-12 col-sm-6">
                                      <p className="text-muted mb-1 small">Puntaje Acumulado</p>
                                      <h3 className="mb-0 fw-bold text-dark">{patientPointsValue} <small className="fs-6 fw-normal text-muted">total pts</small></h3>
                                    </div>

                                    <div className="col-12 col-sm-6 p-3 bg-light rounded-3 border border-dashed">
                                      <small className="text-dark fw-bold d-block mb-1">Beneficio de tu Rango:</small>
                                      <span className="small text-secondary fw-medium">{beneficio}</span>
                                    </div>
                                  </div>
                                </div>

                                <div className="mt-auto">
                                  {loadingPatientPoints ? (
                                    <div className="d-flex align-items-center gap-2 text-muted small">
                                      <div className="spinner-border spinner-border-sm text-warning" role="status" aria-hidden="true"></div>
                                      <span>Cargando nivel y puntos...</span>
                                    </div>
                                  ) : patientPointsError ? (
                                    <div className="alert alert-warning border-0 mb-0 py-2 px-3 small">
                                      {patientPointsError}
                                    </div>
                                  ) : (
                                    <>
                                      <div className="progress" style={{ height: '8px' }}>
                                        <div
                                          className={`progress-bar rounded-pill ${progressBarClassName}`}
                                          role="progressbar"
                                          style={resolvedProgressBarStyle}
                                          aria-valuenow={porcentajeProgreso}
                                          aria-valuemin="0"
                                          aria-valuemax="100"
                                        ></div>
                                      </div>
                                      <div className="d-flex justify-content-between text-muted mt-1" style={{ fontSize: '0.75rem' }}>
                                        <span>Nivel Actual: {nivel}</span>
                                        <span>{maxPuntosNivel > 0 ? `Siguiente meta: ${maxPuntosNivel} pts` : 'Meta a confirmar'}</span>
                                      </div>
                                    </>
                                  )}
                                </div>
                              </div>
                            </div>
                          </div>
                        </div>

                        <div className="card shadow-sm border-0 border-start border-4 border-warning rounded-3 bg-white w-100">
                          <div className="card-body p-4 d-flex flex-column justify-content-between">
                            <div className="d-flex align-items-center gap-2 mb-3">
                              <i className="bi bi-calendar-event text-warning fs-5"></i>
                              <h5 className="card-title mb-0 fw-bold text-dark">Proximo Turno Programado</h5>
                            </div>

                            {loadingUpcomingAppointments ? (
                              <div className="d-flex align-items-center gap-3 text-muted">
                                <div className="spinner-border spinner-border-sm text-warning" role="status" aria-hidden="true"></div>
                                <span className="small fw-semibold">Cargando tus proximos turnos...</span>
                              </div>
                            ) : upcomingAppointmentsError ? (
                              <div className="alert alert-warning border-0 mb-0 py-3 px-3 small">
                                {upcomingAppointmentsError}
                              </div>
                            ) : !nextAppointment ? (
                              <div className="bg-light rounded-3 border border-light-subtle p-3 text-muted">
                                <strong className="d-block text-dark mb-1">No tenes turnos programados por el momento.</strong>
                                <span className="small">Cuando se registre un nuevo turno para vos, aparecera aca.</span>
                              </div>
                            ) : (
                              <div className="rounded-3 border border-warning-subtle bg-warning bg-opacity-10 p-3">
                                <div className="d-flex flex-column flex-md-row justify-content-between align-items-start gap-3">
                                  <div>
                                    <div className="d-flex align-items-center gap-2 mb-2 flex-wrap">
                                      <span className="badge bg-warning text-dark rounded-pill px-3 py-2">Mas proximo</span>
                                      <span className="badge bg-success-subtle text-success border border-success-subtle px-3 py-2 rounded-2">
                                        {nextAppointment.statusLabel}
                                      </span>
                                    </div>
                                    <h6 className="mb-1 fw-bold text-secondary">{nextAppointment.professionalName}</h6>
                                    <p className="mb-2 text-muted small">Especialidad: {nextAppointment.specialtyName}</p>
                                    <span className="text-success fw-bold d-block fs-5">
                                      {nextAppointment.dateLabel} - {nextAppointment.timeLabel}
                                      {nextAppointment.endTimeLabel ? ` a ${nextAppointment.endTimeLabel}` : ''}
                                    </span>
                                  </div>
                                </div>
                              </div>
                            )}
                          </div>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            )}
          </div>
        </main>
      </div>

      {showQrScanner && <QrScanner onClose={() => setShowQrScanner(false)} />}
    </>
  );
}
