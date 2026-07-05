export function normalizeText(value) {
  return String(value ?? '')
    .toLowerCase()
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .trim();
}

export function buildLocalDateTime(selectedYear, selectedMonthIndex, day, hour, minute) {
  const date = new Date(selectedYear, selectedMonthIndex, Number(day), Number(hour), Number(minute), 0, 0);

  if (Number.isNaN(date.getTime())) {
    return '';
  }

  return date.toISOString();
}

export function buildEndDateTime(selectedYear, selectedMonthIndex, day, hour, minute) {
  const date = new Date(selectedYear, selectedMonthIndex, Number(day), Number(hour), Number(minute), 0, 0);

  if (Number.isNaN(date.getTime())) {
    return '';
  }

  date.setMinutes(date.getMinutes() + 30);

  return date.toISOString();
}

export function getDateKey(value) {
  if (!value) return '';

  if (typeof value === 'string' && value.length === 10) {
    return value.slice(0, 10);
  }

  const date = value instanceof Date ? value : new Date(value);

  if (Number.isNaN(date.getTime())) {
    return '';
  }

  return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
}

export function formatDateLabel(value) {
  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return 'Fecha no disponible';
  }

  return date.toLocaleDateString('es-AR', {
    weekday: 'long',
    day: '2-digit',
    month: 'long',
  });
}

export function formatTimeLabel(value) {
  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return 'Sin horario';
  }

  return date.toLocaleTimeString('es-AR', {
    hour: '2-digit',
    minute: '2-digit',
  });
}
