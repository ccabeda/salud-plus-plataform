import { useCallback, useEffect, useMemo, useState } from 'react';
import DatePicker from 'react-datepicker';
import { es } from 'date-fns/locale';
import { getHistoryUrl } from '../../config/apiConfig';
import { getAuthHeaders } from '../../services/authStorageService';
import { fetchProfessionalsByIds } from '../../services/accountService';

const initialFilters = {
  action: '',
  entityType: '',
  userId: '',
  createdAt: '',
};

const actionLabels = {
  CREATE: 'Creación',
  CREATED: 'Creación',
  CREATE_USER: 'Creación de usuario',
  CREATED_USER: 'Creación de usuario',
  UPDATE: 'Actualización',
  UPDATED: 'Actualización',
  UPDATE_USER: 'Actualización de usuario',
  UPDATED_USER: 'Actualización de usuario',
  DELETE: 'Eliminación',
  DELETED: 'Eliminación',
  DELETE_USER: 'Eliminación de usuario',
  DELETED_USER: 'Eliminación de usuario',
  LOGIN: 'Inicio de sesión',
  LOGOUT: 'Cierre de sesión',
  PAYMENT: 'Pago',
  PAYAPPOINTMENT: 'Pago de turno',
  PAY_APPOINTMENT: 'Pago de turno',
  CREATE_PAYMENT: 'Registro de pago',
  USERCREATION: 'Creación de usuario',
  USER_CREATION: 'Creación de usuario',
  USERDELETE: 'Eliminación de usuario',
  USER_DELETE: 'Eliminación de usuario',
  PATIENTABSENCEALERT: 'Alerta de ausencia del paciente',
  PATIENT_ABSENCE_ALERT: 'Alerta de ausencia del paciente',
  PATIENTWORSENINGALERT: 'Alerta de empeoramiento del paciente',
  PATIENT_WORSENING_ALERT: 'Alerta de empeoramiento del paciente',
  MARK_ASSISTANCE: 'Asistencia marcada',
  CREATE_APPOINTMENT: 'Creación de turno',
  UPDATE_APPOINTMENT: 'Actualización de turno',
  DELETE_APPOINTMENT: 'Eliminación de turno',
  COMPLETE_EXERCISE: 'Ejercicio completado',
  PROFESSIONALSCHEDULEBLOCKED: 'Horario bloqueado',
  PROFESSIONAL_SCHEDULE_BLOCKED: 'Horario bloqueado',
};

const entityLabels = {
  User: 'Usuario',
  USER: 'Usuario',
  Patient: 'Paciente',
  PATIENT: 'Paciente',
  Professional: 'Profesional',
  PROFESSIONAL: 'Profesional',
  Appointment: 'Turno',
  APPOINTMENT: 'Turno',
  MedicalHistory: 'Historia médica',
  MEDICALHISTORY: 'Historia médica',
  MEDICAL_HISTORY: 'Historia médica',
  Payment: 'Pago',
  PAYMENT: 'Pago',
  Clinic: 'Clínica',
  CLINIC: 'Clínica',
  Exercise: 'Ejercicio',
  EXERCISE: 'Ejercicio',
  ProfessionalSchedule: 'Agenda profesional',
  PROFESSIONALSCHEDULE: 'Agenda profesional',
};

const actionOptions = [
  { value: '', label: 'Todas las acciones' },
  { value: 'UserCreation', label: 'Creación de usuario' },
  { value: 'UserDelete', label: 'Eliminación de usuario' },
  { value: 'PayAppointment', label: 'Pago de turno' },
  { value: 'COMPLETE_EXERCISE', label: 'Ejercicio completado' },
  { value: 'ProfessionalScheduleBlocked', label: 'Horario bloqueado' },
  { value: 'PatientAbsenceAlert', label: 'Ausencia' },
  { value: 'PatientWorseningAlert', label: 'Empeoramiento' },
];

const entityOptions = [
  { value: '', label: 'Todas las entidades' },
  { value: 'User', label: 'Usuario' },
  { value: 'Patient', label: 'Paciente' },
  { value: 'Professional', label: 'Profesional' },
  { value: 'Appointment', label: 'Turno' },
  { value: 'MedicalHistory', label: 'Historia médica' },
  { value: 'Payment', label: 'Pago' },
  { value: 'Clinic', label: 'Clínica' },
];

const pageSizeOptions = [
  { value: 10, label: '10 registros' },
  { value: 20, label: '20 registros' },
  { value: 50, label: '50 registros' },
];

const detailKeyLabels = {
  level: 'Nivel',
  free: 'Gratis',
  isfree: 'Gratis',
  discount: 'Descuento',
  paidamount: 'Monto pagado',
  patientid: 'Paciente',
  professionalid: 'Profesional',
  professional: 'Profesional',
  profesional: 'Profesional',
  appointmentid: 'Turno',
  clinicid: 'Clínica',
  amount: 'Monto original',
  price: 'Precio',
  totalincome: 'Ingresos totales',
  createdat: 'Fecha',
  startat: 'Inicio',
  endat: 'Fin',
  reason: 'Motivo',
  note: 'Nota',
  details: 'Detalle',
  name: 'Nombre',
  email: 'Mail',
  role: 'Rol',
  score: 'Puntos',
  points: 'Puntos',
  exerciseid: 'Ejercicio',
  medicalhistoryid: 'Historia médica',
  entityid: 'Entidad',
  entitytype: 'Tipo de entidad',
};

const detailValueLabels = {
  Bronze: 'Bronce',
  Silver: 'Plata',
  Gold: 'Oro',
  Platinum: 'Platino',
  True: 'Sí',
  False: 'No',
  true: 'Sí',
  false: 'No',
};

function readValue(source, key, fallback = '') {
  return source?.[key] ?? source?.[`${key.charAt(0).toUpperCase()}${key.slice(1)}`] ?? fallback;
}

function normalizeKey(value) {
  return String(value ?? '').trim().replace(/\s+/g, '_').replace(/-/g, '_').toUpperCase();
}

function splitWords(value) {
  return String(value ?? '')
    .replace(/([a-záéíóúñ])([A-ZÁÉÍÓÚÑ])/g, '$1 $2')
    .replace(/[_-]+/g, ' ')
    .trim();
}

function getActionLabel(value) {
  const normalized = normalizeKey(value);
  const directLabel = actionLabels[normalized] ?? actionLabels[value];

  if (directLabel) {
    return directLabel;
  }

  return translateAuditText(splitWords(value)) || 'Acción registrada';
}

function getEntityLabel(value) {
  const normalized = normalizeKey(value);
  const directLabel = entityLabels[normalized] ?? entityLabels[value];

  if (directLabel) {
    return directLabel;
  }

  return translateAuditText(splitWords(value)) || 'Sin entidad';
}

function parseDateInput(value) {
  if (!value) return null;
  const [year, month, day] = String(value).split('-').map(Number);
  const date = new Date(year, month - 1, day);
  return Number.isNaN(date.getTime()) ? null : date;
}

function toDateInput(date) {
  if (!(date instanceof Date) || Number.isNaN(date.getTime())) return '';
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
}

function formatFilterDate(value) {
  const date = parseDateInput(value);

  if (!date) {
    return 'Seleccionar fecha';
  }

  return new Intl.DateTimeFormat('es-AR', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
  }).format(date);
}

function formatAuditDate(value) {
  if (!value) {
    return 'Sin fecha';
  }

  const rawValue = String(value);
  const valueHasTimezone = /z$|[+-]\d{2}:?\d{2}$/i.test(rawValue);
  const date = new Date(valueHasTimezone ? rawValue : `${rawValue}Z`);

  if (Number.isNaN(date.getTime())) {
    return 'Sin fecha';
  }

  return new Intl.DateTimeFormat('es-AR', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
    timeZone: 'America/Argentina/Buenos_Aires',
  }).format(date);
}

function isProfessionalDetailKey(key) {
  const normalizedKey = normalizeKey(key).replace(/_/g, '').toLowerCase();
  return normalizedKey === 'professional'
    || normalizedKey === 'professionalid'
    || normalizedKey === 'profesional'
    || normalizedKey === 'profesionalid';
}

function getProfessionalDisplayName(professional) {
  if (!professional) {
    return '';
  }

  const fullName = professional.fullName ?? professional.FullName;

  if (fullName) {
    return fullName;
  }

  const name = professional.name ?? professional.Name ?? '';
  const surname = professional.surname ?? professional.Surname ?? '';
  return `${name} ${surname}`.trim();
}

function getProfessionalIdFromResponse(professional) {
  return Number(
    professional?.professionalId
    ?? professional?.ProfessionalId
    ?? professional?.id
    ?? professional?.Id
  );
}

function extractProfessionalIdsFromDetails(value) {
  if (!value) {
    return [];
  }

  const ids = new Set();
  const rawValue = String(value);

  try {
    const parsed = JSON.parse(rawValue);

    if (parsed && typeof parsed === 'object' && !Array.isArray(parsed)) {
      Object.entries(parsed).forEach(([key, detailValue]) => {
        if (isProfessionalDetailKey(key)) {
          const id = Number(detailValue);
          if (Number.isFinite(id)) {
            ids.add(id);
          }
        }
      });
    }
  } catch {
    ids.clear();
  }

  rawValue.replace(/(professionalId|profesionalId|professional|profesional)\s*:\s*(\d+)/gi, (match, key, idValue) => {
    const id = Number(idValue);
    if (Number.isFinite(id)) {
      ids.add(id);
    }
    return match;
  });

  return [...ids];
}

function formatAuditDetailValue(value, key = '', professionalNames = {}) {
  if (value === null || value === undefined) {
    return 'Sin dato';
  }

  const stringValue = String(value).trim();

  if (isProfessionalDetailKey(key)) {
    const professionalName = professionalNames[Number(stringValue)];
    if (professionalName) {
      return professionalName;
    }
  }

  const valueLabel = detailValueLabels[stringValue];

  if (valueLabel) {
    return valueLabel;
  }

  if (/^\d{4}-\d{2}-\d{2}T/.test(stringValue)) {
    return formatAuditDate(stringValue);
  }

  return translateAuditText(stringValue);
}

function getDetailKeyLabel(key) {
  const normalizedKey = normalizeKey(key).replace(/_/g, '').toLowerCase();
  return detailKeyLabels[normalizedKey] ?? translateAuditText(splitWords(key));
}

function translateAuditText(value) {
  if (!value) {
    return '';
  }

  let translated = String(value);

  const replacements = [
    [/\bPay Appointment\b/gi, 'Pago de turno'],
    [/\bComplete Exercise\b/gi, 'Ejercicio completado'],
    [/\bProfessional Schedule Blocked\b/gi, 'Horario bloqueado'],
    [/\bPatient Worsening Alert\b/gi, 'Alerta de empeoramiento del paciente'],
    [/\bPatient Absence Alert\b/gi, 'Alerta de ausencia del paciente'],
    [/\bUser Creation\b/gi, 'Creación de usuario'],
    [/\bUser Delete\b/gi, 'Eliminación de usuario'],
    [/\bcreated\b/gi, 'creó'],
    [/\bupdated\b/gi, 'actualizó'],
    [/\bdeleted\b/gi, 'eliminó'],
    [/\bregistered\b/gi, 'registró'],
    [/\blogged in\b/gi, 'inició sesión'],
    [/\blogged out\b/gi, 'cerró sesión'],
    [/\bpayment\b/gi, 'pago'],
    [/\bappointment\b/gi, 'turno'],
    [/\bappointments\b/gi, 'turnos'],
    [/\bpatient\b/gi, 'paciente'],
    [/\bpatients\b/gi, 'pacientes'],
    [/\bprofessional\b/gi, 'profesional'],
    [/\bprofessionals\b/gi, 'profesionales'],
    [/\bsecretary\b/gi, 'secretaria'],
    [/\badmin\b/gi, 'administrador'],
    [/\buser\b/gi, 'usuario'],
    [/\busers\b/gi, 'usuarios'],
    [/\bclinic\b/gi, 'clínica'],
    [/\bmedicine\b/gi, 'medicamento'],
    [/\binventory\b/gi, 'inventario'],
    [/\bmedical history\b/gi, 'historia médica'],
    [/\bexercise\b/gi, 'ejercicio'],
    [/\bassistance\b/gi, 'asistencia'],
    [/\bpoints\b/gi, 'puntos'],
    [/\blevel\b/gi, 'nivel'],
    [/\bdiscount\b/gi, 'descuento'],
    [/\brole\b/gi, 'rol'],
    [/\bfrom\b/gi, 'de'],
    [/\bto\b/gi, 'a'],
    [/\bwith id\b/gi, 'con ID'],
    [/\bid\b/gi, 'ID'],
    [/\bsuccessfully\b/gi, 'correctamente'],
    [/\btrue\b/gi, 'sí'],
    [/\bfalse\b/gi, 'no'],
    [/\bbronze\b/gi, 'bronce'],
    [/\bsilver\b/gi, 'plata'],
    [/\bgold\b/gi, 'oro'],
    [/\bplatinum\b/gi, 'platino'],
    [/estara/gi, 'estará'],
  ];

  replacements.forEach(([pattern, replacement]) => {
    translated = translated.replace(pattern, replacement);
  });

  return translated;
}

function translateAuditDetails(value, professionalNames = {}) {
  if (!value) {
    return 'Sin detalle';
  }

  let translated = String(value);

  try {
    const parsed = JSON.parse(translated);

    if (parsed && typeof parsed === 'object' && !Array.isArray(parsed)) {
      return Object.entries(parsed)
        .map(([key, detailValue]) => `${getDetailKeyLabel(key)}: ${formatAuditDetailValue(detailValue, key, professionalNames)}`)
        .join(' - ');
    }
  } catch {
    translated = String(value);
  }

  translated = translated.replace(/([A-Za-zÁÉÍÓÚáéíóúÑñ]+)\s*:\s*([^,;]+)/g, (match, rawKey, rawValue) => {
    const normalizedKey = normalizeKey(rawKey).replace(/_/g, '').toLowerCase();
    const label = detailKeyLabels[normalizedKey] ?? rawKey;
    const cleanValue = rawValue.trim();
    const valueLabel = formatAuditDetailValue(cleanValue, rawKey, professionalNames);
    return `${label}: ${valueLabel}`;
  });

  return translateAuditText(translated).replace(/,\s*/g, ' - ');
}

function normalizeAuditResponse(data, fallbackPage, fallbackSize) {
  const items = data?.items ?? data?.Items ?? [];

  return {
    items: Array.isArray(items) ? items : [],
    totalItems: data?.totalItems ?? data?.TotalItems ?? items.length ?? 0,
    totalPages: data?.totalPages ?? data?.TotalPages ?? 1,
    currentPage: data?.currentPage ?? data?.CurrentPage ?? fallbackPage,
    pageSize: data?.pageSize ?? data?.PageSize ?? fallbackSize,
  };
}

async function readAuditError(response) {
  const contentType = response.headers.get('content-type');

  if (contentType?.includes('application/json')) {
    const data = await response.json().catch(() => null);
    return data?.message ?? data?.Message ?? data?.title ?? data?.Title ?? 'No se pudieron cargar los registros.';
  }

  const text = await response.text().catch(() => '');
  return text || 'No se pudieron cargar los registros.';
}

function AuditCustomSelect({ label, value, options, isOpen, onToggle, onSelect }) {
  const selectedOption = options.find((option) => String(option.value) === String(value)) ?? options[0];

  return (
    <label>
      <span>{label}</span>
      <div className="admin-custom-select admin-audit-custom-select">
        <button className="admin-select-trigger" type="button" onClick={onToggle}>
          <span className="admin-select-value">{selectedOption.label}</span>
          <span className="admin-select-chevron"><i className="bi bi-chevron-down" /></span>
        </button>
        {isOpen && (
          <div className="admin-select-menu admin-audit-select-menu">
            {options.map((option) => (
              <button
                className={`admin-select-option ${String(option.value) === String(value) ? 'is-selected' : ''}`}
                key={option.value || option.label}
                type="button"
                onClick={() => onSelect(option.value)}
              >
                <span className="admin-option-main">{option.label}</span>
              </button>
            ))}
          </div>
        )}
      </div>
    </label>
  );
}

export default function AdminAuditLogView({ onBack }) {
  const [filters, setFilters] = useState(initialFilters);
  const [appliedFilters, setAppliedFilters] = useState(initialFilters);
  const [pageNumber, setPageNumber] = useState(1);
  const [pageSize, setPageSize] = useState(10);
  const [openSelect, setOpenSelect] = useState('');
  const [isDateCalendarOpen, setIsDateCalendarOpen] = useState(false);
  const [auditLogs, setAuditLogs] = useState([]);
  const [professionalNames, setProfessionalNames] = useState({});
  const [pagination, setPagination] = useState({
    totalItems: 0,
    totalPages: 1,
    currentPage: 1,
    pageSize: 10,
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  const queryString = useMemo(() => {
    const params = new URLSearchParams();

    if (appliedFilters.action.trim()) {
      params.set('Action', appliedFilters.action.trim());
    }

    if (appliedFilters.entityType.trim()) {
      params.set('EntityType', appliedFilters.entityType.trim());
    }

    if (appliedFilters.userId.trim()) {
      params.set('UserId', appliedFilters.userId.trim());
    }

    if (appliedFilters.createdAt) {
      params.set('CreatedAt', appliedFilters.createdAt);
    }

    params.set('PageNumber', String(pageNumber));
    params.set('PageSize', String(pageSize));

    return params.toString();
  }, [appliedFilters, pageNumber, pageSize]);

  const loadAuditLogs = useCallback(async () => {
    try {
      setLoading(true);
      setError('');

      const response = await fetch(getHistoryUrl(`/audit-logs/paged?${queryString}`), {
        headers: getAuthHeaders(),
      });

      if (!response.ok) {
        throw new Error(await readAuditError(response));
      }

      const data = await response.json();
      const normalized = normalizeAuditResponse(data, pageNumber, pageSize);
      setAuditLogs(normalized.items);
      setPagination(normalized);
    } catch (err) {
      setAuditLogs([]);
      setError(err?.message || 'No se pudieron cargar los registros.');
    } finally {
      setLoading(false);
    }
  }, [pageNumber, pageSize, queryString]);

  useEffect(() => {
    loadAuditLogs();
  }, [loadAuditLogs]);

  useEffect(() => {
    const professionalIds = [
      ...new Set(
        auditLogs.flatMap((log) => extractProfessionalIdsFromDetails(readValue(log, 'details', '')))
      ),
    ].filter((id) => Number.isFinite(id) && !professionalNames[id]);

    if (professionalIds.length === 0) {
      return;
    }

    let isMounted = true;

    fetchProfessionalsByIds(professionalIds)
      .then((professionals) => {
        if (!isMounted || !Array.isArray(professionals)) {
          return;
        }

        setProfessionalNames((current) => {
          const next = { ...current };

          professionals.forEach((professional) => {
            const id = getProfessionalIdFromResponse(professional);
            const name = getProfessionalDisplayName(professional);

            if (Number.isFinite(id) && name) {
              next[id] = name;
            }
          });

          return next;
        });
      })
      .catch(() => undefined);

    return () => {
      isMounted = false;
    };
  }, [auditLogs, professionalNames]);

  useEffect(() => {
    const timerId = window.setTimeout(() => {
      setPageNumber(1);
      setAppliedFilters((current) => ({ ...current, userId: filters.userId }));
    }, 350);

    return () => window.clearTimeout(timerId);
  }, [filters.userId]);

  const updateFilter = (field, value) => {
    if (field === 'userId') {
      setFilters((current) => ({ ...current, [field]: value.replace(/\D/g, '') }));
      return;
    }

    setFilters((current) => ({ ...current, [field]: value }));
  };

  const selectFilter = (field, value) => {
    const normalizedValue = value === null || value === undefined ? '' : String(value);
    const nextFilters = { ...filters, [field]: normalizedValue };
    setFilters(nextFilters);
    setAppliedFilters(nextFilters);
    setPageNumber(1);
    setOpenSelect('');
  };

  const selectDate = (date) => {
    const nextValue = toDateInput(date);
    const nextFilters = { ...filters, createdAt: nextValue };
    setFilters(nextFilters);
    setAppliedFilters(nextFilters);
    setPageNumber(1);
    setIsDateCalendarOpen(false);
  };

  const applyFilters = (event) => {
    event.preventDefault();
    setPageNumber(1);
    setAppliedFilters(filters);
  };

  const clearFilters = () => {
    setFilters(initialFilters);
    setAppliedFilters(initialFilters);
    setPageNumber(1);
    setOpenSelect('');
    setIsDateCalendarOpen(false);
  };

  const hasPreviousPage = pageNumber > 1;
  const hasNextPage = pageNumber < Math.max(1, pagination.totalPages);

  return (
    <section className="admin-page-section admin-audit-section">
      <button className="admin-back-button" type="button" onClick={onBack}>
        <i className="bi bi-arrow-left" /> Volver al inicio
      </button>

      <div className="admin-audit-header">
        <div>
          <span className="dashboard-section-eyebrow">Auditoría</span>
          <h1>Audit log</h1>
          <p>Consultá los movimientos registrados por acción, entidad, usuario o fecha.</p>
        </div>
        <div className="admin-audit-counter">
          <strong>{loading ? '...' : pagination.totalItems}</strong>
          <span>registros</span>
        </div>
      </div>

      <form className="admin-audit-filters" onSubmit={applyFilters}>
        <AuditCustomSelect
          label="Acción"
          value={filters.action}
          options={actionOptions}
          isOpen={openSelect === 'action'}
          onToggle={() => setOpenSelect((current) => (current === 'action' ? '' : 'action'))}
          onSelect={(value) => selectFilter('action', value)}
        />

        <AuditCustomSelect
          label="Entidad"
          value={filters.entityType}
          options={entityOptions}
          isOpen={openSelect === 'entityType'}
          onToggle={() => setOpenSelect((current) => (current === 'entityType' ? '' : 'entityType'))}
          onSelect={(value) => selectFilter('entityType', value)}
        />

        <label>
          <span>Usuario</span>
          <input
            className="form-control"
            value={filters.userId}
            onChange={(event) => updateFilter('userId', event.target.value)}
            placeholder="ID de usuario"
            inputMode="numeric"
          />
        </label>

        <label>
          <span>Fecha</span>
          <div className="admin-inventory-date-picker admin-audit-date-picker">
            <button
              className="admin-select-trigger"
              type="button"
              onClick={() => {
                setOpenSelect('');
                setIsDateCalendarOpen((current) => !current);
              }}
            >
              <span className="admin-select-value">{formatFilterDate(filters.createdAt)}</span>
              <span className="admin-select-chevron"><i className="bi bi-calendar3" /></span>
            </button>
            {isDateCalendarOpen && (
              <div className="admin-inventory-calendar admin-audit-calendar">
                <DatePicker
                  inline
                  selected={parseDateInput(filters.createdAt)}
                  onChange={selectDate}
                  locale={es}
                  dateFormat="dd/MM/yyyy"
                  calendarClassName="appointment-inline-calendar"
                  showPopperArrow={false}
                />
              </div>
            )}
          </div>
        </label>

        <AuditCustomSelect
          label="Mostrar"
          value={pageSize}
          options={pageSizeOptions}
          isOpen={openSelect === 'pageSize'}
          onToggle={() => setOpenSelect((current) => (current === 'pageSize' ? '' : 'pageSize'))}
          onSelect={(value) => {
            setPageSize(Number(value));
            setPageNumber(1);
            setOpenSelect('');
          }}
        />

        <div className="admin-audit-filter-actions">
          <button className="btn btn-salud" type="submit" disabled={loading}>
            <i className="bi bi-search" /> Buscar
          </button>
          <button className="btn btn-outline-secondary" type="button" onClick={clearFilters} disabled={loading}>
            Limpiar
          </button>
        </div>
      </form>

      {error && (
        <div className="admin-kpi-error">
          <i className="bi bi-exclamation-triangle-fill" />
          <span>{error}</span>
        </div>
      )}

      <div className="admin-audit-list">
        {loading && (
          <div className="admin-audit-empty">
            <div className="spinner-border spinner-border-sm" role="status" />
            <span>Cargando registros...</span>
          </div>
        )}

        {!loading && auditLogs.length === 0 && !error && (
          <div className="admin-audit-empty">
            <i className="bi bi-journal-x" />
            <span>No hay registros para los filtros seleccionados.</span>
          </div>
        )}

        {!loading && auditLogs.map((log) => {
          const action = readValue(log, 'action');
          const entityType = readValue(log, 'entityType');
          const entityId = readValue(log, 'entityId');
          const userId = readValue(log, 'userId', 'Sistema');
          const details = readValue(log, 'details', 'Sin detalle');
          const createdAt = readValue(log, 'createdAt');

          return (
            <article className="admin-audit-card" key={readValue(log, 'id', `${action}-${entityType}-${createdAt}`)}>
              <div className="admin-audit-card-main">
                <span className="admin-audit-date">{formatAuditDate(createdAt)}</span>
                <h2>{getActionLabel(action)}</h2>
                <p>{translateAuditDetails(details, professionalNames)}</p>
              </div>

              <div className="admin-audit-meta">
                <span>
                  <strong>Entidad</strong>
                  {getEntityLabel(entityType)}
                  {entityId ? ` #${entityId}` : ''}
                </span>
                <span>
                  <strong>Usuario</strong>
                  {userId || 'Sistema'}
                </span>
              </div>
            </article>
          );
        })}
      </div>

      <div className="admin-audit-pagination">
        <button
          className={`btn btn-salud px-4 ${hasPreviousPage ? '' : 'invisible'}`}
          type="button"
          onClick={() => setPageNumber((current) => Math.max(1, current - 1))}
          disabled={!hasPreviousPage || loading}
        >
          <i className="bi bi-chevron-left me-2" /> Anterior
        </button>

        <span>Página {pagination.currentPage} de {Math.max(1, pagination.totalPages)}</span>

        <button
          className={`btn btn-salud px-4 ${hasNextPage ? '' : 'invisible'}`}
          type="button"
          onClick={() => setPageNumber((current) => current + 1)}
          disabled={!hasNextPage || loading}
        >
          Siguiente <i className="bi bi-chevron-right ms-2" />
        </button>
      </div>
    </section>
  );
}
