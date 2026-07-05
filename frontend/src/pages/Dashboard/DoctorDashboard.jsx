import Sidebar from '../../components/Sidebar/Sidebar';
import Header from '../../components/Header/Header';
import UserSettingsForm from '../../components/UserSettingsForm/UserSettingsForm';
import DoctorAgendaDay from '../../components/Doctor/DoctorAgendaDay';
import PatientMetricsView from '../../components/Doctor/PatientMetricsView';
import PatientSessionHistoryView from '../../components/Doctor/PatientSessionHistoryView';
import PatientMedicalHistoryView from '../../components/Doctor/PatientMedicalHistoryView';
import CompletedSessionsTable from '../../components/Doctor/CompletedSessionsTable';
import CompletedSessionDetailsModal from '../../components/Doctor/CompletedSessionDetailsModal';
import DoctorProfile from '../../components/Doctor/DoctorProfile';
import DoctorAppointmentCalendar from '../../components/Doctor/DoctorAppointmentCalendar';
import useDoctorDashboard from '../../hooks/useDoctorDashboard';
import './SharedDashboard.css';
import './DoctorDashboard.css';

export default function DoctorDashboard() {
  const doctor = useDoctorDashboard();
  const {
    currentView,
    setCurrentView,
    user,
    setUser,
    professionalData,
    patients,
    dailyAppointments,
    loadingAppointments,
    specialtiesList,
    selectedAppointment,
    setSelectedAppointment,
    formData,
    sessionLogs,
    completedSessionDetails,
    loadingCompletedSessionDetails,
    metricsHistory,
    loadingMetrics,
    hasWorseningAlert,
    isSubmittingSession,
    doctorCalendarDate,
    setDoctorCalendarDate,
    handleDoctorCalendarMonthChange,
    doctorCalendarAppointments,
    doctorCalendarAgenda,
    loadingDoctorCalendar,
    doctorCalendarError,
    handleCreateCalendarBlock,
    isCreatingCalendarBlock,
    searchPatientQuery,
    setSearchPatientQuery,
    setSelectedPatient,
    alert,
    setAlert,
    handleLogout,
    handleViewCompletedSessionDetails,
    handleCloseCompletedSessionDetails,
    handleFieldChange,
    handleFilesChange,
    handleRemoveFile,
    handleLimitedNumberChange,
    handleSessionSubmit,
    userName,
    discipline,
    handleSidebarNavigation,
    getDisciplineBySpecialty,
    renderReadOnlyMetrics,
    sessionResultLabels,
    evolutionLabels,
    disciplineLabels,
  } = doctor;

  const resolvedDiscipline = discipline || getDisciplineBySpecialty(
    selectedAppointment?.specialtyId ?? user?.specialityId ?? user?.specialtyId,
    specialtiesList,
  );
  const selectedPatient = selectedAppointment
    ? { name: selectedAppointment.patientName, id: selectedAppointment.patientId }
    : { name: 'Paciente Seleccionado' };
  const activeSidebarItem = currentView === 'profile' || currentView === 'settings'
    ? 'patients'
    : ['metrics', 'session-history', 'medical-history'].includes(currentView)
      ? 'dashboard'
      : currentView;

  const handleOpenMetrics = (appointment) => {
    setSelectedAppointment(appointment);
    setCurrentView('metrics');
  };

  const handleOpenPatientMetrics = (patient) => {
    setSelectedPatient(patient);
    setSelectedAppointment({
      id: `app-temp-${patient.id}`,
      patientName: patient.name,
      patientId: patient.id,
      time: 'Consulta',
      specialtyId: user?.specialityId || '1',
      specialtyName: user?.specialtyName || 'Kinesiologia',
      workflowStatus: 'Pendiente',
      status: 'Pendiente',
      attendanceStatus: 'Presente',
      asistence: true,
    });
    setCurrentView('metrics');
  };

  const handleBackToDashboard = () => {
    handleCloseCompletedSessionDetails();
    setSelectedAppointment(null);
    setCurrentView('dashboard');
  };

  const renderDashboardView = () => (
    <div className="doctor-dashboard-stack">
      <DoctorAgendaDay
        loadingAppointments={loadingAppointments}
        dailyAppointments={dailyAppointments}
        selectedAppointment={selectedAppointment}
        specialtiesList={specialtiesList}
        getDisciplineBySpecialty={getDisciplineBySpecialty}
        onSelectAppointment={setSelectedAppointment}
        onOpenMetrics={handleOpenMetrics}
      />

      {sessionLogs.length > 0 && (
        <div className="card shadow-sm border-0 rounded-4 p-4 bg-white secretary-card d-flex flex-column mt-4">
          <CompletedSessionsTable
            sessionLogs={sessionLogs}
            disciplineLabels={disciplineLabels}
            sessionResultLabels={sessionResultLabels}
            evolutionLabels={evolutionLabels}
            onViewDetails={handleViewCompletedSessionDetails}
          />
        </div>
      )}
    </div>
  );

  const renderPatientsView = () => (
    <div className="card shadow-sm border-0 rounded-4 p-4 bg-white">
      <h4 className="fw-bold mb-4 text-teal-custom">Listado de Pacientes</h4>
      <div className="mb-4 col-12 col-md-6">
        <div className="input-group">
          <span className="input-group-text bg-light border-end-0"><i className="bi bi-search" /></span>
          <input
            type="text"
            className="form-control bg-light border-start-0"
            placeholder="Buscar por nombre o DNI..."
            value={searchPatientQuery}
            onChange={(event) => setSearchPatientQuery(event.target.value)}
          />
        </div>
      </div>
      {patients.length === 0 ? (
        <p className="text-muted">No se encontraron pacientes registrados.</p>
      ) : (
        <div className="table-responsive">
          <table className="table table-hover align-middle">
            <thead className="table-light">
              <tr>
                <th>Nombre</th>
                <th>DNI</th>
                <th>Accion</th>
              </tr>
            </thead>
            <tbody>
              {patients.filter((patient) => (
                patient.name.toLowerCase().includes(searchPatientQuery.toLowerCase())
                || (patient.dni && patient.dni.includes(searchPatientQuery))
              )).map((patient) => (
                <tr key={patient.id}>
                  <td><strong>{patient.name}</strong></td>
                  <td>{patient.dni || 'No especificado'}</td>
                  <td>
                    <button className="btn btn-sm btn-salud" onClick={() => handleOpenPatientMetrics(patient)}>
                      Ver evolucion y metricas
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );

  const renderMetricsView = () => (
    <PatientMetricsView
      patient={selectedPatient}
      professional={professionalData}
      discipline={resolvedDiscipline}
      history={metricsHistory}
      loadingHistory={loadingMetrics}
      hasWorseningAlert={hasWorseningAlert}
      formData={formData}
      onSubmit={handleSessionSubmit}
      onFieldChange={handleFieldChange}
      onFilesChange={handleFilesChange}
      onRemoveFile={handleRemoveFile}
      onLimitedNumberChange={handleLimitedNumberChange}
      onOpenSessionHistory={() => setCurrentView('session-history')}
      onOpenMedicalHistory={() => setCurrentView('medical-history')}
      isSubmitting={isSubmittingSession}
      onCancel={handleBackToDashboard}
    />
  );

  const renderSessionHistoryView = () => (
    <PatientSessionHistoryView
      patient={selectedPatient}
      discipline={resolvedDiscipline}
      history={metricsHistory}
      historicalSessionDetails={completedSessionDetails}
      loadingHistoricalSessionDetails={loadingCompletedSessionDetails}
      onSelectHistoricalSession={handleViewCompletedSessionDetails}
      onBack={() => setCurrentView('metrics')}
    />
  );

  const renderMedicalHistoryView = () => (
    <PatientMedicalHistoryView
      patient={selectedPatient}
      professionalId={professionalData?.professionalId ?? professionalData?.ProfessionalId ?? selectedAppointment?.professionalId ?? selectedAppointment?.ProfessionalId}
      discipline={resolvedDiscipline}
      onBack={() => setCurrentView('metrics')}
    />
  );

  const renderProfileView = () => (
    <DoctorProfile
      userName={userName}
      user={user}
      onConfigureProfile={() => setCurrentView('settings')}
      onLogout={handleLogout}
    />
  );

  const renderCalendarView = () => (
    <DoctorAppointmentCalendar
      selectedDate={doctorCalendarDate}
      onDateChange={setDoctorCalendarDate}
      onMonthChange={handleDoctorCalendarMonthChange}
      appointments={doctorCalendarAppointments}
      professionalAgenda={doctorCalendarAgenda}
      loading={loadingDoctorCalendar}
      error={doctorCalendarError}
      onCreateBlock={handleCreateCalendarBlock}
      creatingBlock={isCreatingCalendarBlock}
    />
  );

  const renderSettingsView = () => (
    <section className="admin-page-section settings-page-section">
      <button className="admin-back-button" type="button" onClick={() => setCurrentView('dashboard')}>
        <i className="bi bi-arrow-left" /> Volver al inicio
      </button>
      <div className="settings-form-shell">
        <UserSettingsForm user={user} accountLabel="profesional" onUserUpdated={setUser} />
      </div>
    </section>
  );

  const renderCurrentView = () => {
    const viewMap = {
      dashboard: renderDashboardView,
      patients: renderPatientsView,
      metrics: renderMetricsView,
      'session-history': renderSessionHistoryView,
      'medical-history': renderMedicalHistoryView,
      profile: renderProfileView,
      calendar: renderCalendarView,
      settings: renderSettingsView,
    };

    return (viewMap[currentView] || renderDashboardView)();
  };

  return (
    <div className="d-flex dashboard-shell">
      <Sidebar onNavigate={handleSidebarNavigation} activeItem={activeSidebarItem} />
      <div className="dashboard-main">
        <Header userName={userName} onLogout={handleLogout} onHomeClick={() => setCurrentView('dashboard')} />
        <main className="flex-fill p-4 overflow-y-auto bg-workspace dashboard-content">
          {alert && (
            <div className={`alert alert-${alert.type} alert-dismissible fade show shadow-sm`} role="alert">
              <strong>{alert.type === 'danger' ? 'Error' : 'Exito'}:</strong> {alert.message}
              <button type="button" className="btn-close" onClick={() => setAlert(null)} aria-label="Close"></button>
            </div>
          )}
          <div className="container-fluid">
            {renderCurrentView()}
          </div>
        </main>
        {currentView === 'dashboard' && (
          <CompletedSessionDetailsModal
            session={completedSessionDetails}
            loading={loadingCompletedSessionDetails}
            onClose={handleCloseCompletedSessionDetails}
            renderReadOnlyMetrics={renderReadOnlyMetrics}
            disciplineLabels={disciplineLabels}
            sessionResultLabels={sessionResultLabels}
            evolutionLabels={evolutionLabels}
          />
        )}
      </div>
    </div>
  );
}
