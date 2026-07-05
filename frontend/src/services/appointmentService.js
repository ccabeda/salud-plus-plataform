import { getAppointmentUrl } from '../config/apiConfig';

export function getAppointmentBaseUrl() {
  return getAppointmentUrl();
}

export function getAppointmentAuthHeaders(token) {
  return token ? { Authorization: `Bearer ${token}` } : {};
}

export async function getAppointmentErrorMessage(response, fallback) {
  if (response.status === 401 || response.status === 403) {
    return 'No tenés permisos para realizar esta acción.';
  }

  const contentType = response.headers.get('content-type') ?? '';

  if (contentType.includes('application/json')) {
    const data = await response.json().catch(() => null);
    return data?.message ?? data?.Message ?? data?.title ?? data?.Title ?? fallback;
  }

  const text = await response.text();
  return text || fallback;
}

export async function fetchAppointmentJson(path, token, options = {}) {
  const response = await fetch(`${getAppointmentUrl(path)}`, {
    ...options,
    headers: {
      ...getAppointmentAuthHeaders(token),
      ...options.headers,
    },
  });

  if (!response.ok) {
    throw new Error('No se pudo completar la consulta de turnos.');
  }

  return response.json();
}

export async function fetchProfessionalAgenda(professionalId, token) {
  return fetchAppointmentJson(`/professionals/${professionalId}/agenda`, token);
}

export async function fetchActiveAppointmentsByDiscipline(discipline, token, params = {}) {
  const searchParams = new URLSearchParams();

  Object.entries(params).forEach(([key, value]) => {
    if (value !== undefined && value !== null && value !== '') {
      searchParams.set(key, value);
    }
  });

  const query = searchParams.toString();

  return fetchAppointmentJson(`/appointments/discipline/${discipline}${query ? `?${query}` : ''}`, token);
}

export async function fetchActiveAppointmentsByProfessional(professionalId, token) {
  return fetchAppointmentJson(`/professionals/${professionalId}/appointments`, token);
}

export async function fetchMonthlyAppointmentsByProfessional(professionalId, year, month, token) {
  return fetchAppointmentJson(`/professionals/${professionalId}/appointments/monthly?year=${year}&month=${month}`, token);
}

export async function fetchActiveAppointmentsByPatient(patientId, token) {
  return fetchAppointmentJson(`/patients/${patientId}/appointments`, token);
}

export async function createSpecialAppointment(payload, token) {
  const response = await fetch(getAppointmentUrl(`/appointments/special`), {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      ...getAppointmentAuthHeaders(token),
    },
    body: JSON.stringify(payload),
  });

  if (!response.ok) {
    throw new Error(await getAppointmentErrorMessage(response, 'No se pudo bloquear el horario seleccionado.'));
  }

  return response.json().catch(() => null);
}

export async function markAppointmentAttendance(appointmentId, token) {
  const response = await fetch(getAppointmentUrl(`/appointments/${appointmentId}/assistance`), {
    method: 'PATCH',
    headers: {
      'Content-Type': 'application/json',
      ...getAppointmentAuthHeaders(token),
    },
  });

  if (!response.ok) {
    throw new Error(await getAppointmentErrorMessage(response, 'No se pudo marcar la asistencia del turno.'));
  }

  return response;
}

export async function markTodayPatientAppointmentsAsAssisted(token) {
  const response = await fetch(getAppointmentUrl(`/appointments/day-assistance`), {
    method: 'PATCH',
    headers: getAppointmentAuthHeaders(token),
  });

  const contentType = response.headers.get('content-type') ?? '';
  const data = contentType.includes('application/json')
    ? await response.json().catch(() => null)
    : null;

  if (!response.ok) {
    if (data) {
      throw new Error(data.message ?? data.Message ?? data.title ?? data.Title ?? 'No se pudo procesar tu asistencia.');
    }

    const text = await response.text().catch(() => '');
    throw new Error(text || 'No se pudo procesar tu asistencia.');
  }

  return data?.message ?? data?.Message ?? 'Asistencia procesada correctamente';
}

export async function cancelAppointment(appointmentId, token) {
  const response = await fetch(getAppointmentUrl(`/appointments/${appointmentId}`), {
    method: 'DELETE',
    headers: {
      ...getAppointmentAuthHeaders(token),
    },
  });

  if (!response.ok) {
    throw new Error(await getAppointmentErrorMessage(response, 'No se pudo cancelar el turno.'));
  }

  return response;
}

export async function rescheduleAppointment(appointmentId, payload, token) {
  const response = await fetch(getAppointmentUrl(`/appointments/${appointmentId}/reschedule`), {
    method: 'PATCH',
    headers: {
      'Content-Type': 'application/json',
      ...getAppointmentAuthHeaders(token),
    },
    body: JSON.stringify(payload),
  });

  if (!response.ok) {
    throw new Error(await getAppointmentErrorMessage(response, 'No se pudo reagendar el turno.'));
  }

  return response.json().catch(() => null);
}
