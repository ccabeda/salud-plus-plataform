import { useState, useEffect, useMemo } from 'react';
import { getAuthToken, getStoredAuthUser, clearAuthSession } from '../services/authStorageService';
import { fetchPatientPointsByUserId, fetchProfessionalsByIds } from '../services/accountService';
import { fetchActiveAppointmentsByPatient } from '../services/appointmentService';
import { fetchPendingExercise } from '../services/exerciseService';
import { decodeToken } from '../utils/auth';
import { getDateKey, formatDateLabel, formatTimeLabel } from '../utils/shared';

function getStoredUser() {
  return getStoredAuthUser();
}

function resolvePatientId(user) {
  const rawPatientId = user?.patientId ?? user?.PatientId;
  const patientId = Number(rawPatientId);
  return Number.isFinite(patientId) ? patientId : null;
}

function resolveUserIdFromToken(token) {
  const decodedToken = decodeToken(token);
  const idClaim = 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier';
  const rawUserId = decodedToken?.[idClaim] ?? decodedToken?.nameid ?? decodedToken?.sub ?? decodedToken?.id;
  const userId = Number(rawUserId);
  return Number.isFinite(userId) ? userId : null;
}

function normalizePatientLevel(level) {
  const normalizedLevel = String(level ?? '').trim().toLowerCase();

  if (normalizedLevel === 'bronce' || normalizedLevel === 'bronze') return 'Bronce';
  if (normalizedLevel === 'plata' || normalizedLevel === 'silver') return 'Plata';
  if (normalizedLevel === 'oro' || normalizedLevel === 'gold') return 'Oro';
  if (normalizedLevel === 'platino' || normalizedLevel === 'platinum') return 'Platino';
  return 'Bronce';
}

function getPatientLevelPresentation(level, points) {
  const normalizedLevel = normalizePatientLevel(level);
  const configByLevel = {
    Bronce: {
      badgeColor: 'text-white',
      badgeStyle: { backgroundColor: '#8b5e3c' },
      benefit: 'Sin beneficios extra',
      borderRankColor: 'border-secondary',
      borderStyle: { borderLeftColor: '#8b5e3c' },
      progressBarClassName: '',
      progressBarStyle: { backgroundColor: '#b45309' },
      maxPoints: 100,
      minPoints: 0,
    },
    Plata: {
      badgeColor: 'text-dark border border-secondary-subtle',
      badgeStyle: { backgroundColor: '#e5e7eb' },
      benefit: '5% de descuento en proxima sesion',
      borderRankColor: 'border-secondary',
      borderStyle: { borderLeftColor: '#9ca3af' },
      progressBarClassName: '',
      progressBarStyle: { backgroundColor: '#9ca3af' },
      maxPoints: 300,
      minPoints: 101,
    },
    Oro: {
      badgeColor: 'text-dark',
      badgeStyle: { backgroundColor: '#facc15' },
      benefit: '10% de descuento + 1 sesion gratis cada 10',
      borderRankColor: 'border-warning',
      borderStyle: { borderLeftColor: '#eab308' },
      progressBarClassName: '',
      progressBarStyle: { backgroundColor: '#facc15' },
      maxPoints: 600,
      minPoints: 301,
    },
    Platino: {
      badgeColor: 'text-dark border border-secondary',
      badgeStyle: { background: 'linear-gradient(135deg, #f8fafc 0%, #dbe4f0 100%)' },
      benefit: '12% de descuento + prioridad en re-agenda',
      borderRankColor: 'border-secondary-subtle',
      borderStyle: { borderLeftColor: '#cbd5e1' },
      progressBarClassName: '',
      progressBarStyle: { backgroundColor: '#cbd5e1' },
      minPoints: 601,
      maxPoints: 0,
    },
    'Sin nivel': {
      badgeColor: 'bg-secondary-subtle text-secondary border border-secondary-subtle',
      badgeStyle: undefined,
      benefit: 'Beneficio a confirmar',
      borderRankColor: 'border-secondary-subtle',
      borderStyle: { borderLeftColor: '#cbd5e1' },
      progressBarClassName: 'bg-secondary',
      progressBarStyle: undefined,
      maxPoints: 0,
      minPoints: 0,
    },
  };

  const config = configByLevel[normalizedLevel] ?? configByLevel['Sin nivel'];
  const safePoints = Number.isFinite(points) ? points : 0;

  if (normalizedLevel === 'Sin nivel') {
    return {
      level: normalizedLevel,
      badgeColor: config.badgeColor,
      badgeStyle: config.badgeStyle,
      benefit: config.benefit,
      borderRankColor: config.borderRankColor,
      borderStyle: config.borderStyle,
      progressBarClassName: config.progressBarClassName,
      progressBarStyle: config.progressBarStyle,
      maxPoints: 0,
      progressMin: 0,
      progressPercentage: 0,
    };
  }

  if (config.maxPoints <= 0) {
    return {
      level: normalizedLevel,
      badgeColor: config.badgeColor,
      badgeStyle: config.badgeStyle,
      benefit: config.benefit,
      borderRankColor: config.borderRankColor,
      borderStyle: config.borderStyle,
      progressBarClassName: config.progressBarClassName,
      progressBarStyle: config.progressBarStyle,
      maxPoints: 0,
      progressMin: config.minPoints,
      progressPercentage: 100,
    };
  }

  const pointsInsideLevel = safePoints - config.minPoints;
  const totalLevelPoints = Math.max(config.maxPoints - config.minPoints, 1);
  const progressPercentage = Math.min(Math.max((pointsInsideLevel / totalLevelPoints) * 100, 0), 100);

  return {
    level: normalizedLevel,
    badgeColor: config.badgeColor,
    badgeStyle: config.badgeStyle,
    benefit: config.benefit,
    borderRankColor: config.borderRankColor,
    borderStyle: config.borderStyle,
    progressBarClassName: config.progressBarClassName,
    progressBarStyle: config.progressBarStyle,
    maxPoints: config.maxPoints,
    progressMin: config.minPoints,
    progressPercentage,
  };
}

function normalizePatientPointsSummary(summary) {
  const points = Number(summary?.points ?? summary?.Points);

  return {
    userId: Number(summary?.userId ?? summary?.UserId) || null,
    patientId: Number(summary?.patientId ?? summary?.PatientId) || null,
    points: Number.isFinite(points) ? points : 0,
    level: normalizePatientLevel(summary?.level ?? summary?.Level),
  };
}

function getProfessionalName(appointment) {
  const professional = appointment.professional ?? appointment.Professional;

  if (typeof professional === 'string' && professional.trim()) {
    return professional.trim();
  }

  if (professional && typeof professional === 'object') {
    const fullName = professional.fullName ?? professional.FullName;

    if (typeof fullName === 'string' && fullName.trim()) {
      return fullName.trim();
    }

    const professionalName = `${professional.name ?? professional.Name ?? ''} ${professional.surname ?? professional.Surname ?? ''}`.trim();

    if (professionalName) {
      return professionalName;
    }
  }

  const fallbackName = `${appointment.professionalName ?? appointment.ProfessionalName ?? ''} ${appointment.professionalSurname ?? appointment.ProfessionalSurname ?? ''}`.trim();

  return fallbackName || 'Profesional asignado';
}

function getSpecialtyName(appointment) {
  const specialty = appointment.specialtyName
    ?? appointment.specialityName
    ?? appointment.SpecialtyName
    ?? appointment.SpecialityName
    ?? appointment.disciplineName
    ?? appointment.DisciplineName
    ?? appointment.specialty
    ?? appointment.Specialty;

  if (typeof specialty === 'string' && specialty.trim()) {
    return specialty.trim();
  }

  if (specialty && typeof specialty === 'object') {
    return specialty.name ?? specialty.Name ?? 'Especialidad a confirmar';
  }

  return 'Especialidad a confirmar';
}

function getStatusLabel(appointment) {
  const rawStatus = appointment.status ?? appointment.Status ?? appointment.appointmentStatus ?? appointment.AppointmentStatus;

  if (typeof rawStatus === 'string' && rawStatus.trim()) {
    return rawStatus.trim();
  }

  return 'Confirmado';
}

function hasAttendedAppointment(appointment) {
  if (appointment.asistence === true) {
    return true;
  }

  const statusLabel = String(appointment.statusLabel ?? '').trim().toLowerCase();
  return statusLabel === 'presente' || statusLabel === 'realizado';
}

function normalizeUpcomingAppointment(appointment, index) {
  const startAt = appointment.startAt ?? appointment.StartAt;
  const endAt = appointment.endAt ?? appointment.EndAt;
  const parsedStartAt = startAt ? new Date(startAt) : null;
  const parsedEndAt = endAt ? new Date(endAt) : null;
  const rawAttendance = appointment.asistence ?? appointment.Asistence;

  return {
    id: appointment.id ?? appointment.Id ?? appointment.appointmentId ?? appointment.AppointmentId ?? `patient-appointment-${index}`,
    professionalName: getProfessionalName(appointment),
    specialtyName: getSpecialtyName(appointment),
    startAt,
    endAt,
    parsedStartAt,
    parsedEndAt,
    dateKey: parsedStartAt ? getDateKey(parsedStartAt) : '',
    dateLabel: startAt ? formatDateLabel(startAt) : 'Fecha no disponible',
    timeLabel: startAt ? formatTimeLabel(startAt) : 'Sin horario',
    endTimeLabel: endAt ? formatTimeLabel(endAt) : '',
    statusLabel: getStatusLabel(appointment),
    asistence: Boolean(rawAttendance),
  };
}

async function enrichAppointmentsWithProfessionals(appointments) {
  const professionalIds = [...new Set(
    appointments
      .map((appointment) => Number(appointment.professionalId ?? appointment.ProfessionalId))
      .filter(Number.isFinite)
  )];

  let professionalsById = {};

  if (professionalIds.length > 0) {
    try {
      const response = await fetchProfessionalsByIds(professionalIds);
      const professionals = Array.isArray(response) ? response : (response?.data ?? response?.Data ?? []);
      professionalsById = Object.fromEntries(
        professionals.map((professional) => [
          Number(professional.professionalId ?? professional.ProfessionalId ?? professional.id ?? professional.Id),
          professional,
        ])
      );
    } catch {
      professionalsById = {};
    }
  }

  return appointments.map((appointment) => {
    const professionalId = Number(appointment.professionalId ?? appointment.ProfessionalId);
    const professional = professionalsById[professionalId];

    if (!professional) {
      return appointment;
    }

    return {
      ...appointment,
      professional,
      professionalName: (
        professional.fullName
        ?? professional.FullName
        ?? `${professional.name ?? professional.Name ?? ''} ${professional.surname ?? professional.Surname ?? ''}`.trim()
      ),
      specialtyName: professional.specialityName
        ?? professional.SpecialityName
        ?? professional.specialtyName
        ?? professional.SpecialtyName
        ?? professional.disciplineName
        ?? professional.DisciplineName,
    };
  });
}

export default function usePatientDashboard() {
  const [currentView, setCurrentView] = useState('dashboard');
  const [user, setUser] = useState(getStoredUser);
  const [alert, setAlert] = useState(null);
  const [patientPointsSummary, setPatientPointsSummary] = useState(null);
  const [loadingPatientPoints, setLoadingPatientPoints] = useState(false);
  const [patientPointsError, setPatientPointsError] = useState('');
  const [patientAppointments, setPatientAppointments] = useState([]);
  const [attendedAppointmentsCount, setAttendedAppointmentsCount] = useState(0);
  const [loadingUpcomingAppointments, setLoadingUpcomingAppointments] = useState(false);
  const [upcomingAppointmentsError, setUpcomingAppointmentsError] = useState('');
  const [calendarDate, setCalendarDate] = useState(new Date());
  const [hasPendingExercise, setHasPendingExercise] = useState(false);

  const storedPatientId = useMemo(() => resolvePatientId(user), [user]);

  useEffect(() => {
    const token = getAuthToken();
    const tokenUserId = resolveUserIdFromToken(token);

    if (!token) {
      setPatientPointsSummary(null);
      setLoadingPatientPoints(false);
      setPatientPointsError('No hay sesion activa para cargar tu nivel.');
      return;
    }

    if (!tokenUserId) {
      setPatientPointsSummary(null);
      setLoadingPatientPoints(false);
      setPatientPointsError('No se pudo identificar el usuario logueado.');
      return;
    }

    let isMounted = true;

    setLoadingPatientPoints(true);
    setPatientPointsError('');

    fetchPatientPointsByUserId(tokenUserId)
      .then((data) => {
        if (!isMounted) {
          return;
        }

        setPatientPointsSummary(normalizePatientPointsSummary(data));
      })
      .catch((error) => {
        if (!isMounted) {
          return;
        }

        setPatientPointsSummary(null);
        setPatientPointsError(error.message || 'No se pudieron cargar tus puntos.');
      })
      .finally(() => {
        if (isMounted) {
          setLoadingPatientPoints(false);
        }
      });

    return () => {
      isMounted = false;
    };
  }, []);

  useEffect(() => {
    const token = getAuthToken();
    const tokenUserId = resolveUserIdFromToken(token);

    if (!token) {
      setPatientAppointments([]);
      setAttendedAppointmentsCount(0);
      setLoadingUpcomingAppointments(false);
      setUpcomingAppointmentsError('No hay sesion activa para cargar tus turnos.');
      return;
    }

    let isMounted = true;

    setLoadingUpcomingAppointments(true);
    setUpcomingAppointmentsError('');

    Promise.resolve(
      storedPatientId
        ? { PatientId: storedPatientId }
        : tokenUserId
          ? fetchPatientPointsByUserId(tokenUserId)
          : Promise.reject(new Error('No se pudo identificar el paciente logueado.'))
    )
      .then((patientData) => {
        if (!isMounted) {
          return null;
        }

        const resolvedPatientId = Number(patientData?.patientId ?? patientData?.PatientId);

        if (!Number.isFinite(resolvedPatientId)) {
          throw new Error('No se pudo identificar el paciente logueado.');
        }

        return fetchActiveAppointmentsByPatient(resolvedPatientId, token);
      })
      .then(async (data) => {
        if (!isMounted || !data) {
          return;
        }

        const enrichedAppointments = await enrichAppointmentsWithProfessionals(Array.isArray(data) ? data : []);

        if (!isMounted) {
          return;
        }

        const now = new Date();
        const normalizedAppointments = enrichedAppointments
          .map(normalizeUpcomingAppointment)
        ;
        const attendedAppointments = normalizedAppointments.filter(hasAttendedAppointment);
        const futureAppointments = normalizedAppointments
          .filter((appointment) => appointment.parsedStartAt && appointment.parsedStartAt.getTime() > now.getTime())
          .sort((first, second) => first.parsedStartAt.getTime() - second.parsedStartAt.getTime());

        setAttendedAppointmentsCount(attendedAppointments.length);
        setPatientAppointments(futureAppointments);
      })
      .catch((error) => {
        if (!isMounted) {
          return;
        }

        setPatientAppointments([]);
        setAttendedAppointmentsCount(0);
        setUpcomingAppointmentsError(error.message || 'No se pudieron cargar tus proximos turnos.');
      })
      .finally(() => {
        if (isMounted) {
          setLoadingUpcomingAppointments(false);
        }
      });

    return () => {
      isMounted = false;
    };
  }, [storedPatientId]);

  useEffect(() => {
    const token = getAuthToken();

    if (!token) {
      setHasPendingExercise(false);
      return;
    }

    let isMounted = true;

    const loadPendingExerciseStatus = async () => {
      try {
        let patientId = storedPatientId;

        if (!patientId) {
          const tokenUserId = resolveUserIdFromToken(token);
          if (!tokenUserId) {
            throw new Error('No se pudo identificar el paciente logueado.');
          }

          const patientSummary = await fetchPatientPointsByUserId(tokenUserId);
          patientId = Number(patientSummary?.patientId ?? patientSummary?.PatientId);
        }

        if (!Number.isFinite(patientId)) {
          throw new Error('No se pudo identificar el paciente logueado.');
        }

        const pendingExercise = await fetchPendingExercise(patientId, token);

        if (isMounted) {
          setHasPendingExercise(Boolean(pendingExercise));
        }
      } catch {
        if (isMounted) {
          setHasPendingExercise(false);
        }
      }
    };

    loadPendingExerciseStatus();

    return () => {
      isMounted = false;
    };
  }, [storedPatientId]);

  const nextAppointment = useMemo(() => patientAppointments[0] ?? null, [patientAppointments]);
  const patientPointsValue = patientPointsSummary?.points ?? 0;
  const patientLevelPresentation = useMemo(
    () => getPatientLevelPresentation(patientPointsSummary?.level, patientPointsValue),
    [patientPointsSummary?.level, patientPointsValue]
  );

  const currentMonthAppointments = useMemo(() => patientAppointments.filter((appointment) => {
    if (!appointment.parsedStartAt) {
      return false;
    }

    return (
      appointment.parsedStartAt.getFullYear() === calendarDate.getFullYear()
      && appointment.parsedStartAt.getMonth() === calendarDate.getMonth()
    );
  }), [calendarDate, patientAppointments]);

  const handleNavigation = (viewId) => {
    setCurrentView(viewId === 'patients' ? 'profile' : viewId);
  };

  const handleLogout = () => {
    clearAuthSession();
    window.location.href = '/login';
  };

  const userName = user?.name ?? 'usuario';

  const handleCalendarDateChange = (date) => {
    setCalendarDate(date);
  };

  const handleCalendarMonthChange = (date) => {
    setCalendarDate(new Date(date.getFullYear(), date.getMonth(), 1));
  };

  return {
    currentView,
    setCurrentView,
    user,
    setUser,
    alert,
    setAlert,
    patientPointsSummary,
    loadingPatientPoints,
    patientPointsError,
    patientAppointments,
    attendedAppointmentsCount,
    loadingUpcomingAppointments,
    upcomingAppointmentsError,
    calendarDate,
    nextAppointment,
    patientPointsValue,
    patientLevelPresentation,
    currentMonthAppointments,
    hasPendingExercise,
    setHasPendingExercise,
    userName,
    handleNavigation,
    handleLogout,
    handleCalendarDateChange,
    handleCalendarMonthChange,
  };
}
