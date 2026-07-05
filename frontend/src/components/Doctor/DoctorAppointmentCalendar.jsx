import { useMemo, useState } from 'react';
import DatePicker from 'react-datepicker';
import { es } from 'date-fns/locale';
import './DoctorAppointmentCalendar.css';

const getDateKey = (date) => {
  const resolvedDate = date instanceof Date ? date : new Date(date);

  if (Number.isNaN(resolvedDate.getTime())) {
    return '';
  }

  const year = resolvedDate.getFullYear();
  const month = String(resolvedDate.getMonth() + 1).padStart(2, '0');
  const day = String(resolvedDate.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
};

const formatSelectedDate = (date) => new Intl.DateTimeFormat('es-AR', {
  weekday: 'long',
  day: '2-digit',
  month: 'long',
}).format(date);

const dayLabels = {
  Sunday: 'Domingo',
  Monday: 'Lunes',
  Tuesday: 'Martes',
  Wednesday: 'Miércoles',
  Thursday: 'Jueves',
  Friday: 'Viernes',
  Saturday: 'Sábado',
};

const weekdayToJsDay = {
  Sunday: 0,
  Monday: 1,
  Tuesday: 2,
  Wednesday: 3,
  Thursday: 4,
  Friday: 5,
  Saturday: 6,
};

const formatTime = (value) => String(value ?? '').slice(0, 5);

const getInputDateValue = (date) => {
  const resolvedDate = date instanceof Date ? date : new Date(date);

  if (Number.isNaN(resolvedDate.getTime())) {
    return '';
  }

  return getDateKey(resolvedDate);
};

const buildIsoDateTime = (dateValue, timeValue) => {
  if (!dateValue || !timeValue) {
    return null;
  }

  const [year, month, day] = dateValue.split('-').map(Number);
  const [hours, minutes] = timeValue.split(':').map(Number);
  const date = new Date(year, month - 1, day, hours, minutes, 0, 0);

  if (Number.isNaN(date.getTime())) {
    return null;
  }

  return date.toISOString();
};

const addMinutes = (timeValue, minutesToAdd) => {
  const [hours, minutes] = String(timeValue).split(':').map(Number);
  const date = new Date(2000, 0, 1, hours, minutes + minutesToAdd, 0, 0);
  return `${String(date.getHours()).padStart(2, '0')}:${String(date.getMinutes()).padStart(2, '0')}`;
};

const isTimeBefore = (first, second) => first.localeCompare(second) < 0;

const getTimeMinutes = (timeValue) => {
  const [hours, minutes] = String(timeValue ?? '').split(':').map(Number);

  if (!Number.isFinite(hours) || !Number.isFinite(minutes)) {
    return null;
  }

  return hours * 60 + minutes;
};

const doTimeRangesOverlap = (firstStart, firstEnd, secondStart, secondEnd) => (
  firstStart < secondEnd && secondStart < firstEnd
);

const normalizeAgendaItem = (item) => {
  const weekDay = item.weekDay ?? item.WeekDay;

  return {
    weekDay,
    dayNumber: weekdayToJsDay[weekDay],
    dayLabel: dayLabels[weekDay] ?? weekDay,
    startHour: formatTime(item.startHour ?? item.StartHour),
    endHour: formatTime(item.endHour ?? item.EndHour),
  };
};

const formatDateOption = (date) => new Intl.DateTimeFormat('es-AR', {
  weekday: 'long',
  day: '2-digit',
  month: '2-digit',
}).format(date);

const buildWorkingDateOptions = (agendaItems, baseDate) => {
  if (agendaItems.length === 0) {
    return [];
  }

  const options = [];
  const today = new Date();
  const firstDayOfMonth = new Date(baseDate.getFullYear(), baseDate.getMonth(), 1);
  const lastDayOfMonth = new Date(baseDate.getFullYear(), baseDate.getMonth() + 1, 0);
  const date = firstDayOfMonth < today
    ? new Date(today.getFullYear(), today.getMonth(), today.getDate())
    : firstDayOfMonth;

  while (date <= lastDayOfMonth) {
    const dayAgenda = agendaItems.filter(item => item.dayNumber === date.getDay());

    if (dayAgenda.length > 0) {
      const value = getDateKey(date);
      options.push({
        value,
        label: formatDateOption(date),
        detail: dayAgenda.map(item => `${item.startHour} a ${item.endHour}`).join(' · '),
      });
    }

    date.setDate(date.getDate() + 1);
  }

  return options;
};

const buildTimeOptions = (agendaItems, dateValue, selectedStartTime = '') => {
  if (!dateValue) {
    return { startOptions: [], endOptions: [] };
  }

  const [year, month, day] = dateValue.split('-').map(Number);
  const selectedDate = new Date(year, month - 1, day);
  const dayAgenda = agendaItems.filter(item => item.dayNumber === selectedDate.getDay());
  const startOptions = [];
  const endOptions = [];

  dayAgenda.forEach((agenda) => {
    let current = agenda.startHour;

    while (current && isTimeBefore(current, agenda.endHour)) {
      startOptions.push({ value: current, label: current });
      current = addMinutes(current, 30);
    }

    if (selectedStartTime && selectedStartTime >= agenda.startHour && isTimeBefore(selectedStartTime, agenda.endHour)) {
      let end = addMinutes(selectedStartTime, 30);

      while (end && end <= agenda.endHour) {
        endOptions.push({ value: end, label: end });
        end = addMinutes(end, 30);
      }
    }
  });

  const uniqueByValue = options => Array.from(
    new Map(options.map(option => [option.value, option])).values()
  );

  return {
    startOptions: uniqueByValue(startOptions),
    endOptions: uniqueByValue(endOptions),
  };
};

function CalendarBlockSelect({
  id,
  label,
  value,
  placeholder,
  options,
  error,
  isOpen,
  disabled,
  onToggle,
  onChange,
}) {
  const selectedOption = options.find(option => option.value === value);

  return (
    <label>
      {label}
      <div className={`doctor-calendar-select ${isOpen ? 'is-open' : ''} ${disabled ? 'is-disabled' : ''}`}>
        <button
          className={`doctor-calendar-select-trigger ${error ? 'is-invalid' : ''}`}
          type="button"
          onClick={onToggle}
          disabled={disabled}
        >
          <span className={selectedOption ? '' : 'doctor-calendar-select-placeholder'}>
            {selectedOption?.label ?? placeholder}
          </span>
          <i className={`bi ${isOpen ? 'bi-chevron-up' : 'bi-chevron-down'}`} />
        </button>
        {isOpen && !disabled && (
          <div className="doctor-calendar-select-menu">
            {options.length === 0 ? (
              <div className="doctor-calendar-select-empty">{placeholder}</div>
            ) : (
              options.map(option => (
                <button
                  className={`doctor-calendar-select-option ${option.value === value ? 'is-selected' : ''}`}
                  key={`${id}-${option.value}`}
                  type="button"
                  onClick={() => onChange(option.value)}
                >
                  <span>{option.label}</span>
                  {option.detail && <small>{option.detail}</small>}
                </button>
              ))
            )}
          </div>
        )}
      </div>
      {error && <small>{error}</small>}
    </label>
  );
}

export default function DoctorAppointmentCalendar({
  selectedDate,
  onDateChange,
  onMonthChange,
  appointments,
  professionalAgenda = [],
  loading,
  error,
  onCreateBlock,
  creatingBlock,
}) {
  const [isBlockModalOpen, setIsBlockModalOpen] = useState(false);
  const [blockForm, setBlockForm] = useState({
    date: getInputDateValue(selectedDate),
    startTime: '',
    endTime: '',
    reason: '',
  });
  const [blockErrors, setBlockErrors] = useState({});
  const [blockMessage, setBlockMessage] = useState(null);
  const [openBlockSelect, setOpenBlockSelect] = useState('');
  const agendaItems = useMemo(() => (professionalAgenda ?? []).map(normalizeAgendaItem), [professionalAgenda]);
  const workingWeekdays = useMemo(() => new Set(
    agendaItems.map(item => item.dayNumber).filter(dayNumber => dayNumber !== undefined)
  ), [agendaItems]);
  const dateOptions = useMemo(() => buildWorkingDateOptions(agendaItems, selectedDate), [agendaItems, selectedDate]);
  const { startOptions, endOptions } = useMemo(() => (
    buildTimeOptions(agendaItems, blockForm.date, blockForm.startTime)
  ), [agendaItems, blockForm.date, blockForm.startTime]);
  const appointmentsByDate = useMemo(() => appointments.reduce((acc, appointment) => {
    if (!appointment.dateKey) {
      return acc;
    }

    acc[appointment.dateKey] = [...(acc[appointment.dateKey] ?? []), appointment];
    return acc;
  }, {}), [appointments]);
  const selectedDateKey = getDateKey(selectedDate);
  const selectedAppointments = [...(appointmentsByDate[selectedDateKey] ?? [])]
    .sort((first, second) => new Date(first.startAt) - new Date(second.startAt));
  const appointmentDates = useMemo(() => new Set(Object.keys(appointmentsByDate)), [appointmentsByDate]);

  const getDayClassName = (date) => {
    const dateKey = getDateKey(date);
    const classes = [];

    if (dateKey === selectedDateKey) {
      classes.push('appointment-day-selected');
    }

    if (!workingWeekdays.has(date.getDay())) {
      classes.push('appointment-day-off');
    } else if (appointmentDates.has(dateKey)) {
      classes.push('appointment-day-busy');
    } else {
      classes.push('appointment-day-working');
    }

    return classes.join(' ');
  };
  const handleMonthChange = (date) => {
    onMonthChange(date);
  };
  const today = new Date();
  const todayStart = new Date(today.getFullYear(), today.getMonth(), today.getDate());
  const minDate = todayStart;
  const isSelectableDay = (date) => (
    date >= todayStart
    && workingWeekdays.has(date.getDay())
  );

  const handleOpenBlockModal = () => {
    const selectedDateKey = getInputDateValue(selectedDate);
    const firstWorkingDate = dateOptions.find(option => option.value >= getInputDateValue(today));
    const selectedDateIsWorking = selectedDate >= todayStart && workingWeekdays.has(selectedDate.getDay());

    setBlockForm({
      date: selectedDateIsWorking ? selectedDateKey : firstWorkingDate?.value ?? '',
      startTime: '',
      endTime: '',
      reason: '',
    });
    setBlockErrors({});
    setBlockMessage(null);
    setOpenBlockSelect('');
    setIsBlockModalOpen(true);
  };

  const handleCloseBlockModal = () => {
    if (creatingBlock) {
      return;
    }

    setIsBlockModalOpen(false);
  };

  const handleBlockFieldChange = (field, value) => {
    setBlockForm((current) => ({
      ...current,
      [field]: value,
      ...(field === 'date' ? { startTime: '', endTime: '' } : {}),
      ...(field === 'startTime' ? { endTime: '' } : {}),
    }));
    setBlockErrors((current) => ({ ...current, [field]: '' }));
    setBlockMessage(null);
    setOpenBlockSelect('');
  };

  const validateBlockForm = () => {
    const nextErrors = {};
    const startAt = buildIsoDateTime(blockForm.date, blockForm.startTime);
    const endAt = buildIsoDateTime(blockForm.date, blockForm.endTime);

    if (!blockForm.date) {
      nextErrors.date = 'Seleccioná una fecha.';
    }

    if (!blockForm.startTime) {
      nextErrors.startTime = 'Indicá la hora de inicio.';
    }

    if (!blockForm.endTime) {
      nextErrors.endTime = 'Indicá la hora de fin.';
    }

    if (startAt && endAt && new Date(startAt) >= new Date(endAt)) {
      nextErrors.endTime = 'La hora de fin debe ser posterior a la hora de inicio.';
    }

    if (!nextErrors.startTime && !nextErrors.endTime) {
      const selectedStartMinutes = getTimeMinutes(blockForm.startTime);
      const selectedEndMinutes = getTimeMinutes(blockForm.endTime);
      const conflictingAppointment = (appointmentsByDate[blockForm.date] ?? []).find((appointment) => {
        const appointmentStartMinutes = getTimeMinutes(appointment.startTimeValue);
        const appointmentEndMinutes = getTimeMinutes(appointment.endTimeValue);

        if (
          selectedStartMinutes === null
          || selectedEndMinutes === null
          || appointmentStartMinutes === null
          || appointmentEndMinutes === null
        ) {
          return false;
        }

        return doTimeRangesOverlap(
          selectedStartMinutes,
          selectedEndMinutes,
          appointmentStartMinutes,
          appointmentEndMinutes
        );
      });

      if (conflictingAppointment) {
        const conflictType = conflictingAppointment.isSpecialAppointment ? 'bloqueo' : 'turno';
        nextErrors.startTime = `Ya existe un ${conflictType} en ese horario.`;
        nextErrors.endTime = 'Elegí un horario libre.';
      }
    }

    if (!blockForm.reason.trim()) {
      nextErrors.reason = 'Indicá el motivo del bloqueo.';
    }

    setBlockErrors(nextErrors);
    return { isValid: Object.keys(nextErrors).length === 0, startAt, endAt };
  };

  const handleCreateBlock = async (event) => {
    event.preventDefault();
    setBlockMessage(null);
    const { isValid, startAt, endAt } = validateBlockForm();

    if (!isValid) {
      return;
    }

    try {
      await onCreateBlock({
        startAt,
        endAt,
        reason: blockForm.reason.trim(),
      });
      setBlockMessage({ type: 'success', text: 'Horario bloqueado correctamente.' });
      window.setTimeout(() => {
        setIsBlockModalOpen(false);
      }, 900);
    } catch (createError) {
      setBlockMessage({
        type: 'danger',
        text: createError.message || 'No se pudo bloquear el horario seleccionado.',
      });
    }
  };

  return (
    <section className="doctor-calendar-card">
      <div className="doctor-calendar-heading">
        <div>
          <span className="doctor-calendar-eyebrow">Agenda mensual</span>
          <h4>Turnos programados</h4>
        </div>
        <div className="doctor-calendar-heading-actions">
          <button className="doctor-calendar-block-button" type="button" onClick={handleOpenBlockModal}>
            <i className="bi bi-lock-fill" />
            Bloquear horario
          </button>
          <span className="doctor-calendar-counter">
            {appointments.length} {appointments.length === 1 ? 'turno' : 'turnos'}
          </span>
        </div>
      </div>

      {error && (
        <div className="doctor-calendar-alert">
          <i className="bi bi-exclamation-circle" />
          {error}
        </div>
      )}

      <div className="doctor-calendar-layout">
        <div className="doctor-calendar-picker-panel">
          {loading && (
            <div className="doctor-calendar-loading" aria-live="polite">
              <span className="spinner-border spinner-border-sm" aria-hidden="true" />
              Cargando turnos...
            </div>
          )}
          <DatePicker
            selected={selectedDate}
            onChange={date => date && onDateChange(date)}
            onMonthChange={handleMonthChange}
            minDate={minDate}
            locale={es}
            dateFormat="dd/MM/yyyy"
            inline
            calendarClassName="appointment-inline-calendar doctor-appointment-inline-calendar"
            dayClassName={getDayClassName}
            filterDate={isSelectableDay}
            showPopperArrow={false}
          />
        </div>

        <div className="doctor-calendar-detail-panel">
          <div className="doctor-calendar-detail-heading">
            <span>{formatSelectedDate(selectedDate)}</span>
            <strong>{selectedAppointments.length}</strong>
          </div>

          {selectedAppointments.length === 0 ? (
            <div className="doctor-calendar-empty">
              <i className="bi bi-calendar2-check" />
              <p>No hay turnos programados para este día.</p>
            </div>
          ) : (
            <div className="doctor-calendar-appointment-list">
              {selectedAppointments.map(appointment => (
                <article className="doctor-calendar-appointment" key={appointment.id}>
                  <div className="doctor-calendar-time">
                    <i className="bi bi-clock" />
                    <span>
                      {appointment.time}
                      {appointment.endTime ? ` - ${appointment.endTime}` : ''}
                    </span>
                  </div>
                  <div className="doctor-calendar-patient">
                    <strong>{appointment.patientName}</strong>
                    <span>{appointment.specialtyName}</span>
                  </div>
                  <div className="doctor-calendar-extra">
                    {appointment.patientEmail && (
                      <span>
                        <i className="bi bi-envelope" />
                        {appointment.patientEmail}
                      </span>
                    )}
                  </div>
                  <span className={`doctor-calendar-status doctor-calendar-status-${appointment.status.toLowerCase()}`}>
                    {appointment.status}
                  </span>
                </article>
              ))}
            </div>
          )}
        </div>
      </div>

      {isBlockModalOpen && (
        <div className="doctor-calendar-modal-backdrop" role="presentation" onMouseDown={handleCloseBlockModal}>
          <form className="doctor-calendar-modal" onSubmit={handleCreateBlock} onMouseDown={(event) => event.stopPropagation()} noValidate>
            <div className="doctor-calendar-modal-header">
              <div>
                <span>Agenda profesional</span>
                <h5>Bloquear horario</h5>
              </div>
              <button className="doctor-calendar-modal-close" type="button" onClick={handleCloseBlockModal} disabled={creatingBlock}>
                <i className="bi bi-x-lg" />
              </button>
            </div>

            <div className="doctor-calendar-modal-grid">
              <CalendarBlockSelect
                id="block-date"
                label="Fecha"
                value={blockForm.date}
                placeholder={dateOptions.length === 0 ? 'Sin días disponibles' : 'Seleccionar fecha'}
                options={dateOptions}
                error={blockErrors.date}
                isOpen={openBlockSelect === 'date'}
                disabled={creatingBlock || dateOptions.length === 0}
                onToggle={() => setOpenBlockSelect(openBlockSelect === 'date' ? '' : 'date')}
                onChange={(date) => handleBlockFieldChange('date', date)}
              />

              <CalendarBlockSelect
                id="block-start"
                label="Inicio"
                value={blockForm.startTime}
                placeholder={startOptions.length === 0 ? 'Sin horarios' : 'Seleccionar inicio'}
                options={startOptions}
                error={blockErrors.startTime}
                isOpen={openBlockSelect === 'startTime'}
                disabled={creatingBlock || startOptions.length === 0}
                onToggle={() => setOpenBlockSelect(openBlockSelect === 'startTime' ? '' : 'startTime')}
                onChange={(startTime) => handleBlockFieldChange('startTime', startTime)}
              />

              <CalendarBlockSelect
                id="block-end"
                label="Fin"
                value={blockForm.endTime}
                placeholder="Seleccionar hora de fin"
                options={endOptions}
                error={blockErrors.endTime}
                isOpen={openBlockSelect === 'endTime'}
                disabled={creatingBlock || endOptions.length === 0}
                onToggle={() => setOpenBlockSelect(openBlockSelect === 'endTime' ? '' : 'endTime')}
                onChange={(endTime) => handleBlockFieldChange('endTime', endTime)}
              />
            </div>

            <label className="doctor-calendar-modal-reason">
              Motivo
              <textarea
                className={blockErrors.reason ? 'is-invalid' : ''}
                value={blockForm.reason}
                rows="3"
                placeholder="Ej: capacitación, reunión clínica, ausencia programada"
                onChange={(event) => handleBlockFieldChange('reason', event.target.value)}
                disabled={creatingBlock}
              />
              {blockErrors.reason && <small>{blockErrors.reason}</small>}
            </label>

            {blockMessage && (
              <div className={`doctor-calendar-modal-message doctor-calendar-modal-message-${blockMessage.type}`}>
                {blockMessage.text}
              </div>
            )}

            <div className="doctor-calendar-modal-actions">
              <button className="btn btn-outline-secondary" type="button" onClick={handleCloseBlockModal} disabled={creatingBlock}>
                Cancelar
              </button>
              <button className="btn btn-salud" type="submit" disabled={creatingBlock}>
                {creatingBlock ? 'Bloqueando...' : 'Guardar bloqueo'}
              </button>
            </div>
          </form>
        </div>
      )}
    </section>
  );
}
