import { getHistoryUrl } from '../config/apiConfig';

function getHistoryAuthHeaders(token) {
  return {
    'Content-Type': 'application/json',
    ...(token ? { Authorization: `Bearer ${token}` } : {}),
  };
}

async function getHistoryErrorMessage(response, fallback) {
  const contentType = response.headers.get('content-type') ?? '';

  if (contentType.includes('application/json')) {
    const data = await response.json().catch(() => null);
    return data?.message ?? data?.Message ?? data?.title ?? data?.Title ?? fallback;
  }

  const text = await response.text().catch(() => '');
  return text || fallback;
}

export async function fetchMedicalHistoriesByPatient(patientId, token, { pageNumber = 1, pageSize = 10 } = {}) {
  const params = new URLSearchParams({
    pageNumber: String(pageNumber),
    pageSize: String(pageSize),
  });
  const response = await fetch(getHistoryUrl(`/patients/${patientId}/medical-histories?${params}`), {
    headers: getHistoryAuthHeaders(token),
  });

  if (!response.ok) {
    throw new Error(await getHistoryErrorMessage(response, 'No se pudo conectar con el servicio de historias clínicas'));
  }

  const data = await response.json().catch(() => []);
  if (Array.isArray(data)) {
    return {
      items: data,
      pageNumber,
      pageSize,
      totalPages: 1,
      totalCount: data.length,
    };
  }

  const items = data?.items ?? data?.Items ?? [];
  return {
    items,
    pageNumber: data?.pageNumber ?? data?.PageNumber ?? pageNumber,
    pageSize: data?.pageSize ?? data?.PageSize ?? pageSize,
    totalPages: data?.totalPages ?? data?.TotalPages ?? 1,
    totalCount: data?.totalCount ?? data?.TotalCount ?? items.length,
  };
}

export async function createMedicalHistory(payload, token) {
  const response = await fetch(getHistoryUrl(`/medical-histories`), {
    method: 'POST',
    headers: getHistoryAuthHeaders(token),
    body: JSON.stringify(payload),
  });

  if (!response.ok) {
    throw new Error(await getHistoryErrorMessage(response, 'No se pudo conectar con el servicio de historias clínicas'));
  }

  const contentType = response.headers.get('content-type') ?? '';
  return contentType.includes('application/json')
    ? response.json().catch(() => null)
    : response.text().catch(() => null);
}
