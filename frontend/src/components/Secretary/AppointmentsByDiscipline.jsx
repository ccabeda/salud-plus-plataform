import { useEffect, useMemo, useState } from 'react';
import AppointmentSelect from './AppointmentSelect';
import SecretarySearchSelect from './SecretarySearchSelect';
import { parseAppointmentDateTime } from '../../services/secretaryDashboardService';
import AppointmentDetailModal from './modals/AppointmentDetailModal';
import './AppointmentsByDiscipline.css';

function sortAppointmentsByStartAt(first, second) {
  const firstDate = parseAppointmentDateTime(first.startAt ?? first.StartAt ?? 0);
  const secondDate = parseAppointmentDateTime(second.startAt ?? second.StartAt ?? 0);

  return firstDate.getTime() - secondDate.getTime();
}

function getRawAppointmentDateKey(value) {
  if (!value) {
    return null;
  }

  const date = parseAppointmentDateTime(value);

  if (Number.isNaN(date.getTime())) {
    return null;
  }

  return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
}

export default function AppointmentsByDiscipline({
  appointments,
  specialtiesList,
  doctorsList = [],
  patients = [],
  selectedMonthIndex,
  selectedYear,
  months,
  appointmentFilters,
  appliedAppointmentFilters,
  filterNotice,
  onFilterModeChange,
  onFilterFieldChange,
  onApplyFilters,
  onClearFilters,
  onMonthPrev,
  onMonthNext,
  onMarkAttendance,
  onCancelAppointment,
  onRescheduleAppointment,
  isProcessingAppointment,
}) {
  const [selectedAppointment, setSelectedAppointment] = useState(null);
  const [isSubmittingAttendance, setIsSubmittingAttendance] = useState(false);
  const [toastNotice, setToastNotice] = useState(null);

  const today = new Date();
  const todayKey = `${today.getFullYear()}-${String(today.getMonth() + 1).padStart(2, '0')}-${String(today.getDate()).padStart(2, '0')}`;
  const currentMonthName = months?.[selectedMonthIndex] ?? '';
  const lastDayOfMonth = new Date(selectedYear, selectedMonthIndex + 1, 0).getDate();
  const filterMode = appointmentFilters?.mode ?? 'all';
  const appliedFilterMode = appliedAppointmentFilters?.mode ?? 'all';
  const titleLabels = {
    all: 'Turnos por Disciplina',
    professional: 'Turnos por Profesional',
    patient: 'Turnos por Paciente',
    time: 'Turnos por Horario',
  };
  const currentTitleLabel = titleLabels[appliedFilterMode] ?? titleLabels.all;
  const isDirectResultsView = appliedFilterMode !== 'all';

  const visibleAppointments = useMemo(() => {
    const monthAppointments = appointments.filter(app => app.monthIndex === selectedMonthIndex);

    return [...monthAppointments].sort(sortAppointmentsByStartAt);
  }, [appointments, selectedMonthIndex]);
  const selectedAppointmentCurrent = selectedAppointment
    ? visibleAppointments.find(appointment => appointment.id === selectedAppointment.id) ?? selectedAppointment
    : null;

  const appointmentsBySpecialty = useMemo(() => {
    return specialtiesList.map(spec => ({
      ...spec,
      appointments: visibleAppointments.filter(app => String(app.specialtyId) === String(spec.id)),
    }));
  }, [specialtiesList, visibleAppointments]);

  const getAppointmentDateKey = (appointment) => {
    return getRawAppointmentDateKey(appointment?.startAt);
  };

  const isTodayAppointment = (appointment) => getAppointmentDateKey(appointment) === todayKey;
  const canMarkSelectedAttendance = Boolean(
    selectedAppointmentCurrent
    && !selectedAppointmentCurrent.asistence
    && isTodayAppointment(selectedAppointmentCurrent)
  );

  useEffect(() => {
    if (!filterNotice) {
      return undefined;
    }

    setToastNotice(filterNotice);

    const timerId = setTimeout(() => {
      setToastNotice(null);
    }, 3200);

    return () => clearTimeout(timerId);
  }, [filterNotice]);

  const handleCloseModal = () => {
    if (isSubmittingAttendance) {
      return;
    }

    setSelectedAppointment(null);
  };

  const handleMarkAttendanceClick = async (appointmentId) => {
    const targetAppointment = selectedAppointmentCurrent && String(selectedAppointmentCurrent.id) === String(appointmentId)
      ? selectedAppointmentCurrent
      : visibleAppointments.find(appointment => String(appointment.id) === String(appointmentId));

    if (!targetAppointment || targetAppointment.asistence || !isTodayAppointment(targetAppointment) || isSubmittingAttendance) {
      return;
    }

    try {
      setIsSubmittingAttendance(true);
      await onMarkAttendance(targetAppointment.id);
      setSelectedAppointment(prev => (prev ? { ...prev, asistence: true, hasAttendanceData: true, status: 'Presente' } : prev));
    } finally {
      setIsSubmittingAttendance(false);
    }
  };

  const minuteOptions = [
    { value: '00', label: '00' },
    { value: '30', label: '30' },
  ];

  const hourOptions = Array.from({ length: 24 }, (_, hour) => ({
    value: String(hour).padStart(2, '0'),
    label: `${String(hour).padStart(2, '0')} hs`,
  }));

  return (
    <>
      <div className="card shadow-sm border-0 rounded-4 bg-white d-flex flex-column appointments-panel">
        <div className="d-flex align-items-center justify-content-between appointments-panel-header">
          <h1 className="fw-bold text-teal-custom appointments-panel-title">{currentTitleLabel}</h1>
          <span className="appointments-panel-count">{appointments.length} turnos</span>
        </div>

        <div className="appointments-filter-panel">
          <div className="appointments-filter-top">
            <div className="appointments-filter-mode">
              <label className="form-label appointments-filter-label" htmlFor="appointment-filter-mode">
                Filtrar por :
              </label>
              <AppointmentSelect
                value={filterMode}
                placeholder="Disciplina"
                options={[
                  { value: 'all', label: 'Disciplina' },
                  { value: 'professional', label: 'Profesional' },
                  { value: 'patient', label: 'Paciente' },
                  { value: 'time', label: 'Horario' },
                ]}
                onChange={(value) => onFilterModeChange?.(value)}
              />
            </div>

            <div className="appointments-filter-actions">
              <button type="button" className="btn btn-salud appointments-filter-apply" onClick={() => onApplyFilters?.()}>
                Aplicar filtros
              </button>
              <button type="button" className="btn btn-outline-secondary appointments-filter-clear" onClick={() => onClearFilters?.()}>
                Limpiar
              </button>
            </div>
          </div>

          {filterMode === 'professional' && (
            <div className="appointments-filter-block">
              <label className="form-label appointments-filter-label">Profesional</label>
              <SecretarySearchSelect
                value={appointmentFilters?.professionalId ?? ''}
                options={doctorsList.map(doctor => ({ value: doctor.id, label: doctor.name }))}
                placeholder="Buscar profesional"
                searchPlaceholder="Escribí el nombre del profesional"
                emptyText="No hay profesionales que coincidan"
                onChange={(value) => onFilterFieldChange?.('professionalId', value)}
              />
            </div>
          )}

          {filterMode === 'patient' && (
            <div className="appointments-filter-block">
              <label className="form-label appointments-filter-label">Paciente</label>
              <SecretarySearchSelect
                value={appointmentFilters?.patientId ?? ''}
                options={patients.map(patient => ({ value: patient.id, label: patient.name }))}
                placeholder="Buscar paciente"
                searchPlaceholder="Escribí el nombre del paciente"
                emptyText="No hay pacientes que coincidan"
                onChange={(value) => onFilterFieldChange?.('patientId', value)}
              />
            </div>
          )}

          {filterMode === 'time' && (
            <>
              <div className="appointments-filter-hint">
                <i className="bi bi-calendar3" />
                <span>La búsqueda horaria usa {currentMonthName} {selectedYear}. Elegí día, hora y minutos.</span>
              </div>

              <div className="appointments-time-grid">
                <div className="appointments-filter-block">
                  <label className="form-label appointments-filter-label" htmlFor="appointment-filter-day">Día</label>
                  <input
                    id="appointment-filter-day"
                    type="number"
                    className="form-control appointments-filter-input"
                    value={appointmentFilters?.day ?? ''}
                    onChange={(event) => onFilterFieldChange?.('day', event.target.value)}
                    min="1"
                    max={lastDayOfMonth}
                    placeholder="1"
                  />
                </div>

                <div className="appointments-filter-block">
                  <label className="form-label appointments-filter-label">Hora</label>
                  <AppointmentSelect
                    value={appointmentFilters?.hour ?? ''}
                    placeholder="Seleccionar hora"
                    options={hourOptions}
                    onChange={(value) => onFilterFieldChange?.('hour', value)}
                  />
                </div>

                <div className="appointments-filter-block">
                  <label className="form-label appointments-filter-label">Minutos</label>
                  <AppointmentSelect
                    value={appointmentFilters?.minute ?? '00'}
                    placeholder="00"
                    options={minuteOptions}
                    onChange={(value) => onFilterFieldChange?.('minute', value)}
                  />
                </div>
              </div>
            </>
          )}
        </div>

        {isDirectResultsView ? (
          <div className="flex-fill appointments-direct-view">
            {visibleAppointments.length === 0 ? (
              <div className="text-center text-muted small empty-appointments-message">
                No se encontraron turnos para el filtro aplicado.
              </div>
            ) : (
              <div className="appointments-results-grid">
                {visibleAppointments.map(appointment => {
                  const specialty = specialtiesList.find(spec => String(spec.id) === String(appointment.specialtyId));

                  return (
                    <button
                      type="button"
                      className="card h-100 border border-light-subtle rounded-3 shadow-sm position-relative transition-all-custom appointment-card-compact appointment-card-button appointment-card-filtered"
                      key={appointment.id}
                      onClick={() => setSelectedAppointment(appointment)}
                    >
                      <div className="d-flex align-items-start gap-2 appointment-card-filtered-inner">
                        <div className="rounded-circle bg-light d-flex align-items-center justify-content-center border specialty-icon-container appointment-card-filtered-icon">
                          <i className={`bi ${specialty?.icon ?? 'bi-calendar-event'} ${specialty?.color ?? 'text-teal-custom'}`} />
                        </div>

                        <div className="flex-fill min-w-0 text-start">
                          <h6 className="fw-bold mb-1 text-truncate">{appointment.doctorName}</h6>
                          <span className="text-muted d-block small appointment-specialty-name">{specialty?.name ?? 'Disciplina'}</span>

                          <div className="d-flex flex-wrap gap-1 mb-1 appointment-card-filtered-badges">
                            <span className={`badge rounded-pill px-2.5 py-1 text-uppercase small fw-bold ${appointment.asistence ? 'bg-success-subtle text-success' : appointment.hasAttendanceData ? 'bg-warning-subtle text-warning' : 'bg-secondary-subtle text-secondary'}`}>
                              {appointment.status}
                            </span>
                            <span className="badge rounded-pill bg-light text-secondary border px-2.5 py-1 small fw-medium">
                              {appointment.patientName}
                            </span>
                          </div>

                          <div className="text-muted font-monospace small appointment-meta appointment-meta-filtered">
                            <div>{appointment.stateText}</div>
                            <div>{appointment.designCode}</div>
                          </div>
                        </div>
                      </div>
                    </button>
                  );
                })}
              </div>
            )}
          </div>
        ) : (
          <div className="accordion flex-fill accordion-scroll" id="specialtyAccordion">
            {specialtiesList.length === 0 && (
              <div className="text-center text-muted small empty-appointments-message">
                No se pudieron cargar las disciplinas.
              </div>
            )}

            {appointmentsBySpecialty.map((spec, specIdx) => {
              const specAppointments = spec.appointments;

              return (
                <div className="accordion-item border-0 shadow-sm rounded-3 overflow-hidden specialty-accordion-item" key={spec.id}>
                  <h2 className="accordion-header">
                    <button
                      className={`accordion-button fw-bold text-teal-custom bg-light specialty-accordion-button ${specIdx !== 0 ? 'collapsed' : ''}`}
                      type="button"
                      data-bs-toggle="collapse"
                      data-bs-target={`#collapse-spec-${spec.id}`}
                      aria-expanded={specIdx === 0 ? 'true' : 'false'}
                      aria-controls={`collapse-spec-${spec.id}`}
                    >
                      <i className={`bi ${spec.icon} me-2 ${spec.color}`} />
                      Turnos de {spec.name}
                    </button>
                  </h2>
                  <div
                    id={`collapse-spec-${spec.id}`}
                    className={`accordion-collapse specialty-accordion-collapse collapse ${specIdx === 0 ? 'show' : ''}`}
                    data-bs-parent="#specialtyAccordion"
                  >
                    <div className="accordion-body bg-white specialty-accordion-body">
                      {specAppointments.length === 0 ? (
                        <div className="text-center text-muted small empty-appointments-message">
                          No hay turnos registrados para esta disciplina en el mes seleccionado.
                        </div>
                      ) : (
                        <div className="row g-2 appointments-list">
                          {specAppointments.map(appointment => (
                            <div className="col-12 col-md-6" key={appointment.id}>
                              <button
                                type="button"
                                className="card h-100 border border-light-subtle rounded-3 shadow-sm position-relative transition-all-custom appointment-card-compact appointment-card-button"
                                onClick={() => setSelectedAppointment(appointment)}
                              >
                                <div className="d-flex align-items-center gap-2">
                                  <div className="rounded-circle bg-light d-flex align-items-center justify-content-center border specialty-icon-container">
                                    <i className={`bi ${spec.icon} ${spec.color}`} />
                                  </div>

                                  <div className="flex-fill min-w-0 text-start">
                                    <h6 className="fw-bold mb-1 text-truncate">{appointment.doctorName}</h6>
                                    <span className="text-muted d-block small appointment-specialty-name">{spec.name}</span>

                                    <div className="d-flex flex-wrap gap-1 mb-2">
                                      <span className={`badge rounded-pill px-2.5 py-1 text-uppercase small fw-bold ${appointment.asistence ? 'bg-success-subtle text-success' : appointment.hasAttendanceData ? 'bg-warning-subtle text-warning' : 'bg-secondary-subtle text-secondary'}`}>
                                        {appointment.status}
                                      </span>
                                      <span className="badge rounded-pill bg-light text-secondary border px-2.5 py-1 small fw-medium">
                                        {appointment.patientName}
                                      </span>
                                    </div>

                                    <div className="text-muted font-monospace small appointment-meta">
                                      <div>{appointment.stateText}</div>
                                      <div>{appointment.designCode}</div>
                                    </div>
                                  </div>
                                </div>
                              </button>
                            </div>
                          ))}
                        </div>
                      )}
                    </div>
                  </div>
                </div>
              );
            })}
          </div>
        )}

        <div className="d-flex justify-content-center align-items-center gap-3 border-top text-secondary fw-semibold appointments-pagination">
          <button className="btn btn-link text-decoration-none text-teal-custom p-0 fw-bold" onClick={onMonthPrev}>
            &lt; Anterior
          </button>
          <span className="mx-2">
            | {months[selectedMonthIndex]} {selectedYear} |
          </span>
          <button className="btn btn-link text-decoration-none text-teal-custom p-0 fw-bold" onClick={onMonthNext}>
            Siguiente &gt;
          </button>
        </div>
      </div>

      {toastNotice && (
        <div
          className={`toast show appointments-filter-toast appointments-filter-toast-${toastNotice.type}`}
          role="status"
          aria-live="polite"
          aria-atomic="true"
        >
          <div className="d-flex align-items-start gap-2">
            <i className={`bi ${toastNotice.type === 'warning' ? 'bi-exclamation-triangle-fill' : 'bi-check-circle-fill'} appointments-filter-toast-icon`} />
            <div className="flex-fill">
              <strong className="d-block mb-1">
                {toastNotice.type === 'warning' ? 'Revisá el filtro' : 'Filtros aplicados'}
              </strong>
              <span>{toastNotice.message}</span>
            </div>
            <button
              type="button"
              className="btn-close"
              aria-label="Cerrar notificación"
              onClick={() => setToastNotice(null)}
            />
          </div>
        </div>
      )}

      {selectedAppointment && (
        <AppointmentDetailModal
          appointment={selectedAppointmentCurrent}
          specialtiesList={specialtiesList}
          doctorsList={doctorsList}
          isSubmittingAttendance={isSubmittingAttendance}
          canMarkSelectedAttendance={canMarkSelectedAttendance}
          isTodayAppointment={isTodayAppointment}
          onClose={handleCloseModal}
          onMarkAttendance={handleMarkAttendanceClick}
          onCancelAppointment={onCancelAppointment}
          onRescheduleAppointment={onRescheduleAppointment}
          isProcessingAppointment={isProcessingAppointment}
        />
      )}
    </>
  );
}
