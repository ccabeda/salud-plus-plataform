import { useCallback, useEffect, useMemo, useState } from 'react';
import { getAuthToken } from '../../services/authStorageService';
import { createMedicalHistory, fetchMedicalHistoriesByPatient } from '../../services/historyService';
import { getExerciseConfig } from '../../utils/exerciseMapper';
import './PatientMetricsView.css';

const medicalHistoryPageSize = 10;

const getMedicalHistoryField = (historyItem, key) => (
  historyItem?.[key] ?? historyItem?.[`${key.charAt(0).toUpperCase()}${key.slice(1)}`]
);

const hasExplicitTimezone = (value) => /(?:Z|[+-]\d{2}:?\d{2})$/i.test(value);

const parseMedicalHistoryDate = (value) => {
  if (!value) {
    return new Date(NaN);
  }

  if (value instanceof Date) {
    return value;
  }

  if (typeof value === 'string' && value.includes('T') && !hasExplicitTimezone(value)) {
    return new Date(`${value}Z`);
  }

  return new Date(value);
};

const formatMedicalHistoryDate = (value) => {
  if (!value) {
    return 'Sin fecha';
  }

  const parsedDate = parseMedicalHistoryDate(value);

  if (Number.isNaN(parsedDate.getTime())) {
    return 'Sin fecha';
  }

  return parsedDate.toLocaleString('es-AR', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  });
};

const sortMedicalHistories = (items) => [...items].sort((first, second) => {
  const firstDate = parseMedicalHistoryDate(getMedicalHistoryField(first, 'createdAt') ?? 0);
  const secondDate = parseMedicalHistoryDate(getMedicalHistoryField(second, 'createdAt') ?? 0);

  return secondDate.getTime() - firstDate.getTime();
});

const normalizeText = (value) => String(value ?? '')
  .normalize('NFD')
  .replace(/[\u0300-\u036f]/g, '')
  .trim()
  .toUpperCase();

const disciplineCategoryMap = {
  Kinesiology: 'KINESIOLOGIA',
  SpeechTherapy: 'FONOAUDIOLOGIA',
  Occupational: 'TERAPIA OCUPACIONAL',
  OccupationalTherapy: 'TERAPIA OCUPACIONAL',
  Psychology: 'PSICOLOGIA',
};

const getExpectedExerciseCategory = (discipline) => disciplineCategoryMap[discipline] ?? normalizeText(discipline);

const parseMedicalHistoryDetails = (details) => {
  if (!details || typeof details !== 'string') {
    return details ?? null;
  }

  try {
    return JSON.parse(details);
  } catch {
    return details;
  }
};

const getHistoryExerciseId = (historyItem) => (
  getMedicalHistoryField(historyItem, 'exerciseId')
  ?? getMedicalHistoryField(getMedicalHistoryField(historyItem, 'exercise') ?? {}, 'id')
);

const getExerciseFromHistory = (historyItem) => {
  const details = parseMedicalHistoryDetails(getMedicalHistoryField(historyItem, 'details'));
  const exercise = getMedicalHistoryField(historyItem, 'exercise') ?? details?.exercise ?? {};
  const exerciseId = getHistoryExerciseId(historyItem);
  const config = getExerciseConfig(exerciseId ? { ...exercise, id: exerciseId } : exercise);

  return {
    id: exerciseId,
    name: getMedicalHistoryField(exercise, 'name') ?? config?.title ?? `Ejercicio #${exerciseId}`,
    category: getMedicalHistoryField(exercise, 'category') ?? '',
    score: getMedicalHistoryField(exercise, 'score') ?? config?.points ?? null,
    type: getMedicalHistoryField(exercise, 'type'),
    details,
  };
};

const isCompletedExerciseHistory = (historyItem) => (
  Boolean(getHistoryExerciseId(historyItem)) && getMedicalHistoryField(historyItem, 'complete') === true
);

const buildCompletedExercise = (historyItem) => ({
  medicalHistoryId: getMedicalHistoryField(historyItem, 'id'),
  completedAt: getMedicalHistoryField(historyItem, 'endAt') ?? getMedicalHistoryField(historyItem, 'createdAt'),
  ...getExerciseFromHistory(historyItem),
});

const formatExerciseAnswer = (details) => {
  const answer = details?.answer ?? details;

  if (!answer || typeof answer !== 'object' || Array.isArray(answer)) {
    return typeof answer === 'string' ? answer : '';
  }

  return Object.entries(answer)
    .filter(([key]) => !['exercise', 'assignedContent'].includes(key))
    .map(([key, value]) => {
      const formattedValue = typeof value === 'object' ? JSON.stringify(value) : String(value);
      return `${key}: ${formattedValue}`;
    })
    .join(' · ');
};

export default function PatientMedicalHistoryView({
  patient,
  professionalId,
  discipline,
  onBack,
}) {
  const [medicalHistories, setMedicalHistories] = useState([]);
  const [loadingMedicalHistories, setLoadingMedicalHistories] = useState(false);
  const [medicalHistoryError, setMedicalHistoryError] = useState('');
  const [newMedicalHistoryDetails, setNewMedicalHistoryDetails] = useState('');
  const [isCreatingMedicalHistory, setIsCreatingMedicalHistory] = useState(false);
  const [medicalHistoryPage, setMedicalHistoryPage] = useState(1);
  const [medicalHistoryTotalPages, setMedicalHistoryTotalPages] = useState(1);

  const patientId = Number(patient?.id);
  const resolvedProfessionalId = Number(professionalId);

  const loadMedicalHistories = useCallback(async (page = medicalHistoryPage) => {
    if (!Number.isFinite(patientId) || patientId <= 0) {
      setMedicalHistoryError('No se pudo identificar el paciente.');
      setMedicalHistories([]);
      setMedicalHistoryTotalPages(1);
      return;
    }

    setLoadingMedicalHistories(true);
    setMedicalHistoryError('');

    try {
      const token = getAuthToken();
      const data = await fetchMedicalHistoriesByPatient(patientId, token, {
        pageNumber: page,
        pageSize: medicalHistoryPageSize,
      });
      const sortedData = sortMedicalHistories(data.items);

      setMedicalHistories(sortedData);
      setMedicalHistoryPage(Number(data.pageNumber) || page);
      setMedicalHistoryTotalPages(Math.max(1, Number(data.totalPages) || 1));
    } catch {
      setMedicalHistories([]);
      setMedicalHistoryTotalPages(1);
      setMedicalHistoryError('No se pudo conectar con el servicio de historias clínicas');
    } finally {
      setLoadingMedicalHistories(false);
    }
  }, [medicalHistoryPage, patientId]);

  useEffect(() => {
    loadMedicalHistories(medicalHistoryPage);
  }, [loadMedicalHistories]);

  const completedExercises = useMemo(() => {
    const expectedCategory = getExpectedExerciseCategory(discipline);

    return medicalHistories
      .filter(isCompletedExerciseHistory)
      .map(buildCompletedExercise)
      .filter((exercise) => !expectedCategory || normalizeText(exercise.category) === expectedCategory);
  }, [discipline, medicalHistories]);

  const clinicalNotes = useMemo(() => (
    medicalHistories.filter((historyItem) => !getHistoryExerciseId(historyItem))
  ), [medicalHistories]);

  const handleCreateMedicalHistory = async (event) => {
    event.preventDefault();

    const details = newMedicalHistoryDetails.trim();

    if (!details) {
      setMedicalHistoryError('Ingresá una nota clínica.');
      return;
    }

    if (!Number.isFinite(patientId) || patientId <= 0 || !Number.isFinite(resolvedProfessionalId) || resolvedProfessionalId <= 0) {
      setMedicalHistoryError('No se pudo identificar el paciente o profesional.');
      return;
    }

    setIsCreatingMedicalHistory(true);
    setMedicalHistoryError('');

    try {
      const token = getAuthToken();

      await createMedicalHistory({
        patientId,
        professionalId: resolvedProfessionalId,
        details,
        exerciseId: null,
        complete: false,
      }, token);

      setNewMedicalHistoryDetails('');
      setMedicalHistories(currentHistories => sortMedicalHistories([
        {
          id: `local-${Date.now()}`,
          patientId,
          professionalId: resolvedProfessionalId,
          details,
          exerciseId: null,
          complete: false,
          createdAt: new Date().toISOString(),
        },
        ...currentHistories,
      ]));
      setMedicalHistoryPage(1);
      await loadMedicalHistories(1);
    } catch (error) {
      setMedicalHistoryError(error.message || 'No se pudo conectar con el servicio de historias clínicas');
    } finally {
      setIsCreatingMedicalHistory(false);
    }
  };

  return (
    <div className="card shadow-sm border-0 rounded-4 p-4 bg-white">
      <div className="d-flex justify-content-between align-items-center mb-4 border-bottom pb-3">
        <div>
          <span className="dashboard-section-eyebrow">Historia médica</span>
          <h4 className="fw-bold text-teal-custom m-0">Historia médica del paciente</h4>
          <span className="text-muted small">Paciente: <strong>{patient?.name || 'Seleccionado'}</strong></span>
        </div>
        <button className="btn btn-outline-secondary btn-sm rounded-3 px-3" onClick={onBack}>
          <i className="bi bi-arrow-left me-1"></i> Volver a métricas
        </button>
      </div>

      {medicalHistoryError && (
        <div className="alert alert-danger py-2 small mb-3" role="alert">
          {medicalHistoryError}
        </div>
      )}

      <div className="mb-4">
        <h5 className="fw-bold text-teal-custom mb-3">
          <i className="bi bi-check-circle-fill me-2"></i>Ejercicios completados
        </h5>
        {loadingMedicalHistories ? (
          <div className="d-flex align-items-center gap-2 text-muted small py-2">
            <div className="spinner-border spinner-border-sm text-teal-custom" role="status">
              <span className="visually-hidden">Cargando...</span>
            </div>
            Cargando ejercicios completados...
          </div>
        ) : completedExercises.length === 0 ? (
          <div className="text-muted small py-2">Sin ejercicios completados.</div>
        ) : (
          <div className="d-flex flex-column gap-2 mb-3">
            {completedExercises.map((ex) => (
              <div key={ex.medicalHistoryId} className="border rounded-3 p-3 bg-light">
                <div className="d-flex justify-content-between align-items-center">
                  <strong className="text-dark">{ex.name}</strong>
                  {ex.score !== null && <span className="badge bg-teal-custom rounded-pill">{ex.score} pts</span>}
                </div>
                <div className="d-flex gap-3 mt-1 small text-muted">
                  <span>{ex.category || 'Disciplina no especificada'}</span>
                  <span>{formatMedicalHistoryDate(ex.completedAt)}</span>
                </div>
                {formatExerciseAnswer(ex.details) && (
                  <p className="small text-secondary mt-2 mb-0">{formatExerciseAnswer(ex.details)}</p>
                )}
              </div>
            ))}
          </div>
        )}
      </div>

      <div className="patient-metrics-medical-list">
        {loadingMedicalHistories ? (
          <div className="patient-metrics-empty-detail">
            <div className="spinner-border spinner-border-sm text-teal-custom me-2" role="status">
              <span className="visually-hidden">Cargando...</span>
            </div>
            Cargando historia médica...
          </div>
        ) : clinicalNotes.length === 0 ? (
          <div className="patient-metrics-empty-detail">
            Sin historia médica registrada para este paciente.
          </div>
        ) : (
          clinicalNotes.map((historyItem, index) => (
            <article
              key={getMedicalHistoryField(historyItem, 'id') ?? `${getMedicalHistoryField(historyItem, 'createdAt')}-${index}`}
              className="patient-metrics-medical-item"
            >
              <span className="patient-metrics-medical-date">
                {formatMedicalHistoryDate(getMedicalHistoryField(historyItem, 'createdAt'))}
              </span>
              <p className="patient-metrics-medical-details">
                {getMedicalHistoryField(historyItem, 'details') || 'Sin detalle registrado.'}
              </p>
            </article>
          ))
        )}
      </div>

      <div className="d-flex justify-content-center align-items-center mt-3 mb-4 gap-3">
        <button
          type="button"
          className={`btn btn-outline-secondary px-4 ${medicalHistoryPage <= 1 ? 'invisible' : ''}`}
          onClick={() => {
            const previousPage = Math.max(1, medicalHistoryPage - 1);
            setMedicalHistoryPage(previousPage);
            loadMedicalHistories(previousPage);
          }}
          disabled={loadingMedicalHistories || medicalHistoryPage <= 1}
        >
          <i className="bi bi-chevron-left me-2"></i>Anterior
        </button>

        <span className="fw-bold text-secondary">
          Página {medicalHistoryPage}
        </span>

        <button
          type="button"
          className={`btn btn-outline-secondary px-4 ${medicalHistoryPage >= medicalHistoryTotalPages ? 'invisible' : ''}`}
          onClick={() => {
            const nextPage = Math.min(medicalHistoryTotalPages, medicalHistoryPage + 1);
            setMedicalHistoryPage(nextPage);
            loadMedicalHistories(nextPage);
          }}
          disabled={loadingMedicalHistories || medicalHistoryPage >= medicalHistoryTotalPages}
        >
          Siguiente <i className="bi bi-chevron-right ms-2"></i>
        </button>
      </div>

      <form className="patient-metrics-medical-form" onSubmit={handleCreateMedicalHistory} noValidate>
        <label className="form-label fw-bold text-dark" htmlFor="medical-history-details-page">
          Ingresar nueva nota clínica
        </label>
        <textarea
          id="medical-history-details-page"
          className="form-control"
          value={newMedicalHistoryDetails}
          onChange={(event) => setNewMedicalHistoryDetails(event.target.value)}
          disabled={isCreatingMedicalHistory}
          placeholder="Escribí la evolución, indicaciones o dato clínico relevante..."
        />
        <button type="submit" className="btn btn-salud py-2 rounded-3 fw-bold align-self-start px-4" disabled={isCreatingMedicalHistory}>
          {isCreatingMedicalHistory ? 'Guardando registro...' : 'Guardar'}
        </button>
      </form>
    </div>
  );
}
