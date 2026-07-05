import { getHistoryUrl } from '../config/apiConfig';

function getExerciseAuthHeaders(token) {
  return {
    'Content-Type': 'application/json',
    ...(token ? { Authorization: `Bearer ${token}` } : {}),
  };
}

async function getExerciseErrorMessage(response, fallback) {
  const contentType = response.headers.get('content-type') ?? '';

  if (contentType.includes('application/json')) {
    const data = await response.json().catch(() => null);
    return data?.message ?? data?.Message ?? data?.title ?? data?.Title ?? fallback;
  }

  const text = await response.text().catch(() => '');
  return text || fallback;
}

export async function fetchPendingExercise(patientId, token) {
  const response = await fetch(
    getHistoryUrl(`/patients/${patientId}/medical-histories/pending-exercise`),
    { headers: getExerciseAuthHeaders(token) },
  );

  if (response.status === 404) {
    return null;
  }

  if (!response.ok) {
    throw new Error(await getExerciseErrorMessage(response, 'No se pudo obtener el ejercicio pendiente.'));
  }

  return response.json();
}

export async function fetchCompletedExercises(patientId, token, { page = 1, pageSize = 10 } = {}) {
  const params = new URLSearchParams({ pageNumber: String(page), pageSize: String(pageSize) });
  const response = await fetch(
    getHistoryUrl(`/patients/${patientId}/medical-histories/completed-exercises?${params}`),
    { headers: getExerciseAuthHeaders(token) },
  );

  if (!response.ok) {
    throw new Error(await getExerciseErrorMessage(response, 'No se pudieron obtener los ejercicios completados.'));
  }

  const data = await response.json();
  const items = Array.isArray(data) ? data : (data?.items ?? data?.Items ?? []);
  const totalCount = data?.totalCount
    ?? data?.TotalCount
    ?? data?.totalItems
    ?? data?.TotalItems
    ?? items.length;

  return {
    items: items.map((item) => ({
      medicalHistoryId: item.medicalHistoryId ?? item.MedicalHistoryId ?? item.id ?? item.Id,
      exerciseId: item.exerciseId ?? item.ExerciseId,
      name: item.exerciseName ?? item.ExerciseName ?? 'Ejercicio',
      category: item.exerciseCategory ?? item.ExerciseCategory ?? '',
      score: item.exerciseScore ?? item.ExerciseScore ?? 0,
      completedAt: item.completedAt ?? item.CompletedAt ?? item.endAt ?? item.EndAt,
      type: item.exerciseType ?? item.ExerciseType ?? item.type ?? item.Type,
    })),
    totalCount,
  };
}

export async function completeExercise(medicalHistoryId, details, token) {
  const response = await fetch(
    getHistoryUrl(`/medical-histories/${medicalHistoryId}/complete`),
    {
      method: 'PATCH',
      headers: getExerciseAuthHeaders(token),
      body: JSON.stringify({ details }),
    },
  );

  if (!response.ok) {
    throw new Error(await getExerciseErrorMessage(response, 'No se pudo completar el ejercicio.'));
  }

  const contentType = response.headers.get('content-type') ?? '';
  return contentType.includes('application/json')
    ? response.json().catch(() => null)
    : response.text().catch(() => null);
}
