import {
  disciplineLabels,
  fallbackSpecialties,
  formatAppointmentTime,
  getAppointmentValue,
  getDisciplineBySpecialty,
  getDisciplineFromSpecialtyName,
  getInitialFormState,
  getPatientFullName,
  getResponseItems,
  getSpecialtyName,
} from '../../services/doctorDashboardService.jsx';

export const normalizeSessionDiscipline = (discipline) => {
  const normalized = getDisciplineFromSpecialtyName(discipline);

  if (normalized) return normalized;
  if (discipline === 'OccupationalTherapy') return 'Occupational';
  return discipline;
};

export const getSessionMetricBlock = (session = {}, discipline) => {
  const normalizedDiscipline = normalizeSessionDiscipline(discipline);

  if (normalizedDiscipline === 'Kinesiology') {
    return session.kinesiologyMetric ?? session.KinesiologyMetric ?? null;
  }

  if (normalizedDiscipline === 'SpeechTherapy') {
    return session.speechMetric ?? session.SpeechMetric ?? null;
  }

  if (normalizedDiscipline === 'Occupational') {
    return session.occupationalMetric
      ?? session.OccupationalMetric
      ?? session.occupationalTherapyMetric
      ?? session.OccupationalTherapyMetric
      ?? null;
  }

  if (normalizedDiscipline === 'Psychology') {
    return session.psychologyMetric ?? session.PsychologyMetric ?? null;
  }

  return null;
};

export const normalizeMetricsSession = (session, discipline) => {
  const safeSession = session ?? {};
  const normalizedDiscipline = normalizeSessionDiscipline(
    discipline
    ?? safeSession.discipline
    ?? safeSession.Discipline,
  );
  const metric = getSessionMetricBlock(safeSession, normalizedDiscipline) ?? {};

  return {
    id: safeSession.id ?? safeSession.Id,
    date: safeSession.startAt ?? safeSession.StartAt,
    generalEvolution: safeSession.generalEvolution ?? safeSession.GeneralEvolution,
    hasWorseningAlert: Boolean(
      safeSession.hasWorseningAlert
      ?? safeSession.HasWorseningAlert
      ?? safeSession.worseningAlert
      ?? safeSession.WorseningAlert
    ),
    result: safeSession.result ?? safeSession.Result,
    observations: safeSession.observations ?? safeSession.Observations ?? '',
    discipline: normalizedDiscipline,
    ...(
      normalizedDiscipline === 'Kinesiology' ? {
        painScale: metric.painScale ?? metric.PainScale,
        rangeOfMotion: metric.rangeOfMotion ?? metric.RangeOfMotion,
        muscleStrength: metric.muscleStrength ?? metric.MuscleStrength,
        gait: metric.gait ?? metric.Gait,
        edema: metric.edema ?? metric.Edema,
        functionalTest: metric.functionalTest ?? metric.FunctionalTest,
        functionalTestResult: metric.functionalTestResult ?? metric.FunctionalTestResult,
      } : normalizedDiscipline === 'SpeechTherapy' ? {
        speechIntelligibility: metric.speechIntelligibility ?? metric.SpeechIntelligibility,
        fluency: metric.fluency ?? metric.Fluency,
        vocalPitch: metric.vocalPitch ?? metric.VocalPitch,
        speechRate: metric.speechRate ?? metric.SpeechRate,
        auditoryComprehencion: metric.auditoryComprehencion ?? metric.AuditoryComprehencion,
      } : normalizedDiscipline === 'Occupational' ? {
        independenceScale: metric.independenceScale ?? metric.IndependenceScale,
        fineMotorSkills: metric.fineMotorSkills ?? metric.FineMotorSkills,
        grossMotorSkills: metric.grossMotorSkills ?? metric.GrossMotorSkills,
        orientation: metric.orientation ?? metric.Orientation,
        attention: metric.attention ?? metric.Attention,
        memory: metric.memory ?? metric.Memory,
      } : normalizedDiscipline === 'Psychology' ? {
        moodScale: metric.moodScale ?? metric.MoodScale,
        anxietyLevel: metric.anxietyLevel ?? metric.AnxietyLevel,
        taskCompletion: metric.taskCompletion ?? metric.TaskCompletion,
      } : {}
    ),
  };
};

export const getDateKey = (value) => {
  if (!value) return '';

  if (typeof value === 'string' && /^\d{4}-\d{2}-\d{2}/.test(value)) {
    return value.slice(0, 10);
  }

  const date = value instanceof Date ? value : new Date(value);
  if (Number.isNaN(date.getTime())) return '';

  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
};

const formatAppointmentTimeValue = (value) => {
  if (!value) return '';

  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return '';

  return new Intl.DateTimeFormat('es-AR', {
    hour: '2-digit',
    minute: '2-digit',
    hourCycle: 'h23',
  }).format(date);
};

export const flattenCalendarAppointments = (calendarResponse) => {
  if (Array.isArray(calendarResponse) && calendarResponse.every((item) => !Array.isArray(item) && !(item.days ?? item.Days))) {
    return calendarResponse;
  }

  const weeks = Array.isArray(calendarResponse)
    ? calendarResponse
    : (calendarResponse?.weeks ?? calendarResponse?.Weeks ?? getResponseItems(calendarResponse));

  return weeks.flatMap((week) => {
    const days = Array.isArray(week) ? week : (week.days ?? week.Days ?? []);

    return days.flatMap((day) => {
      const appointments = day.appointments ?? day.Appointments ?? [];
      return appointments.map((appointment) => ({
        ...appointment,
        dayDate: day.date ?? day.Date,
      }));
    });
  });
};

export const mapCalendarAppointment = (appointment, professionalData, specialtiesList, patientsById) => {
  const startAt = getAppointmentValue(appointment, 'startAt');
  const endAt = getAppointmentValue(appointment, 'endAt');
  const patientId = getAppointmentValue(appointment, 'patientId');
  const isSpecialAppointment = Boolean(getAppointmentValue(appointment, 'isSpecialAppointment'));
  const reason = getAppointmentValue(appointment, 'reason');
  const patient = patientsById.get(Number(patientId));
  const backendPatientName = getAppointmentValue(appointment, 'patient');
  const patientName = backendPatientName
    || (isSpecialAppointment ? 'Horario bloqueado' : patient ? getPatientFullName(patient) : `Paciente #${patientId}`);
  const specialtyId = String(
    getAppointmentValue(appointment, 'specialtyId')
    ?? getAppointmentValue(appointment, 'specialityId')
    ?? professionalData?.specialtyId
    ?? professionalData?.SpecialtyId
    ?? professionalData?.specialityId
    ?? professionalData?.SpecialityId
    ?? professionalData?.disciplineId
    ?? professionalData?.DisciplineId
    ?? '',
  );
  const mappedSpecialtyName = getSpecialtyName(specialtyId, specialtiesList);
  const professionalDiscipline = getDisciplineBySpecialty(specialtyId, specialtiesList);
  const specialtyName = getAppointmentValue(appointment, 'specialtyName')
    ?? getAppointmentValue(appointment, 'specialityName')
    ?? professionalData?.specialtyName
    ?? professionalData?.SpecialtyName
    ?? professionalData?.specialityName
    ?? professionalData?.SpecialityName
    ?? (mappedSpecialtyName !== 'Especialidad' ? mappedSpecialtyName : disciplineLabels[professionalDiscipline])
    ?? 'Especialidad no especificada';
  const session = getAppointmentValue(appointment, 'session');
  const asistence = Boolean(getAppointmentValue(appointment, 'asistence'));
  const displayedStartAt = isSpecialAppointment && typeof startAt === 'string' && !/[zZ]|[+-]\d{2}:\d{2}$/.test(startAt)
    ? `${startAt}Z`
    : startAt;
  const displayedEndAt = isSpecialAppointment && typeof endAt === 'string' && !/[zZ]|[+-]\d{2}:\d{2}$/.test(endAt)
    ? `${endAt}Z`
    : endAt;

  return {
    id: getAppointmentValue(appointment, 'id') ?? getAppointmentValue(appointment, 'appointmentId'),
    dateKey: getDateKey(displayedStartAt ?? appointment.dayDate),
    startAt,
    endAt,
    time: displayedStartAt ? formatAppointmentTime(displayedStartAt) : 'Sin horario',
    endTime: displayedEndAt ? formatAppointmentTime(displayedEndAt) : '',
    startTimeValue: formatAppointmentTimeValue(displayedStartAt),
    endTimeValue: formatAppointmentTimeValue(displayedEndAt),
    patientId,
    patientName,
    patientEmail: getAppointmentValue(appointment, 'patientEmail') ?? patient?.email ?? patient?.Email ?? '',
    specialtyId,
    specialtyName: isSpecialAppointment ? reason || 'No disponible' : specialtyName,
    status: isSpecialAppointment ? 'Bloqueado' : session ? 'Realizado' : asistence ? 'Presente' : 'Pendiente',
    isSpecialAppointment,
  };
};

export const sessionFormFieldMap = {
  result: 'Result',
  generalEvolution: 'GeneralEvolution',
  observations: 'Observations',
  painScale: 'PainScale',
  rangeOfMotion: 'RangeOfMotion',
  muscleStrength: 'MuscleStrength',
  gait: 'Gait',
  edema: 'Edema',
  functionalTest: 'FunctionalTest',
  functionalTestResult: 'FunctionalTestResult',
  speechIntelligibility: 'SpeechIntelligibility',
  fluency: 'Fluency',
  vocalPitch: 'VocalPitch',
  speechRate: 'SpeechRate',
  auditoryComprehencion: 'AuditoryComprehencion',
  independenceScale: 'IndependenceScale',
  fineMotorSkills: 'FineMotorSkills',
  grossMotorSkills: 'GrossMotorSkills',
  orientation: 'Orientation',
  attention: 'Attention',
  memory: 'Memory',
  moodScale: 'MoodScale',
  anxietyLevel: 'AnxietyLevel',
  taskCompletion: 'TaskCompletion',
};

export const getSessionIdValue = (session) => session?.id ?? session?.Id;
export const normalizeAttachedFilesResponse = (data) => (Array.isArray(data) ? data : getResponseItems(data));
export const getSessionStartAtValue = (session) => session?.startAt ?? session?.StartAt ?? session?.date ?? session?.Date;

export const getComparableDateTime = (value) => {
  if (!value) return '';

  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return '';

  return date.toISOString().slice(0, 16);
};

export const findCompletedSessionMatch = (sessions, log) => {
  const sessionId = log.id;
  const byId = sessions.find((session) => String(getSessionIdValue(session)) === String(sessionId));

  if (byId) {
    return byId;
  }

  const logStartAt = getComparableDateTime(log.startAt);
  if (!logStartAt) {
    return null;
  }

  return sessions.find((session) => getComparableDateTime(getSessionStartAtValue(session)) === logStartAt) ?? null;
};

export const buildFallbackSessionDetails = (selectedAppointment, sessionLogs, getAppointmentDiscipline, disciplineMapping) => {
  const localLog = sessionLogs.find((log) => log.appointmentId === selectedAppointment.id);
  if (localLog) {
    return localLog.details;
  }

  const discipline = getAppointmentDiscipline(selectedAppointment);
  const mappedInfo = disciplineMapping[discipline] || { bodyValue: discipline };
  return {
    result: 'Success',
    generalEvolution: 'Improves',
    observations: 'Paciente muestra excelente progreso y estabilidad general.',
    discipline: mappedInfo.bodyValue,
    ...getInitialFormState(discipline),
  };
};

export { fallbackSpecialties };
