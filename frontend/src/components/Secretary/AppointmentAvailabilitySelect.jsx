import { useMemo } from 'react';
import DatePicker from 'react-datepicker';
import { es } from 'date-fns/locale';
import AppointmentSelect from './AppointmentSelect';
import {
  formatAppointmentTime,
  getDateKey,
  isAppointmentStillActive,
} from '../../services/secretaryDashboardService';

const dayLabels = {
  Monday: 'Lunes',
  Tuesday: 'Martes',
  Wednesday: 'Miércoles',
  Thursday: 'Jueves',
  Friday: 'Viernes',
  Saturday: 'Sábado',
  Sunday: 'Domingo',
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

function formatTime(value) {
  if (!value) {
    return '';
  }

  return String(value).slice(0, 5);
}

function normalizeAgendaItem(item) {
  const weekDay = item.weekDay ?? item.WeekDay;
  const startHour = item.startHour ?? item.StartHour;
  const endHour = item.endHour ?? item.EndHour;

  return {
    weekDay,
    dayLabel: dayLabels[weekDay] ?? weekDay,
    startHour: formatTime(startHour),
    endHour: formatTime(endHour),
  };
}

function toLocalDateKey(date) {
  return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
}

export default function AppointmentAvailabilitySelect({
  appointmentData,
  availableTimes,
  selectedDoctorId,
  selectedPatientActiveAppointments = [],
  professionalAgenda,
  monthAvailability,
  isLoadingAvailability,
  onAvailabilityMonthChange,
  parseDateInput,
  toDateInput,
  onAppointmentDataChange,
}) {
  const agendaItems = useMemo(() => (professionalAgenda ?? []).map(normalizeAgendaItem), [professionalAgenda]);
  const workingWeekdays = useMemo(() => new Set(
    agendaItems
      .map(item => weekdayToJsDay[item.weekDay])
      .filter(dayNumber => dayNumber !== undefined)
  ), [agendaItems]);
  const availabilityByDate = monthAvailability?.byDate ?? {};
  const hasAvailabilityData = (monthAvailability?.days ?? []).length > 0;
  const selectedDayInfo = appointmentData.date ? availabilityByDate[appointmentData.date] : null;
  const reservedRanges = selectedDayInfo?.occupiedRanges ?? [];
  const patientReservedRanges = useMemo(() => (
    selectedPatientActiveAppointments
      .filter(appointment => (
        isAppointmentStillActive(appointment)
        && getDateKey(appointment.startAt ?? appointment.StartAt) === appointmentData.date
      ))
      .map(appointment => {
        const start = formatAppointmentTime(appointment.startAt ?? appointment.StartAt);
        const end = formatAppointmentTime(appointment.endAt ?? appointment.EndAt);

        return {
          label: `${start} a ${end}`,
        };
      })
  ), [selectedPatientActiveAppointments, appointmentData.date]);
  const shouldHideSelectedDate = !selectedDoctorId
    || isLoadingAvailability
    || !selectedDayInfo
    || !selectedDayInfo.isWorkingDay;
  const shouldRenderCalendar = Boolean(selectedDoctorId && hasAvailabilityData);

  const getDayClassName = (date) => {
    const dayInfo = availabilityByDate[toLocalDateKey(date)];

    if (!dayInfo) {
      return selectedDoctorId && workingWeekdays.has(date.getDay())
        ? 'appointment-day-working'
        : 'appointment-day-off';
    }

    if (!dayInfo.isWorkingDay) {
      return 'appointment-day-off';
    }

    if (dayInfo.status === 'full') {
      return 'appointment-day-full';
    }

    if (dayInfo.status === 'busy') {
      return 'appointment-day-busy';
    }

    return 'appointment-day-working';
  };

  const isSelectableDay = (date) => {
    const dayInfo = availabilityByDate[toLocalDateKey(date)];
    if (!selectedDoctorId) {
      return false;
    }

    return dayInfo ? dayInfo.isWorkingDay : workingWeekdays.has(date.getDay());
  };

  return (
    <div className="appointment-availability-layout">
      <section className="appointment-availability-calendar-panel">
        <div className="appointment-professional-agenda-header appointment-availability-header">
          <i className="bi bi-calendar-week" />
          <div>
            <strong>
              {selectedDoctorId ? 'Días con disponibilidad del profesional' : 'Seleccioná un médico para ver la disponibilidad'}
            </strong>
          </div>
        </div>

        <div className="appointment-availability-legend">
          <span className="appointment-availability-legend-item appointment-day-working">Disponible</span>
          <span className="appointment-availability-legend-item appointment-day-busy">Con reservas</span>
          <span className="appointment-availability-legend-item appointment-day-off">No trabaja</span>
        </div>

        {shouldRenderCalendar ? (
          <DatePicker
            inline
            selected={shouldHideSelectedDate ? null : parseDateInput(appointmentData.date)}
            onChange={(date) => onAppointmentDataChange({ ...appointmentData, date: toDateInput(date) })}
            onMonthChange={(date) => onAvailabilityMonthChange?.(toDateInput(date))}
            minDate={new Date()}
            locale={es}
            dateFormat="dd/MM/yyyy"
            className="form-control bg-light appointment-date-picker appointment-inline-picker"
            calendarClassName="appointment-inline-calendar"
            dayClassName={getDayClassName}
            filterDate={isSelectableDay}
            showPopperArrow={false}
          />
        ) : (
          <div className="appointment-calendar-placeholder">
            <i className="bi bi-calendar2-week" />
            <span>
              {selectedDoctorId ? 'Cargando disponibilidad...' : 'Seleccioná un médico para ver el calendario.'}
            </span>
          </div>
        )}
      </section>

      <section className="appointment-availability-side-panel">
        <section className="appointment-professional-agenda">
          <div className="appointment-schedule-grid">
          <div>
            <label className="form-label fw-semibold">Seleccionar horario</label>
            <AppointmentSelect
              value={appointmentData.startTime}
              placeholder={availableTimes.length === 0 ? 'Sin horarios' : 'Seleccionar hora'}
              options={availableTimes.map(time => ({ value: time, label: time }))}
              onChange={(startTime) => onAppointmentDataChange({ ...appointmentData, startTime })}
              disabled={availableTimes.length === 0}
            />
          </div>
        </div>
          {reservedRanges.length > 0 && (
            <div className="appointment-reserved-times">
              <div className="appointment-reserved-times-title">
                <i className="bi bi-clock-history" />
                <span>Horarios reservados del médico este día</span>
              </div>
              <div className="appointment-reserved-times-list">
                {reservedRanges.map((range, index) => (
                  <span key={`${range.label}-${index}`}>{range.label}</span>
                ))}
              </div>
            </div>
          )}
          {patientReservedRanges.length > 0 && (
            <div className="appointment-reserved-times appointment-reserved-times-patient">
              <div className="appointment-reserved-times-title">
                <i className="bi bi-person-clock" />
                <span>Horarios reservados del paciente este día</span>
              </div>
              <div className="appointment-reserved-times-list">
                {patientReservedRanges.map((range, index) => (
                  <span key={`${range.label}-${index}`}>{range.label}</span>
                ))}
              </div>
            </div>
          )}
          <div className="appointment-professional-agenda-header fw-bold">
            <div className="pt-3">
              <p>Días de Atencion</p>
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
            <p className="appointment-professional-agenda-empty">No hay horarios de atenci&oacute;n cargados para este profesional.</p>
          )}
        </section>

        

        

        {selectedDoctorId && availableTimes.length === 0 && (
          <div className="appointment-availability-hint">
            No hay horarios disponibles para la fecha y duraci&oacute;n elegidas.
          </div>
        )}
      </section>
    </div>
  );
}
