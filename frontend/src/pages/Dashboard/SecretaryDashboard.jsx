import Sidebar from '../../components/Sidebar/Sidebar';
import Header from '../../components/Header/Header';
import UserSettingsForm from '../../components/UserSettingsForm/UserSettingsForm';
import AppointmentCreateForm from '../../components/Secretary/AppointmentCreateForm';
import AppointmentsByDiscipline from '../../components/Secretary/AppointmentsByDiscipline';
import SecretaryProfile from '../../components/Secretary/SecretaryProfile';
import PatientDirectorySearch from '../../components/Secretary/PatientDirectorySearch';
import PaymentView from '../../components/Secretary/PaymentView';
import useSecretaryDashboard from '../../hooks/useSecretaryDashboard';
import '../../components/Secretary/AppointmentContextPanel.css';
import './SharedDashboard.css';
import './SecretaryDashboard.css';

const secretaryMenuItems = [
  { id: 'dashboard', icon: 'bi-grid-fill', label: 'Panel Principal' },
  { id: 'patient-search', icon: 'bi-search', label: 'Buscar pacientes' },
  { id: 'calendar', icon: 'bi-calendar3', label: 'Agenda y Citas' },
  { id: 'payments', icon: 'bi-credit-card-2-front', label: 'Pagos' },
  { id: 'patients', icon: 'bi-person-circle', label: 'Usuario' },
];

export default function SecretaryDashboard() {
  const secretary = useSecretaryDashboard();
  const {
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
    selectedPatientActiveAppointments,
    selectedSpecialtyId,
    selectedSpecialityId,
    selectedDoctorId,
    setSelectedDoctorId,
    doctorsList,
    appointmentData,
    setAppointmentData,
    availableTimes,
    professionalAgenda,
    monthAvailability,
    isLoadingAvailability,
    setAvailabilityMonthDate,
    isReservingAppointment,
    newPatientData,
    newPatientErrors,
    isCreatingPatient,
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
    searchedPatients,
    specialtiesList,
    handleLogout,
    updateNewPatientField,
    handleSidebarNavigation,
    handleMonthPrev,
    handleMonthNext,
    handleAppointmentAttendance,
    handleCancelAppointment,
    handleAppointmentReschedule,
    isProcessingAppointment,
    handleCreatePatientSubmit,
    handleRegisterAppointment,
    handlePatientSearchFocus,
    handlePatientSearchChange,
    handlePatientSelect,
    handleSpecialtyChange,
    handleSpecialityChange,
  } = secretary;

  const shell = (children) => <div className="d-flex dashboard-shell">{children}</div>;

  if (currentView === 'settings') {
    return shell(
      <>
        <Sidebar onNavigate={handleSidebarNavigation} activeItem="patients" menuItems={secretaryMenuItems} />

        <div className="dashboard-main">
          <Header userName={userName} onLogout={handleLogout} onHomeClick={() => setCurrentView('dashboard')} />
          <main className="admin-content dashboard-content">
            <section className="admin-page-section settings-page-section">
              <button className="admin-back-button" type="button" onClick={() => setCurrentView('dashboard')}>
                <i className="bi bi-arrow-left" /> Volver al inicio
              </button>
              <div className="settings-form-shell">
                <UserSettingsForm user={storedUser} accountLabel="secretaria" onUserUpdated={setStoredUser} />
              </div>
            </section>
          </main>
        </div>
      </>
    );
  }

  if (currentView === 'profile') {
    return shell(
      <>
        <Sidebar onNavigate={handleSidebarNavigation} activeItem="patients" menuItems={secretaryMenuItems} />

        <div className="dashboard-main">
          <Header userName={userName} onLogout={handleLogout} onHomeClick={() => setCurrentView('dashboard')} />
          <main className="admin-content dashboard-content">
            <SecretaryProfile
              storedUser={storedUser}
              onConfigureProfile={() => setCurrentView('settings')}
              onLogout={handleLogout}
            />
          </main>
        </div>
      </>
    );
  }

  if (currentView === 'patient-search') {
    return shell(
      <>
        <Sidebar onNavigate={handleSidebarNavigation} activeItem="patient-search" menuItems={secretaryMenuItems} />

        <div className="dashboard-main">
          <Header userName={userName} onLogout={handleLogout} onHomeClick={() => setCurrentView('dashboard')} />
          <main className="admin-content dashboard-content secretary-calendar-content">
            {alert && (
              <div className={`alert alert-${alert.type} alert-dismissible fade show shadow-sm`} role="alert">
                <strong>{alert.type === 'danger' ? 'Error: ' : 'Exito: '}</strong> {alert.message}
                <button type="button" className="btn-close" onClick={() => setAlert(null)} aria-label="Close"></button>
              </div>
            )}
            <PatientDirectorySearch
              patients={patients}
              showNewPatientForm={showNewPatientForm}
              newPatientData={newPatientData}
              newPatientErrors={newPatientErrors}
              isCreatingPatient={isCreatingPatient}
              onShowNewPatient={() => setShowNewPatientForm(true)}
              onCloseNewPatient={() => setShowNewPatientForm(false)}
              onCreatePatientSubmit={handleCreatePatientSubmit}
              onNewPatientFieldChange={updateNewPatientField}
            />
          </main>
        </div>
      </>
    );
  }

  if (currentView === 'calendar') {
    return shell(
      <>
        <Sidebar onNavigate={handleSidebarNavigation} activeItem="calendar" menuItems={secretaryMenuItems} />

        <div className="dashboard-main">
          <Header userName={userName} onLogout={handleLogout} onHomeClick={() => setCurrentView('dashboard')} />
          <main className="admin-content dashboard-content">
            <section className="admin-page-section secretary-calendar-section">
              <AppointmentsByDiscipline
                appointments={appointments}
                specialtiesList={specialtiesList}
                doctorsList={doctorsList}
                patients={patients}
                selectedMonthIndex={selectedMonthIndex}
                selectedYear={selectedYear}
                months={months}
                appointmentFilters={appointmentFilters}
                appliedAppointmentFilters={appliedAppointmentFilters}
                filterNotice={filterNotice}
                onFilterModeChange={handleFilterModeChange}
                onFilterFieldChange={handleFilterFieldChange}
                onApplyFilters={handleApplyFilters}
                onClearFilters={handleClearFilters}
                onMonthPrev={handleMonthPrev}
                onMonthNext={handleMonthNext}
                onMarkAttendance={handleAppointmentAttendance}
                onCancelAppointment={handleCancelAppointment}
                onRescheduleAppointment={handleAppointmentReschedule}
                isProcessingAppointment={isProcessingAppointment}
              />
            </section>
          </main>
        </div>
      </>
    );
  }

  if (currentView === 'payments') {
    return shell(
      <>
        <Sidebar onNavigate={handleSidebarNavigation} activeItem="payments" menuItems={secretaryMenuItems} />

        <div className="dashboard-main">
          <Header userName={userName} onLogout={handleLogout} onHomeClick={() => setCurrentView('dashboard')} />
          <main className="admin-content dashboard-content">
            <PaymentView
              patients={patients}
              storedUser={storedUser}
              triggerAlert={(message, type = 'success') => setAlert({ message, type })}
            />
          </main>
        </div>
      </>
    );
  }

  return shell(
    <>
      <Sidebar onNavigate={handleSidebarNavigation} activeItem="dashboard" menuItems={secretaryMenuItems} />

      <div className="dashboard-main">
        <Header userName={userName} onLogout={handleLogout} onHomeClick={() => setCurrentView('dashboard')} />

        <main className="flex-fill p-4 bg-workspace secretary-main dashboard-content">
          {alert && (
            <div className={`alert alert-${alert.type} alert-dismissible fade show shadow-sm`} role="alert">
              <strong>{alert.type === 'danger' ? 'Error: ' : 'Exito: '}</strong> {alert.message}
              <button type="button" className="btn-close" onClick={() => setAlert(null)} aria-label="Close"></button>
            </div>
          )}

          <div className="container-fluid secretary-container">
            <div className="row g-4 secretary-dashboard-row">
              <div className="col-12">
                <div className="card shadow-sm border-0 rounded-4 p-4 bg-white secretary-card d-flex flex-column">
                  <AppointmentCreateForm
                    searchPatientQuery={searchPatientQuery}
                    searchedPatients={searchedPatients}
                    selectedPatient={selectedPatient}
                    selectedPatientActiveAppointments={selectedPatientActiveAppointments}
                    showPatientResults={showPatientResults}
                    specialtiesList={specialtiesList}
                    filteredSpecialities={filteredSpecialities}
                    filteredDoctors={filteredDoctors}
                    selectedSpecialtyId={selectedSpecialtyId}
                    selectedSpecialityId={selectedSpecialityId}
                    selectedDoctorId={selectedDoctorId}
                    appointmentData={appointmentData}
                    availableTimes={availableTimes}
                    professionalAgenda={professionalAgenda}
                    monthAvailability={monthAvailability}
                    isLoadingAvailability={isLoadingAvailability}
                    onAvailabilityMonthChange={setAvailabilityMonthDate}
                    isReservingAppointment={isReservingAppointment}
                    parseDateInput={parseDateInput}
                    toDateInput={toDateInput}
                    onSubmit={handleRegisterAppointment}
                    onSearchFocus={handlePatientSearchFocus}
                    onSearchChange={handlePatientSearchChange}
                    onSelectPatient={handlePatientSelect}
                    onSpecialtyChange={handleSpecialtyChange}
                    onSpecialityChange={handleSpecialityChange}
                    onDoctorChange={setSelectedDoctorId}
                    onAppointmentDataChange={setAppointmentData}
                  />
                </div>
              </div>
            </div>
          </div>
        </main>
      </div>
    </>
  );
}
