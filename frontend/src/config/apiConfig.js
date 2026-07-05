export const apiConfig = {
  clinicBaseUrl: 'https://localhost:7001',
  clinicApiUrl: 'https://localhost:7001/api/v1',
  userApiUrl: 'https://localhost:7002/api/v1',
  userBaseUrl: 'https://localhost:7002',
  appointmentBaseUrl: 'https://localhost:7003',
  historyBaseUrl: 'https://localhost:7004',
};

const appointmentAndHistoryClinicRouteId = '1';

export function getAppointmentUrl(path = '') {
  return `${apiConfig.appointmentBaseUrl}/api/v1/clinics/${appointmentAndHistoryClinicRouteId}${path}`;
}

export function getHistoryUrl(path = '') {
  return `${apiConfig.historyBaseUrl}/api/v1/clinics/${appointmentAndHistoryClinicRouteId}${path}`;
}
