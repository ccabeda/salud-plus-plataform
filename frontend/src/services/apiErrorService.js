export async function readApiError(response, fallbackMessage = 'No se pudo completar la operación.') {
  if (response.status === 401 || response.status === 403) {
    return 'No tenés permisos para realizar esta acción.';
  }

  const contentType = response.headers.get('content-type') ?? '';

  if (contentType.includes('application/json')) {
    const data = await response.json().catch(() => null);
    return data?.message
      ?? data?.Message
      ?? data?.title
      ?? data?.Title
      ?? data?.errors?.[0]?.Mensaje
      ?? data?.errors?.[0]?.message
      ?? fallbackMessage;
  }

  const text = await response.text().catch(() => '');
  return text || fallbackMessage;
}
