export function getAuthToken() {
  return localStorage.getItem('authToken') ?? sessionStorage.getItem('authToken');
}

export function getStoredAuthUser() {
  const storedUser = localStorage.getItem('authUser') ?? sessionStorage.getItem('authUser');

  if (!storedUser) {
    return null;
  }

  try {
    return JSON.parse(storedUser);
  } catch {
    return null;
  }
}

export function getClinicId() {
  return sessionStorage.getItem('clinicId') ?? localStorage.getItem('clinicId') ?? '1';
}

export function clearAuthSession() {
  localStorage.removeItem('authToken');
  localStorage.removeItem('authUser');
  localStorage.removeItem('clinicId');
  sessionStorage.removeItem('authToken');
  sessionStorage.removeItem('authUser');
  sessionStorage.removeItem('clinicId');
}

export function getAuthHeaders() {
  const token = getAuthToken();
  return token ? { Authorization: `Bearer ${token}` } : {};
}
