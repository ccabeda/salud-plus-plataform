import { apiConfig } from '../config/apiConfig';

const API_BASE_URL = apiConfig.userApiUrl;

async function parseResponse(response) {
  const contentType = response.headers.get('content-type');

  if (contentType?.includes('application/json')) {
    return response.json();
  }

  return null;
}

export async function loginUser(credentials) {
  const response = await fetch(`${API_BASE_URL}/auth/login`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(credentials),
  });

  const data = await parseResponse(response);

  if (!response.ok) {
    throw new Error(data?.message ?? 'No se pudo iniciar sesión.');
  }

  return data;
}

async function parseResponseOrText(response) {
  const contentType = response.headers.get('content-type');

  if (contentType?.includes('application/json')) {
    return response.json();
  }

  const text = await response.text();
  return text ? { message: text } : null;
}

export async function requestPasswordReset(email) {
  const response = await fetch(`${API_BASE_URL}/auth/forgot-password`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({ email }),
  });

  const data = await parseResponseOrText(response);

  if (!response.ok) {
    throw new Error(data?.message ?? 'No se pudo solicitar la recuperacion.');
  }

  return data;
}

export async function resetPassword(payload) {
  const response = await fetch(`${API_BASE_URL}/auth/reset-password`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(payload),
  });

  const data = await parseResponseOrText(response);

  if (!response.ok) {
    throw new Error(data?.message ?? 'No se pudo cambiar la contrasena.');
  }

  return data;
}
