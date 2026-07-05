import AppointmentSelect from './AppointmentSelect';
import AppointmentAvailabilitySelect from './AppointmentAvailabilitySelect';
import PatientSearch from './PatientSearch';
import './AppointmentCreateForm.css';

function formatSelectedDate(value) {
  if (!value) {
    return 'Elegí una fecha';
  }

  const [year, month, day] = String(value).split('-').map(Number);
  const date = new Date(year, month - 1, day);

  if (Number.isNaN(date.getTime())) {
    return value;
  }

  return new Intl.DateTimeFormat('es-AR', {
    weekday: 'long',
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
  }).format(date);
}

export default function AppointmentCreateForm({
  searchPatientQuery,
  searchedPatients,
  selectedPatient,
  selectedPatientActiveAppointments = [],
  showPatientResults,
  specialtiesList,
  filteredSpecialities,
  filteredDoctors,
  selectedSpecialtyId,
  selectedSpecialityId,
  selectedDoctorId,
  appointmentData,
  availableTimes,
  professionalAgenda,
  monthAvailability,
  isLoadingAvailability,
  onAvailabilityMonthChange,
  isReservingAppointment,
  parseDateInput,
  toDateInput,
  onSubmit,
  onSearchFocus,
  onSearchChange,
  onSelectPatient,
  onSpecialtyChange,
  onSpecialityChange,
  onDoctorChange,
  onAppointmentDataChange,
}) {
  const availabilityByDate = monthAvailability?.byDate ?? {};
  const selectedDayInfo = appointmentData.date ? availabilityByDate[appointmentData.date] : null;
  const selectedDateLabel = formatSelectedDate(appointmentData.date);

  return (
    <div className="reserve-panel-content">
      <div className="reserve-panel-header">
        <h4 className="fw-bold mb-1 text-teal-custom">Crear Turno</h4>
        <p className="reserve-panel-subtitle mb-0">
          Eleg&iacute; paciente y profesional, y revis&aacute; la disponibilidad mensual antes de reservar.
        </p>
      </div>

      <form onSubmit={onSubmit} noValidate>
        <div className="appointment-create-layout">
          <div className="appointment-create-form-column">
            <PatientSearch
              searchPatientQuery={searchPatientQuery}
              searchedPatients={searchedPatients}
              selectedPatient={selectedPatient}
              showPatientResults={showPatientResults}
              onFocus={onSearchFocus}
              onChange={onSearchChange}
              onSelectPatient={onSelectPatient}
            />

            <div className="mb-3">
              <label className="form-label fw-semibold text-secondary small">Seleccionar Disciplina</label>
              <AppointmentSelect
                value={selectedSpecialtyId}
                placeholder={specialtiesList.length === 0 ? 'No hay disciplinas cargadas' : 'Seleccionar disciplina'}
                options={specialtiesList.map(specialty => ({ value: specialty.id, label: specialty.name }))}
                onChange={onSpecialtyChange}
                disabled={specialtiesList.length === 0}
              />
            </div>

            <div className="mb-3">
              <label className="form-label fw-semibold text-secondary small">Seleccionar Especialidad</label>
              <AppointmentSelect
                value={selectedSpecialityId}
                placeholder={filteredSpecialities.length === 0 ? 'No hay especialidades para esta disciplina' : 'Seleccionar especialidad'}
                options={filteredSpecialities.map(speciality => ({ value: speciality.id, label: speciality.name }))}
                onChange={onSpecialityChange}
                disabled={filteredSpecialities.length === 0}
              />
            </div>

            <div className="mb-0">
              <label className="form-label fw-semibold text-secondary small">Seleccionar M&eacute;dico</label>
              <AppointmentSelect
                value={selectedDoctorId}
                placeholder={filteredDoctors.length === 0 ? 'No hay m&eacute;dicos para esta especialidad' : 'Seleccionar m&eacute;dico'}
                options={filteredDoctors.map(doctor => ({ value: doctor.id, label: doctor.name }))}
                onChange={onDoctorChange}
                disabled={filteredDoctors.length === 0}
              />
            </div>

            <div className="appointment-selected-date">
              <span>Fecha elegida</span>
              <strong>{selectedDateLabel}</strong>
              {selectedDayInfo?.isWorkingDay ? (
                <small>
                  {selectedDayInfo.status === 'full'
                    ? 'Día ocupado'
                    : selectedDayInfo.status === 'busy'
                      ? 'Día con turnos tomados y espacios libres'
                      : 'Día disponible'}
                </small>
              ) : (
                <small>Día no laborable</small>
              )}
            </div>

            <div className="appointment-create-submit">
              <button type="submit" className="btn btn-salud w-100 py-2 rounded-3 fw-bold" disabled={isReservingAppointment}>
                {isReservingAppointment ? 'Reservando...' : 'Reservar Turno'}
              </button>
            </div>
          </div>

          <div className="appointment-create-availability-column">
            <AppointmentAvailabilitySelect
              appointmentData={appointmentData}
              availableTimes={availableTimes}
              selectedDoctorId={selectedDoctorId}
              selectedPatientActiveAppointments={selectedPatientActiveAppointments}
              professionalAgenda={professionalAgenda}
              monthAvailability={monthAvailability}
              isLoadingAvailability={isLoadingAvailability}
              onAvailabilityMonthChange={onAvailabilityMonthChange}
              parseDateInput={parseDateInput}
              toDateInput={toDateInput}
              onAppointmentDataChange={onAppointmentDataChange}
            />
          </div>
        </div>
      </form>
    </div>
  );
}
