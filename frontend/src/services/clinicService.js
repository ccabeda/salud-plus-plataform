import { apiConfig, getAppointmentUrl } from '../config/apiConfig';
import { getAppointmentAuthHeaders, getAppointmentErrorMessage } from './appointmentService';
import { readApiError } from './apiErrorService';
import { getAuthHeaders } from './authStorageService';

async function parseResponse(response) {
  const contentType = response.headers.get('content-type');

  if (contentType?.includes('application/json')) {
    return response.json();
  }

  return null;
}

function normalizeClinicPath(path) {
  return path
    .replace(/^\/Clinic(?=\/|$)/, '/clinics')
    .replace(/^\/Medicine(?=\/|$)/, '/medicines')
    .replace(/^\/ClinicMedicine(?=\/|$)/, '/clinic-medicines')
    .replace(/^\/Payment(?=\/|$)/, '/payments');
}

export async function fetchClinicApi(path, options = {}) {
  const response = await fetch(`${apiConfig.clinicApiUrl}${normalizeClinicPath(path)}`, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...getAuthHeaders(),
      ...options.headers,
    },
  });

  if (!response.ok) {
    throw new Error(await readApiError(response, 'No se pudo completar la operación.'));
  }

  const data = await parseResponse(response);
  return data;
}

export function normalizeClinic(clinic) {
  return {
    id: clinic.id ?? clinic.Id,
    name: clinic.name ?? clinic.Name ?? 'Clínica sin nombre',
    venue: clinic.venue ?? clinic.Venue ?? '',
  };
}

export function normalizeMedicine(medicine) {
  return {
    id: medicine.id ?? medicine.Id,
    name: medicine.name ?? medicine.Name ?? 'Medicamento sin nombre',
    concentration: medicine.concentration ?? medicine.Concentration ?? 0,
    unit: medicine.unit ?? medicine.Unit ?? 0,
    description: medicine.description ?? medicine.Description ?? '',
  };
}

export function formatPrice(value) {
  return new Intl.NumberFormat('es-AR', {
    style: 'currency',
    currency: 'ARS',
    maximumFractionDigits: 2,
  }).format(Number(value ?? 0));
}

export async function getPaymentDetails(appointmentId, token) {
  const response = await fetch(getAppointmentUrl(`/appointments/${appointmentId}/payment`), {
    headers: getAppointmentAuthHeaders(token),
  });

  if (!response.ok) {
    throw new Error(await getAppointmentErrorMessage(response, 'No se pudo obtener el detalle del pago.'));
  }

  return response.json();
}

export async function createPayment(data, token) {
  const response = await fetch(`${apiConfig.clinicApiUrl}/payments`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
    },
    body: JSON.stringify(data),
  });

  const parsedData = await parseResponse(response);

  if (!response.ok) {
    throw new Error(parsedData?.message ?? parsedData?.Message ?? 'No se pudo confirmar el pago.');
  }

  return parsedData;
}
