function normalizePersonName(value = '') {
  return value
    .toLowerCase()
    .replace(/[^a-záéíóúñ\s]/g, '')
    .trim()
    .split(/\s+/)
    .filter(Boolean)
    .map(part => part.charAt(0).toUpperCase() + part.slice(1))
    .join(' ');
}

function onlyDigits(value = '') {
  return String(value).replace(/\D/g, '');
}

function isDniNumber(value = '') {
  const digits = onlyDigits(value);
  return digits.length >= 7 && digits.length <= 8;
}

function buildDniData({ name, surname, dni, sex, birthDate }) {
  const dniNumber = onlyDigits(dni);

  if (!isDniNumber(dniNumber) || !String(surname ?? '').trim()) {
    return null;
  }

  return {
    name: String(name ?? '').trim(),
    surname: String(surname ?? '').trim(),
    dni: dniNumber,
    sex: String(sex ?? '').trim().toUpperCase(),
    birthDate: String(birthDate ?? '').trim(),
  };
}

export function parseDniPdf417(rawText) {
  if (!rawText || typeof rawText !== 'string') {
    return null;
  }

  const parts = rawText
    .split('@')
    .map(part => part.trim())
    .filter(Boolean);

  if (parts.length < 5) {
    return null;
  }

  if (parts[0] === 'AR' && parts[1] === 'DNI') {
    return buildDniData({
      dni: parts[2],
      surname: parts[3],
      name: parts[4],
      sex: parts[5],
      birthDate: parts[6],
    });
  }

  if (isDniNumber(parts[4])) {
    return buildDniData({
      surname: parts[1],
      name: parts[2],
      sex: parts[3],
      dni: parts[4],
      birthDate: parts[6],
    });
  }

  if (isDniNumber(parts[0]) && parts.length >= 7) {
    return buildDniData({
      dni: parts[0],
      surname: parts[1],
      name: parts[2],
      sex: parts[3],
      birthDate: parts[6],
    });
  }

  return null;
}

export function mapDniToPatientForm(dniData) {
  const name = normalizePersonName(dniData?.name);
  const surname = normalizePersonName(dniData?.surname);
  const dni = String(dniData?.dni ?? '').trim();

  return {
    name,
    surname,
    email: '',
    password: '',
    phone: '',
    dni,
  };
}
