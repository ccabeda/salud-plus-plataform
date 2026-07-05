import { normalizeText } from './shared';

export const getGeneralEvolutionText = (value) => {
  const normalized = normalizeText(value);

  if (!normalized) {
    return 'Estable';
  }

  if (normalized.includes('improve') || normalized.includes('mejora')) {
    return 'Mejora';
  }

  if (normalized.includes('worsen') || normalized.includes('empeora')) {
    return 'Empeora';
  }

  if (normalized.includes('stable') || normalized.includes('estable')) {
    return 'Estable';
  }

  return String(value);
};

export const getGeneralEvolutionScore = (value) => {
  const normalized = normalizeText(value);

  if (normalized.includes('improve') || normalized.includes('mejora')) {
    return 1;
  }

  if (normalized.includes('worsen') || normalized.includes('empeora')) {
    return -1;
  }

  if (normalized.includes('stable') || normalized.includes('estable')) {
    return 0;
  }

  return 0;
};

export const getSessionDateValue = (historyItem) => {
  const rawDate = historyItem.date || historyItem.startAt || historyItem.StartAt;

  if (!rawDate) {
    return null;
  }

  const parsedDate = new Date(rawDate);
  return Number.isNaN(parsedDate.getTime()) ? null : parsedDate;
};

export const getSessionDateLabel = (historyItem, index) => {
  const parsedDate = getSessionDateValue(historyItem);

  if (!parsedDate) {
    return `Sesion ${index + 1}`;
  }

  return parsedDate.toLocaleDateString('es-AR');
};

export const getSessionTimeLabel = (historyItem) => {
  const parsedDate = getSessionDateValue(historyItem);

  if (!parsedDate) {
    return 'Sin horario';
  }

  return parsedDate.toLocaleTimeString('es-AR', {
    hour: '2-digit',
    minute: '2-digit',
  });
};

export const getMonthStart = (date) => {
  const monthStart = new Date(date.getFullYear(), date.getMonth(), 1);
  monthStart.setHours(0, 0, 0, 0);
  return monthStart;
};

export const getMonthEnd = (date) => {
  const monthEnd = new Date(date.getFullYear(), date.getMonth() + 1, 0);
  monthEnd.setHours(23, 59, 59, 999);
  return monthEnd;
};

export const formatMonthLabel = (date) => {
  const label = date.toLocaleDateString('es-AR', {
    month: 'long',
    year: 'numeric',
  });

  return label.charAt(0).toUpperCase() + label.slice(1);
};

export const buildMonthlyPeriods = (rows) => {
  const groupedMonths = new Map();

  rows.forEach((row, index) => {
    if (!row.sessionDate) {
      const fallbackKey = `no-date-${index}`;

      groupedMonths.set(fallbackKey, {
        key: fallbackKey,
        label: 'Sesiones sin fecha',
        startDate: null,
        endDate: null,
        sessions: [row],
      });
      return;
    }

    const startDate = getMonthStart(row.sessionDate);
    const key = `${startDate.getFullYear()}-${String(startDate.getMonth() + 1).padStart(2, '0')}`;

    if (!groupedMonths.has(key)) {
      groupedMonths.set(key, {
        key,
        label: formatMonthLabel(startDate),
        startDate,
        endDate: getMonthEnd(startDate),
        sessions: [],
      });
    }

    groupedMonths.get(key).sessions.push(row);
  });

  return [...groupedMonths.values()].sort((first, second) => {
    if (!first.startDate && !second.startDate) return 0;
    if (!first.startDate) return -1;
    if (!second.startDate) return 1;
    return first.startDate.getTime() - second.startDate.getTime();
  });
};

export const buildDoctorHistoryRows = (history = [], discipline, patient) => (
  history
    .map((historyItem, index) => {
      const fecha = getSessionDateLabel(historyItem, index);
      const sessionDate = getSessionDateValue(historyItem);
      const rawEvolution = historyItem.generalEvolution
        ?? historyItem.GeneralEvolution
        ?? historyItem.generalEvolutionLabel
        ?? historyItem.evolution
        ?? historyItem.Evolution
        ?? historyItem.general_evolution
        ?? historyItem.generalEvolutionValue
        ?? historyItem.generalEvolutionText;
      const generalEvolutionLabel = getGeneralEvolutionText(rawEvolution);
      const generalEvolutionScore = getGeneralEvolutionScore(rawEvolution);

      const row = {
        ...historyItem,
        id: historyItem.id ?? historyItem.Id ?? `history-${index}`,
        appointmentId: historyItem.appointmentId ?? historyItem.AppointmentId ?? historyItem.id ?? historyItem.Id ?? null,
        patientId: patient?.id ?? historyItem.patientId ?? historyItem.PatientId ?? null,
        patientName: patient?.name ?? historyItem.patientName ?? historyItem.PatientName ?? 'Paciente',
        discipline,
        fecha,
        rawDate: historyItem.date || historyItem.startAt || historyItem.StartAt || null,
        sessionDate,
        timestamp: getSessionTimeLabel(historyItem),
        result: historyItem.result ?? historyItem.Result,
        observations: historyItem.observations ?? historyItem.Observations ?? '',
        generalEvolutionScore,
        generalEvolutionLabel,
        generalEvolution: rawEvolution ?? generalEvolutionLabel,
        details: historyItem,
      };

      if (discipline === 'Kinesiology') {
        row['Escala Dolor'] = historyItem.painScale ?? historyItem.PainScale ?? historyItem['Escala Dolor'];
        row['Rango Movimiento'] = historyItem.rangeOfMotion ?? historyItem.RangeOfMotion ?? historyItem['Rango Movimiento'];
        row['Fuerza Muscular'] = historyItem.muscleStrength ?? historyItem.MuscleStrength ?? historyItem['Fuerza Muscular'];
      } else if (discipline === 'SpeechTherapy') {
        row.Inteligibilidad = historyItem.speechIntelligibility ?? historyItem.SpeechIntelligibility ?? historyItem.Inteligibilidad;
      } else if (discipline === 'Occupational') {
        row.Independencia = historyItem.independenceScale ?? historyItem.IndependenceScale ?? historyItem.Independencia;
      } else if (discipline === 'Psychology') {
        row['Estado Animo'] = historyItem.moodScale ?? historyItem.MoodScale ?? historyItem['Estado Animo'];
        row['Nivel Ansiedad'] = historyItem.anxietyLevel ?? historyItem.AnxietyLevel ?? historyItem['Nivel Ansiedad'];
      }

      return row;
    })
    .sort((first, second) => {
      if (!first.sessionDate && !second.sessionDate) return 0;
      if (!first.sessionDate) return -1;
      if (!second.sessionDate) return 1;
      return first.sessionDate.getTime() - second.sessionDate.getTime();
    })
);

export const buildHistoricalLog = (sessionRow, discipline, details) => ({
  id: sessionRow.id,
  appointmentId: sessionRow.appointmentId,
  patientId: sessionRow.patientId,
  patientName: sessionRow.patientName,
  discipline,
  result: sessionRow.result,
  evolution: sessionRow.generalEvolution,
  startAt: sessionRow.rawDate,
  timestamp: sessionRow.timestamp,
  details: details ?? sessionRow.details,
});
