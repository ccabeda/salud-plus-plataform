import { getAuthToken } from '../utils/auth';
import { getHistoryUrl, getAppointmentUrl } from '../config/apiConfig';

async function authFetch(url) {
  const token = getAuthToken();
  const response = await fetch(url, {
    headers: { Authorization: `Bearer ${token}` },
  });
  if (!response.ok) {
    const data = await response.json().catch(() => null);
    throw new Error(data?.message ?? 'Error al consultar KPI');
  }
  return response.json();
}

export async function fetchAbandonments(year, month) {
  return authFetch(getHistoryUrl(`/medical-histories/abandonment-count?year=${year}&month=${month}`));
}

export async function fetchMonthlyAppointments(year, month) {
  return authFetch(getAppointmentUrl(`/appointments/monthly-count?year=${year}&month=${month}`));
}
