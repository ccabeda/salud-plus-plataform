import { useMemo } from 'react';
import DatePicker from 'react-datepicker';
import { es } from 'date-fns/locale';
import './PatientAppointmentCalendar.css';

function getDateKey(date) {
  const resolvedDate = date instanceof Date ? date : new Date(date);

  if (Number.isNaN(resolvedDate.getTime())) {
    return '';
  }

  const year = resolvedDate.getFullYear();
  const month = String(resolvedDate.getMonth() + 1).padStart(2, '0');
  const day = String(resolvedDate.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
}

function formatSelectedDate(date) {
  return new Intl.DateTimeFormat('es-AR', {
    weekday: 'long',
    day: '2-digit',
    month: 'long',
  }).format(date);
}

export default function PatientAppointmentCalendar({
  selectedDate,
  onDateChange,
  onMonthChange,
  appointments,
  loading,
  error,
}) {
  const appointmentsByDate = useMemo(() => appointments.reduce((accumulator, appointment) => {
    if (!appointment.dateKey) {
      return accumulator;
    }

    accumulator[appointment.dateKey] = [...(accumulator[appointment.dateKey] ?? []), appointment];
    return accumulator;
  }, {}), [appointments]);

  const selectedDateKey = getDateKey(selectedDate);
  const appointmentDates = useMemo(() => new Set(Object.keys(appointmentsByDate)), [appointmentsByDate]);
  const selectedAppointments = [...(appointmentsByDate[selectedDateKey] ?? [])]
    .sort((first, second) => new Date(first.startAt) - new Date(second.startAt));

  const getDayClassName = (date) => {
    const dateKey = getDateKey(date);
    const classes = [];

    if (dateKey === selectedDateKey) {
      classes.push('patient-appointment-day-selected');
    }

    if (appointmentDates.has(dateKey)) {
      classes.push('patient-appointment-day-busy');
    } else {
      classes.push('patient-appointment-day-empty');
    }

    return classes.join(' ');
  };

  return (
    <section className="patient-calendar-card">
      <div className="patient-calendar-heading">
        <div>
          <span className="patient-calendar-eyebrow">Agenda mensual</span>
          
        </div>
        <span className="patient-calendar-counter">
          {appointments.length} {appointments.length === 1 ? 'turno' : 'turnos'}
        </span>
      </div>

      {error && (
        <div className="patient-calendar-alert">
          <i className="bi bi-exclamation-circle" />
          {error}
        </div>
      )}

      <div className="patient-calendar-layout">
        <div className="patient-calendar-picker-panel">
          {loading && (
            <div className="patient-calendar-loading" aria-live="polite">
              <span className="spinner-border spinner-border-sm" aria-hidden="true" />
              Cargando turnos...
            </div>
          )}

          <DatePicker
            selected={selectedDate}
            onChange={(date) => date && onDateChange(date)}
            onMonthChange={onMonthChange}
            locale={es}
            dateFormat="dd/MM/yyyy"
            inline
            calendarClassName="patient-appointment-inline-calendar"
            dayClassName={getDayClassName}
            showPopperArrow={false}
          />
        </div>

        <div className="patient-calendar-detail-panel">
          <div className="patient-calendar-detail-heading">
            <span>{formatSelectedDate(selectedDate)}</span>
            <strong>{selectedAppointments.length}</strong>
          </div>

          {selectedAppointments.length === 0 ? (
            <div className="patient-calendar-empty">
              <i className="bi bi-calendar2-check" />
              <p>No tenes turnos para este dia.</p>
            </div>
          ) : (
            <div className="patient-calendar-appointment-list">
              {selectedAppointments.map((appointment) => (
                <article className="patient-calendar-appointment" key={appointment.id}>
                  <div className="patient-calendar-time">
                    <i className="bi bi-clock" />
                    <span>
                      {appointment.timeLabel}
                      {appointment.endTimeLabel ? ` - ${appointment.endTimeLabel}` : ''}
                    </span>
                  </div>

                  <div className="patient-calendar-professional">
                    <strong>{appointment.professionalName}</strong>
                    <span>{appointment.specialtyName}</span>
                  </div>

                  <span className="patient-calendar-status">
                    {appointment.statusLabel}
                  </span>
                </article>
              ))}
            </div>
          )}
        </div>
      </div>
    </section>
  );
}
