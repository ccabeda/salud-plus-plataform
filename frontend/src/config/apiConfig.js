export const apiConfig = {
  clinicBaseUrl: import.meta.env.VITE_CLINIC_BASE_URL ?? 'https://localhost:7001',
  clinicApiUrl: import.meta.env.VITE_CLINIC_API_URL ?? 'https://localhost:7001/api/v1',
  userApiUrl: import.meta.env.VITE_USER_API_URL ?? 'https://localhost:7002/api/v1',
  userBaseUrl: import.meta.env.VITE_USER_BASE_URL ?? 'https://localhost:7002',
  appointmentBaseUrl: import.meta.env.VITE_APPOINTMENT_BASE_URL ?? 'https://localhost:7003',
  historyBaseUrl: import.meta.env.VITE_HISTORY_BASE_URL ?? 'https://localhost:7004',
};

const appointmentAndHistoryClinicRouteId = import.meta.env.VITE_APPOINTMENT_HISTORY_CLINIC_ID ?? '1';

export function getAppointmentUrl(path = '') {
  return `${apiConfig.appointmentBaseUrl}/api/v1/clinics/${appointmentAndHistoryClinicRouteId}${path}`;
}

export function getHistoryUrl(path = '') {
  return `${apiConfig.historyBaseUrl}/api/v1/clinics/${appointmentAndHistoryClinicRouteId}${path}`;
}
