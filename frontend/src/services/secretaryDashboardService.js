import { format } from 'date-fns';
import { getAppointmentUrl } from '../config/apiConfig';
import { getAuthToken, getStoredAuthUser } from './authStorageService';




const months = [
  'Enero', 'Febrero', 'Marzo', 'Abril', 'Mayo', 'Junio',
  'Julio', 'Agosto', 'Septiembre', 'Octubre', 'Noviembre', 'Diciembre'
];

const getStoredUser = () => {
  return getStoredAuthUser();
};
const disciplineIcons = ['bi-heart-pulse-fill', 'bi-person-arms-up', 'bi-ear-fill', 'bi-emoji-smile-fill', 'bi-activity'];
const disciplineColors = ['text-danger', 'text-primary', 'text-info', 'text-success', 'text-warning'];
const coreDisciplineIds = ['1', '2', '3', '4'];
const appointmentDisciplineMap = {
  1: 'Kinesiology',
  2: 'OccupationalTherapy',
  3: 'SpeechTherapy',
  4: 'Psychology'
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
function appointmentBaseUrl() {
  return getAppointmentUrl();
}
const getResponseItems = (data) => data?.items ?? data?.Items ?? [];
const getResponseProfessionals = (data) => data?.professionals ?? data?.Professionals ?? [];
const getTomorrowDateInput = () => {
  const date = new Date();
  date.setDate(date.getDate() + 1);

  return date.toISOString().slice(0, 10);
};
const parseDateInput = (value) => {
  if (!value) {
    return null;
  }

  const [year, month, day] = value.split('-').map(Number);
  return new Date(year, month - 1, day);
};
const getDateParts = (value) => {
  const date = parseDateInput(value);

  if (!date) {
    return null;
  }

  return {
    year: date.getFullYear(),
    month: date.getMonth() + 1
  };
};
const toDateInput = (date) => date ? format(date, 'yyyy-MM-dd') : '';
const hasExplicitTimezone = (value) => /(?:Z|[+-]\d{2}:?\d{2})$/i.test(value);
const parseAppointmentDateTime = (value) => {
  if (!value) {
    return new Date(NaN);
  }

  if (value instanceof Date) {
    return value;
  }

  if (typeof value === 'string' && value.includes('T') && !hasExplicitTimezone(value)) {
    return new Date(`${value}Z`);
  }

  return new Date(value);
};
const formatAppointmentDate = (value) => new Intl.DateTimeFormat('es-AR', {
  day: '2-digit',
  month: '2-digit',
  year: 'numeric'
}).format(parseAppointmentDateTime(value));
const formatAppointmentTime = (value) => new Intl.DateTimeFormat('es-AR', {
  hour: '2-digit',
  minute: '2-digit'
}).format(parseAppointmentDateTime(value));
const weekdayNames = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'];
const normalizeTime = (value) => String(value).slice(0, 5);
const toMinutes = (value) => {
  const [hours, minutes] = normalizeTime(value).split(':').map(Number);
  return hours * 60 + minutes;
};
const toTimeValue = (minutes) => {
  const hours = Math.floor(minutes / 60);
  const remainingMinutes = minutes % 60;

  return `${String(hours).padStart(2, '0')}:${String(remainingMinutes).padStart(2, '0')}`;
};
const buildDateTimeFromInput = (date, time) => new Date(`${date}T${time}:00`);
const appointmentsOverlap = (firstStart, firstEnd, secondStart, secondEnd) => (
  parseAppointmentDateTime(firstStart) < parseAppointmentDateTime(secondEnd)
  && parseAppointmentDateTime(secondStart) < parseAppointmentDateTime(firstEnd)
);
const isAppointmentStillActive = (appointment, now = new Date()) => (
  parseAppointmentDateTime(appointment.startAt ?? appointment.StartAt) > now
);
const formatReservedRange = (appointment) => (
  `${formatAppointmentTime(appointment.startAt ?? appointment.StartAt)} a ${formatAppointmentTime(appointment.endAt ?? appointment.EndAt)}`
);
const getDateKey = (value) => {
  if (!value) {
    return '';
  }

  if (typeof value === 'string' && value.length === 10) {
    return value.slice(0, 10);
  }

  const date = parseAppointmentDateTime(value);

  if (Number.isNaN(date.getTime())) {
    return '';
  }

  return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
};
const buildAvailableTimes = (agenda, date, durationMinutes, occupiedAppointments) => {
  if (!date || !durationMinutes) {
    return [];
  }

  const selectedWeekday = weekdayNames[new Date(`${date}T00:00:00`).getDay()];
  const dayAgenda = agenda.filter(item => (item.weekDay ?? item.WeekDay) === selectedWeekday);
  const occupiedRanges = occupiedAppointments
    .filter(appointment => getDateKey(appointment.startAt ?? appointment.StartAt) === date)
    .map(appointment => ({
      start: toMinutes(formatAppointmentTime(appointment.startAt ?? appointment.StartAt)),
      end: toMinutes(formatAppointmentTime(appointment.endAt ?? appointment.EndAt))
    }));

  return dayAgenda.flatMap(item => {
    const start = toMinutes(item.startHour ?? item.StartHour);
    const end = toMinutes(item.endHour ?? item.EndHour);
    const slots = [];

    for (let slotStart = start; slotStart + Number(durationMinutes) <= end; slotStart += Number(durationMinutes)) {
      const slotEnd = slotStart + Number(durationMinutes);
      const hasConflict = occupiedRanges.some(range => slotStart < range.end && range.start < slotEnd);
      const slotStartDate = buildDateTimeFromInput(date, toTimeValue(slotStart));
      const alreadyStarted = slotStartDate <= new Date();

      if (!hasConflict && !alreadyStarted) {
        slots.push(toTimeValue(slotStart));
      }
    }

    return slots;
  });
};

const buildMonthAvailability = (agenda, year, monthIndex, durationMinutes, occupiedAppointments) => {
  const workingWeekdays = new Set(
    (agenda ?? [])
      .map(item => weekdayToJsDay[item.weekDay ?? item.WeekDay])
      .filter(dayNumber => dayNumber !== undefined)
  );
  const lastDayOfMonth = new Date(year, monthIndex + 1, 0).getDate();
  const occupiedCountsByDate = (occupiedAppointments ?? []).reduce((accumulator, appointment) => {
    const dateKey = getDateKey(appointment.startAt ?? appointment.StartAt);

    if (!dateKey) {
      return accumulator;
    }

    accumulator.set(dateKey, (accumulator.get(dateKey) ?? 0) + 1);
    return accumulator;
  }, new Map());
  const occupiedRangesByDate = (occupiedAppointments ?? []).reduce((accumulator, appointment) => {
    const startAt = appointment.startAt ?? appointment.StartAt;
    const endAt = appointment.endAt ?? appointment.EndAt;
    const dateKey = getDateKey(startAt);

    if (!dateKey) {
      return accumulator;
    }

    const ranges = accumulator.get(dateKey) ?? [];
    ranges.push({
      start: formatAppointmentTime(startAt),
      end: formatAppointmentTime(endAt),
      label: `${formatAppointmentTime(startAt)} a ${formatAppointmentTime(endAt)}`
    });
    accumulator.set(dateKey, ranges);
    return accumulator;
  }, new Map());

  const days = Array.from({ length: lastDayOfMonth }, (_, index) => {
    const dayNumber = index + 1;
    const date = new Date(year, monthIndex, dayNumber);
    const dateKey = getDateKey(date);
    const isWorkingDay = workingWeekdays.has(date.getDay());
    const occupiedCount = occupiedCountsByDate.get(dateKey) ?? 0;
    const freeTimes = isWorkingDay
        ? buildAvailableTimes(agenda, dateKey, durationMinutes, occupiedAppointments ?? [])
      : [];

    let status = 'off';

    if (isWorkingDay) {
      status = occupiedCount > 0
        ? (freeTimes.length > 0 ? 'busy' : 'full')
        : 'available';
    }

    return {
      dateKey,
      dayNumber,
      isWorkingDay,
      occupiedCount,
      occupiedRanges: occupiedRangesByDate.get(dateKey) ?? [],
      freeSlotsCount: freeTimes.length,
      status,
    };
  });

  return {
    workingWeekdays,
    days,
    byDate: days.reduce((accumulator, day) => {
      accumulator[day.dateKey] = day;
      return accumulator;
    }, {}),
  };
};
const getApiErrorMessage = async (response, fallback) => {
  const text = await response.text();

  if (!text) {
    return fallback;
  }

  try {
    const data = JSON.parse(text);
    return data.message ?? data.Message ?? data.title ?? data.Title ?? data.errors?.[0]?.Mensaje ?? fallback;
  } catch {
    return text;
  }
};
const getAttendanceSnapshot = (appointment) => {
  const rawAttendance = appointment.asistence ?? appointment.Asistence;
  const hasAttendanceData = rawAttendance !== undefined && rawAttendance !== null;
  const asistence = Boolean(rawAttendance);

  if (!hasAttendanceData) {
    return {
      asistence: false,
      hasAttendanceData: false,
      status: 'Pendiente de asistencia'
    };
  }

  return {
    asistence,
    hasAttendanceData: true,
    status: asistence ? 'Presente' : 'Ausente'
  };
};

const buildAppointmentQueryString = (query = {}) => {
  const searchParams = new URLSearchParams();

  Object.entries(query).forEach(([key, value]) => {
    if (value !== undefined && value !== null && value !== '') {
      searchParams.set(key, value);
    }
  });

  return searchParams.toString();
};

const flattenDisciplineAppointments = (disciplineId, monthIndex, weeks) => (
  weeks.flatMap(week => week.flatMap(day => {
    const dayAppointments = day.appointments ?? day.Appointments ?? [];

    return dayAppointments.map(appointment => {
      const startAt = appointment.startAt ?? appointment.StartAt;
      const endAt = appointment.endAt ?? appointment.EndAt;
      const attendance = getAttendanceSnapshot(appointment);

      return {
        id: appointment.appointmentId ?? appointment.AppointmentId,
        doctorName: appointment.professional ?? appointment.Professional ?? 'Profesional asignado',
        patientName: appointment.patient ?? appointment.Patient ?? 'Paciente asignado',
        specialtyId: disciplineId,
        status: attendance.status,
        stateText: formatAppointmentDate(startAt),
        designCode: `${formatAppointmentTime(startAt)} - ${formatAppointmentTime(endAt)}`,
        monthIndex,
        startAt,
        endAt,
        patientId: appointment.patientId ?? appointment.PatientId,
        professionalId: appointment.professionalId ?? appointment.ProfessionalId,
        professionalEmail: appointment.professionalEmail ?? appointment.ProfessionalEmail ?? '',
        patientEmail: appointment.patientEmail ?? appointment.PatientEmail ?? '',
        asistence: attendance.asistence,
        hasAttendanceData: attendance.hasAttendanceData,
      };
    });
  }))
);

const fetchAppointmentsForMonth = async (disciplines, year, monthIndex, token, filters = {}) => {
  const headers = {
    Authorization: `Bearer ${token}`
  };

  const appointmentsByDiscipline = await Promise.all(
    disciplines.map(async discipline => {
      const disciplineEnum = appointmentDisciplineMap[discipline.id];

      if (!disciplineEnum) {
        return [];
      }

      const query = buildAppointmentQueryString({
        ...filters,
        year,
        month: monthIndex + 1,
      });
      const response = await fetch(
        `${appointmentBaseUrl()}/appointments/discipline/${disciplineEnum}${query ? `?${query}` : ''}`,
        { headers }
      );

      if (!response.ok) {
        return [];
      }

      const weeks = await response.json();

      return flattenDisciplineAppointments(discipline.id, monthIndex, weeks);
    })
  );

  return appointmentsByDiscipline.flat();
};


export {
  months,
  getAuthToken,
  getStoredUser,
  disciplineIcons,
  disciplineColors,
  coreDisciplineIds,
  appointmentDisciplineMap,
  appointmentBaseUrl,
  getResponseItems,
  getResponseProfessionals,
  getTomorrowDateInput,
  parseDateInput,
  getDateParts,
  toDateInput,
  parseAppointmentDateTime,
  formatAppointmentDate,
  formatAppointmentTime,
  weekdayNames,
  normalizeTime,
  toMinutes,
  toTimeValue,
  appointmentsOverlap,
  isAppointmentStillActive,
  formatReservedRange,
  getDateKey,
  buildAvailableTimes,
  buildMonthAvailability,
  getApiErrorMessage,
  fetchAppointmentsForMonth,
};
