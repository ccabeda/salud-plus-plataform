import { useCallback, useEffect, useState } from 'react';
import { fetchPatientPointsByUserId } from '../services/accountService';
import { getAuthToken, getStoredAuthUser } from '../services/authStorageService';
import { completeExercise, fetchCompletedExercises, fetchPendingExercise } from '../services/exerciseService';
import { decodeToken } from '../utils/auth';

function resolveUserIdFromToken(token) {
  const decodedToken = decodeToken(token);
  const idClaim = 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier';
  const rawUserId = decodedToken?.[idClaim] ?? decodedToken?.nameid ?? decodedToken?.sub ?? decodedToken?.id;
  const userId = Number(rawUserId);
  return Number.isFinite(userId) ? userId : null;
}

function resolvePatientId(user) {
  const rawPatientId = user?.patientId ?? user?.PatientId;
  const patientId = Number(rawPatientId);
  return Number.isFinite(patientId) ? patientId : null;
}

function parseExerciseConfiguration(data) {
  const exercise = data?.exercise ?? data?.Exercise;
  const rawConfiguration = exercise?.configuration
    ?? exercise?.Configuration
    ?? data?.configuration
    ?? data?.Configuration;

  if (!rawConfiguration) {
    return null;
  }

  if (typeof rawConfiguration === 'object') {
    return rawConfiguration;
  }

  try {
    return JSON.parse(rawConfiguration);
  } catch {
    return null;
  }
}

function normalizeExercise(data, configuration) {
  const exercise = data?.exercise ?? data?.Exercise;

  if (exercise) {
    return {
      id: exercise.id ?? exercise.Id,
      name: exercise.name ?? exercise.Name,
      description: exercise.description ?? exercise.Description,
      category: exercise.category ?? exercise.Category,
      score: exercise.score ?? exercise.Score,
      type: exercise.type ?? exercise.Type ?? data?.type ?? data?.Type,
      configuration,
    };
  }

  return {
    id: data?.exerciseId ?? data?.ExerciseId,
    type: data?.type ?? data?.Type,
    configuration,
  };
}

function parseExerciseDetails(details) {
  if (typeof details !== 'string') {
    return details;
  }

  try {
    return JSON.parse(details);
  } catch {
    return details;
  }
}

function buildExerciseDetails(pending, details) {
  const answer = parseExerciseDetails(details);
  const assignedContent = answer?.assignedContent ?? null;
  const cleanAnswer = answer && typeof answer === 'object'
    ? Object.fromEntries(Object.entries(answer).filter(([key]) => key !== 'assignedContent'))
    : answer;

  return JSON.stringify({
    exercise: pending?.exercise ?? {
      id: pending?.exerciseId ?? pending?.ExerciseId,
      type: pending?.type ?? pending?.Type,
    },
    assignedContent,
    answer: cleanAnswer,
  });
}

const PARTY_SIZE = 10;

export default function usePatientExercises() {
  const [state, setState] = useState('loading');
  const [pending, setPending] = useState(null);
  const [result, setResult] = useState(null);
  const [errorMsg, setErrorMsg] = useState('');
  const [completedList, setCompletedList] = useState([]);
  const [completedPage, setCompletedPage] = useState(1);
  const [completedTotalCount, setCompletedTotalCount] = useState(0);
  const [completedLoading, setCompletedLoading] = useState(false);

  const completedTotalPages = Math.max(1, Math.ceil(completedTotalCount / PARTY_SIZE));

  const loadCompletedPage = useCallback(async (page) => {
    const token = getAuthToken();
    if (!token) return;

    setCompletedLoading(true);

    try {
      const user = getStoredAuthUser();
      let patientId = resolvePatientId(user);

      if (!patientId) {
        const userId = resolveUserIdFromToken(token);
        if (userId) {
          const patientSummary = await fetchPatientPointsByUserId(userId);
          patientId = Number(patientSummary?.patientId ?? patientSummary?.PatientId);
        }
      }

      if (!Number.isFinite(patientId)) {
        setCompletedList([]);
        setCompletedTotalCount(0);
        return;
      }

      const { items, totalCount } = await fetchCompletedExercises(patientId, token, { page, pageSize: PARTY_SIZE });
      setCompletedList(items);
      setCompletedTotalCount(totalCount);
      setCompletedPage(page);
    } catch {
      setCompletedList([]);
      setCompletedTotalCount(0);
    } finally {
      setCompletedLoading(false);
    }
  }, []);

  const load = useCallback(async () => {
    const token = getAuthToken();

    if (!token) {
      setState('error');
      setErrorMsg('No hay sesion activa.');
      return;
    }

    setState('loading');
    setErrorMsg('');
    setResult(null);

    try {
      const user = getStoredAuthUser();
      let patientId = resolvePatientId(user);

      if (!patientId) {
        const userId = resolveUserIdFromToken(token);
        if (!userId) {
          throw new Error('No se pudo identificar el paciente logueado.');
        }

        const patientSummary = await fetchPatientPointsByUserId(userId);
        patientId = Number(patientSummary?.patientId ?? patientSummary?.PatientId);
      }

      if (!Number.isFinite(patientId)) {
        setState('noExercise');
        return;
      }

      const data = await fetchPendingExercise(patientId, token);

      try {
        const { items, totalCount } = await fetchCompletedExercises(patientId, token, { page: 1, pageSize: PARTY_SIZE });
        setCompletedList(items);
        setCompletedTotalCount(totalCount);
        setCompletedPage(1);
      } catch {
        setCompletedList([]);
        setCompletedTotalCount(0);
      }

      if (!data) {
        setState('noExercise');
        return;
      }

      const configuration = parseExerciseConfiguration(data);
      const exercise = normalizeExercise(data, configuration);

      setPending({
        ...data,
        medicalHistoryId: data.medicalHistoryId ?? data.MedicalHistoryId,
        exerciseId: exercise.id,
        type: exercise.type,
        configuration,
        exercise,
      });
      setState('playing');
    } catch (error) {
      setState('error');
      setErrorMsg(error?.message || 'No se pudo cargar el ejercicio pendiente.');
    }
  }, []);

  const submit = useCallback(async (details) => {
    if (!pending) return;

    const medicalHistoryId = pending.medicalHistoryId ?? pending.MedicalHistoryId;
    if (!medicalHistoryId) {
      setState('error');
      setErrorMsg('No se pudo identificar el ejercicio pendiente.');
      return;
    }

    setState('submitting');
    setErrorMsg('');

    try {
      const response = await completeExercise(medicalHistoryId, buildExerciseDetails(pending, details), getAuthToken());
      setResult(response);
      setCompletedList(currentList => {
        const completedExercise = {
          medicalHistoryId,
          exerciseId: pending.exercise?.id ?? pending.exerciseId,
          name: pending.exercise?.name ?? 'Ejercicio',
          category: pending.exercise?.category ?? '',
          score: pending.exercise?.score ?? response?.points ?? response?.Points ?? 0,
          completedAt: new Date().toISOString(),
          type: pending.exercise?.type ?? pending.type,
        };
        const withoutDuplicate = currentList.filter(item => String(item.medicalHistoryId) !== String(medicalHistoryId));
        return [completedExercise, ...withoutDuplicate].slice(0, PARTY_SIZE);
      });
      setCompletedTotalCount(currentTotal => currentTotal + 1);
      setCompletedPage(1);
      await loadCompletedPage(1);
      setState('completed');
    } catch (error) {
      setState('error');
      setErrorMsg(error?.message || 'No se pudo completar el ejercicio.');
    }
  }, [loadCompletedPage, pending]);

  useEffect(() => {
    load();
  }, [load]);

  return {
    state,
    pending,
    result,
    errorMsg,
    completedList,
    completedPage,
    completedTotalPages,
    completedTotalCount,
    completedLoading,
    submit,
    retry: load,
    goToCompletedPage: loadCompletedPage,
  };
}
