import { useEffect, useRef, useState } from 'react';
import DatePicker from 'react-datepicker';
import { es } from 'date-fns/locale';
import AppointmentSelect from '../AppointmentSelect';
import {
  appointmentBaseUrl,
  appointmentDisciplineMap,
  buildAvailableTimes,
  buildMonthAvailability,
  getAuthToken,
  getDateParts,
  parseDateInput,
  toDateInput,
} from '../../../services/secretaryDashboardService';
import '../AppointmentsByDiscipline.css';

export default function AppointmentDetailModal({
  appointment,
  specialtiesList,
  doctorsList = [],
  isSubmittingAttendance,
  canMarkSelectedAttendance,
  isTodayAppointment,
  onClose,
  onMarkAttendance,
  onCancelAppointment,
  onRescheduleAppointment,
  isProcessingAppointment,
}) {
  const [showReschedule, setShowReschedule] = useState(false);
  const [rescheduleDate, setRescheduleDate] = useState('');
  const [rescheduleTime, setRescheduleTime] = useState('');
  const [rescheduleError, setRescheduleError] = useState('');
  const [availableTimes, setAvailableTimes] = useState([]);
  const [professionalAgenda, setProfessionalAgenda] = useState([]);
  const [monthAvailability, setMonthAvailability] = useState({ workingWeekdays: new Set(), days: [], byDate: {} });
  const [confirmCancel, setConfirmCancel] = useState(false);
  const [isLoadingAvailability, setIsLoadingAvailability] = useState(false);
  const [availabilityMonthDate, setAvailabilityMonthDate] = useState('');
  const agendaCacheRef = useRef([]);
  const occupiedCacheRef = useRef([]);
  const loadedMonthKeyRef = useRef('');

  const professionalId = appointment?.professionalId
    || doctorsList.find(doc => doc.name?.trim() === appointment?.doctorName?.trim())?.id;
  const specialtyId = appointment?.specialtyId;
  const discipline = professionalId && specialtyId ? appointmentDisciplineMap[specialtyId] : null;

  useEffect(() => {
    if (!showReschedule || !professionalId || !discipline) {
      const timer = setTimeout(() => {
        setProfessionalAgenda([]);
        setMonthAvailability({ workingWeekdays: new Set(), days: [], byDate: {} });
        setAvailableTimes([]);
        setIsLoadingAvailability(false);
      }, 0);
      return () => clearTimeout(timer);
    }

    const authToken = getAuthToken();
    if (!authToken) return;

    const monthKey = availabilityMonthDate || toDateInput(new Date());
    const monthParts = getDateParts(monthKey);
    if (!monthParts) return;

    const newLoadedKey = `${monthParts.year}-${String(monthParts.month).padStart(2, '0')}`;

    if (newLoadedKey === loadedMonthKeyRef.current && agendaCacheRef.current.length > 0) {
      if (rescheduleDate) {
        const slots = buildAvailableTimes(agendaCacheRef.current, rescheduleDate, 30, occupiedCacheRef.current);
        setAvailableTimes(slots);
      }
      return;
    }

    setIsLoadingAvailability(true);
    const controller = new AbortController();
    const headers = { Authorization: `Bearer ${authToken}` };

    Promise.all([
      fetch(`${appointmentBaseUrl()}/professionals/${professionalId}/agenda`, { headers, signal: controller.signal }),
      fetch(`${appointmentBaseUrl()}/appointments/discipline/${discipline}?professionalId=${professionalId}&year=${monthParts.year}&month=${monthParts.month}`, { headers, signal: controller.signal }),
    ])
      .then(async ([agendaRes, aptRes]) => {
        if (!agendaRes.ok) throw new Error();

        const agenda = await agendaRes.json();
        const normalizedAgenda = Array.isArray(agenda) ? agenda : [];
        setProfessionalAgenda(normalizedAgenda);
        agendaCacheRef.current = normalizedAgenda;

        const rawApts = aptRes.ok ? await aptRes.json() : [];
        const allApts = rawApts.flatMap(week => (week ?? []).flatMap(day => day.appointments ?? day.Appointments ?? []));
        const filteredApts = allApts.filter(apt => (apt.appointmentId ?? apt.AppointmentId) !== appointment.id);
        occupiedCacheRef.current = filteredApts;

        const monthPlan = buildMonthAvailability(normalizedAgenda, monthParts.year, monthParts.month - 1, 30, filteredApts);
        setMonthAvailability(monthPlan);
        loadedMonthKeyRef.current = newLoadedKey;

        if (rescheduleDate) {
          const slots = buildAvailableTimes(normalizedAgenda, rescheduleDate, 30, filteredApts);
          setAvailableTimes(slots);
        } else {
          setAvailableTimes([]);
        }

        setIsLoadingAvailability(false);
      })
      .catch(() => {
        const timer = setTimeout(() => {
          setProfessionalAgenda([]);
          setMonthAvailability({ workingWeekdays: new Set(), days: [], byDate: {} });
          setAvailableTimes([]);
          setIsLoadingAvailability(false);
        }, 0);
        return () => clearTimeout(timer);
      });

    return () => controller.abort();
  }, [showReschedule, professionalId, discipline, availabilityMonthDate, appointment?.id, rescheduleDate]);

  useEffect(() => {
    if (!showReschedule || !rescheduleDate) return;
    if (agendaCacheRef.current.length > 0) {
      const slots = buildAvailableTimes(agendaCacheRef.current, rescheduleDate, 30, occupiedCacheRef.current);
      setAvailableTimes(slots);
    }
  }, [showReschedule, rescheduleDate]);

  const weekdayToJsDay = { Sunday: 0, Monday: 1, Tuesday: 2, Wednesday: 3, Thursday: 4, Friday: 5, Saturday: 6 };
  const dayLabels = { Monday: 'Lunes', Tuesday: 'Martes', Wednesday: 'Miércoles', Thursday: 'Jueves', Friday: 'Viernes', Saturday: 'Sábado', Sunday: 'Domingo' };

  const agendaItems = (professionalAgenda ?? []).map(item => {
    const weekDay = item.weekDay ?? item.WeekDay;
    const startHour = String(item.startHour ?? item.StartHour ?? '').slice(0, 5);
    const endHour = String(item.endHour ?? item.EndHour ?? '').slice(0, 5);
    return { weekDay, dayLabel: dayLabels[weekDay] ?? weekDay, startHour, endHour };
  });

  const workingWeekdays = new Set(agendaItems.map(item => weekdayToJsDay[item.weekDay]).filter(d => d !== undefined));
  const availabilityByDate = monthAvailability?.byDate ?? {};

  const getDayClassName = (date) => {
    const key = toDateInput(date);
    const dayInfo = availabilityByDate[key];
    if (!dayInfo) return professionalId && workingWeekdays.has(date.getDay()) ? 'appointment-day-working' : 'appointment-day-off';
    if (!dayInfo.isWorkingDay) return 'appointment-day-off';
    if (dayInfo.status === 'full') return 'appointment-day-full';
    if (dayInfo.status === 'busy') return 'appointment-day-busy';
    return 'appointment-day-working';
  };

  const isSelectableDay = (date) => {
    if (!professionalId) return false;
    const key = toDateInput(date);
    const dayInfo = availabilityByDate[key];
    return dayInfo ? dayInfo.isWorkingDay : workingWeekdays.has(date.getDay());
  };

  if (!appointment) return null;

  const hasAttendance = appointment.asistence;
  const isToday = isTodayAppointment?.(appointment);
  const specialty = specialtiesList.find(
    spec => String(spec.id) === String(appointment.specialtyId),
  );
  const isProcessing = isSubmittingAttendance || isProcessingAppointment;

  const handleMarkAttendance = async () => {
    if (!canMarkSelectedAttendance || isProcessing) return;
    await onMarkAttendance(appointment.id);
  };

  const handleCancel = () => {
    if (isProcessing) return;
    setConfirmCancel(true);
  };

  const handleConfirmCancel = async () => {
    if (isProcessing || !onCancelAppointment) return;
    await onCancelAppointment(appointment.id);
    onClose();
  };

  const handleRescheduleConfirm = async () => {
    if (isProcessing || !onRescheduleAppointment) return;

    if (!rescheduleDate || !rescheduleTime) {
      setRescheduleError('Completá la fecha y hora del nuevo turno.');
      return;
    }

    const newStart = new Date(`${rescheduleDate}T${rescheduleTime}:00`);
    const newEnd = new Date(newStart);
    newEnd.setMinutes(newEnd.getMinutes() + 30);

    if (Number.isNaN(newStart.getTime())) {
      setRescheduleError('Fecha u hora inválida.');
      return;
    }

    setRescheduleError('');

    try {
      await onRescheduleAppointment(appointment.id, newStart.toISOString(), newEnd.toISOString());
      setShowReschedule(false);
      onClose();
    } catch {
      setRescheduleError('No se pudo reagendar el turno.');
    }
  };

  const buttonDisabled = !canMarkSelectedAttendance || isProcessing;

  const buttonLabel = hasAttendance
    ? 'Asistencia registrada'
    : !isToday
      ? 'Disponible el mismo día del turno'
      : isSubmittingAttendance
        ? 'Marcando...'
        : 'Marcar presente';

  const buttonClass = hasAttendance ? 'btn-success' : 'btn-salud';

  return (
    <div className="appointment-detail-modal-backdrop" role="presentation" onClick={onClose}>
      <section
        className="appointment-detail-modal"
        style={showReschedule ? { width: 'min(100%, 920px)' } : undefined}
        role="dialog"
        aria-modal="true"
        aria-labelledby="appointment-detail-title"
        onClick={event => event.stopPropagation()}
      >
        <button
          className="btn-close appointment-detail-modal-close"
          type="button"
          onClick={onClose}
          aria-label="Cerrar"
        />

        <div className="appointment-detail-modal-header">
          <span className="appointment-detail-eyebrow">Detalle del turno</span>
          <h2 id="appointment-detail-title">{appointment.patientName}</h2>
          <p>
            {appointment.stateText} &middot; {appointment.designCode}
          </p>
        </div>

        <div className="appointment-detail-grid">
          <div className="appointment-detail-item">
            <span>Profesional</span>
            <strong>{appointment.doctorName}</strong>
          </div>
          <div className="appointment-detail-item">
            <span>Disciplina</span>
            <strong>{specialty?.name ?? 'No disponible'}</strong>
          </div>
          <div className="appointment-detail-item">
            <span>Estado</span>
            <strong>{appointment.status}</strong>
          </div>
          <div className="appointment-detail-item">
            <span>Asistencia habilitada</span>
            <strong>{isToday ? 'Sí, hoy' : 'No, solo el día del turno'}</strong>
          </div>
          {appointment.patientEmail && (
            <div className="appointment-detail-item appointment-detail-item-full">
              <span>Email del paciente</span>
              <strong>{appointment.patientEmail}</strong>
            </div>
          )}
          {appointment.professionalEmail && (
            <div className="appointment-detail-item appointment-detail-item-full">
              <span>Email del profesional</span>
              <strong>{appointment.professionalEmail}</strong>
            </div>
          )}
        </div>

        {hasAttendance && (
          <div className="appointment-detail-feedback appointment-detail-feedback-success">
            La asistencia se registró correctamente y el turno quedó en estado presente.
          </div>
        )}

        {!hasAttendance && !isToday && (
          <div className="appointment-detail-feedback appointment-detail-feedback-warning text-center">
            Este turno no se puede marcar ahora.
            <br />
            Solo se permite marcar asistencia el mismo d&iacute;a del turno.
          </div>
        )}

        {confirmCancel && (
          <div className="border border-danger rounded-3 p-3 mt-3">
            <p className="fw-bold mb-3">¿Estás seguro de que querés cancelar este turno?</p>
            <p className="text-muted small mb-3">Esta acción no se puede deshacer.</p>
            <div className="d-flex gap-2 justify-content-end">
              <button
                type="button"
                className="btn btn-outline-secondary fw-semibold"
                onClick={() => setConfirmCancel(false)}
                disabled={isProcessing}
              >
                No, volver
              </button>
              <button
                type="button"
                className="btn btn-danger fw-semibold"
                onClick={handleConfirmCancel}
                disabled={isProcessing}
              >
                {isProcessingAppointment ? 'Cancelando...' : 'Sí, cancelar turno'}
              </button>
            </div>
          </div>
        )}

        <div className="appointment-detail-modal-actions">
          <button
            type="button"
            className={`btn fw-semibold ${buttonClass}`}
            onClick={handleMarkAttendance}
            disabled={buttonDisabled}
          >
            {buttonLabel}
          </button>

          {!hasAttendance && onCancelAppointment && !confirmCancel && (
            <button
              type="button"
              className="btn btn-outline-danger fw-semibold"
              onClick={handleCancel}
              disabled={isProcessing}
            >
              Cancelar turno
            </button>
          )}

          {onRescheduleAppointment && (
            <button
              type="button"
              className="btn btn-outline-primary fw-semibold"
              onClick={() => setShowReschedule(prev => !prev)}
              disabled={isProcessing}
            >
              {showReschedule ? 'Cerrar reagendar' : 'Reagendar'}
            </button>
          )}

          <button
            type="button"
            className="btn btn-outline-secondary"
            onClick={onClose}
            disabled={isProcessing}
          >
            Cerrar
          </button>
        </div>

        {showReschedule && (
          <div className="border rounded-3 p-3 bg-light mt-3">
            <h6 className="fw-bold mb-2">Reagendar turno</h6>
            <div className="row g-3">
              <div className="col-12 col-lg-6">
                <section className="appointment-availability-side-panel">
                  <div className="appointment-schedule-grid">
                    <label className="form-label fw-semibold">Seleccionar horario</label>
                    <AppointmentSelect
                      value={rescheduleTime}
                      placeholder={availableTimes.length === 0 ? 'Sin horarios' : 'Seleccionar hora'}
                      options={availableTimes.map(time => ({ value: time, label: time }))}
                      onChange={(time) => { setRescheduleTime(time); setRescheduleError(''); }}
                      disabled={availableTimes.length === 0}
                    />
                  </div>
                  <div className="appointment-professional-agenda">
                    <div className="appointment-professional-agenda-header fw-bold">
                      <i className="bi bi-clock" />
                      <div>
                        <span>Días de atención</span>
                      </div>
                    </div>
                    {agendaItems.length > 0 ? (
                      <div className="appointment-professional-agenda-list">
                        {agendaItems.map((agenda, index) => (
                          <div className="appointment-professional-agenda-item" key={`${agenda.weekDay}-${agenda.startHour}-${agenda.endHour}-${index}`}>
                            <span>{agenda.dayLabel}</span>
                            <strong>{agenda.startHour} a {agenda.endHour}</strong>
                          </div>
                        ))}
                      </div>
                    ) : (
                      <p className="appointment-professional-agenda-empty">
                        {isLoadingAvailability ? 'Cargando...' : 'Sin horarios de atención'}
                      </p>
                    )}
                  </div>
                  {rescheduleError && (
                    <div className="text-danger small mt-2">{rescheduleError}</div>
                  )}
                  <button
                    type="button"
                    className="btn btn-salud btn-sm w-100 fw-semibold"
                    onClick={handleRescheduleConfirm}
                    disabled={isProcessing || availableTimes.length === 0}
                  >
                    {isProcessingAppointment ? 'Reagendando...' : 'Confirmar reagendamiento'}
                  </button>
                </section>
              </div>
              <div className="col-12 col-lg-6">
                <section className="appointment-availability-calendar-panel">
                  <div className="appointment-availability-header">
                    <i className="bi bi-calendar-week" />
                    <strong>Seleccioná la nueva fecha</strong>
                  </div>
                  <div className="appointment-availability-legend">
                    <span className="appointment-availability-legend-item appointment-day-working">Disponible</span>
                    <span className="appointment-availability-legend-item appointment-day-busy">Con reservas</span>
                    <span className="appointment-availability-legend-item appointment-day-off">No trabaja</span>
                  </div>
                  <DatePicker
                    inline
                    selected={rescheduleDate ? parseDateInput(rescheduleDate) : null}
                    onChange={(date) => { setRescheduleDate(toDateInput(date)); setRescheduleTime(''); setRescheduleError(''); }}
                    onMonthChange={(date) => setAvailabilityMonthDate(toDateInput(date))}
                    minDate={new Date()}
                    locale={es}
                    dateFormat="dd/MM/yyyy"
                    className="form-control bg-light appointment-date-picker appointment-inline-picker"
                    calendarClassName="appointment-inline-calendar"
                    dayClassName={getDayClassName}
                    filterDate={isSelectableDay}
                    showPopperArrow={false}
                  />
                </section>
              </div>
            </div>
          </div>
        )}
      </section>
    </div>
  );
}
