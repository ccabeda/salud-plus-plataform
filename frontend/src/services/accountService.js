import { apiConfig } from '../config/apiConfig';
import { clearAuthSession, getAuthHeaders } from './authStorageService';

export async function fetchPatientPointsByUserId(userId) {
  const response = await fetch(`${apiConfig.userApiUrl}/patients/user/${userId}/points`, {
    method: 'GET',
    headers: getAuthHeaders(),
  });

  if (!response.ok) {
    const data = await response.json().catch(() => null);
    throw new Error(data?.message ?? 'No se pudo identificar el paciente asociado al usuario.');
  }

  return response.json();
}

export async function fetchProfessionalById(professionalId) {
  const response = await fetch(`${apiConfig.userApiUrl}/professionals/${professionalId}`, {
    method: 'GET',
    headers: getAuthHeaders(),
  });

  if (!response.ok) {
    const data = await response.json().catch(() => null);
    throw new Error(data?.message ?? 'No se pudo cargar la informacion del profesional.');
  }

  return response.json();
}

export async function fetchProfessionalsByIds(professionalIds) {
  const response = await fetch(`${apiConfig.userApiUrl}/professionals/ids`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      ...getAuthHeaders(),
    },
    body: JSON.stringify(professionalIds),
  });

  if (!response.ok) {
    const data = await response.json().catch(() => null);
    throw new Error(data?.message ?? 'No se pudo cargar la información de los profesionales.');
  }

  return response.json();
}

export async function deleteCurrentUserAccount() {
  const response = await fetch(`${apiConfig.userApiUrl}/users/me`, {
    method: 'DELETE',
    headers: getAuthHeaders(),
  });

  if (!response.ok) {
    const data = await response.json().catch(() => null);
    throw new Error(data?.message ?? 'No se pudo borrar tu usuario.');
  }

  clearAuthSession();
  window.location.href = '/login';
}
