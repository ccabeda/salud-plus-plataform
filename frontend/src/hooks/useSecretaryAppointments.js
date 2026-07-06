import { useCallback, useEffect, useState } from 'react';
import {
  cancelAppointment,
  markAppointmentAttendance,
  rescheduleAppointment,
} from '../services/appointmentService';
import { fetchAppointmentsForMonth, getAuthToken } from '../services/secretaryDashboardService';

export default function useSecretaryAppointments(specialtiesList, triggerAlert) {
  const currentDate = new Date();
  const [appointments, setAppointments] = useState([]);
  const [selectedMonthIndex, setSelectedMonthIndex] = useState(currentDate.getMonth());
  const [selectedYear, setSelectedYear] = useState(currentDate.getFullYear());
  const [appointmentFilters, setAppointmentFilters] = useState({
    mode: 'all',
    professionalId: '',
    patientId: '',
    day: '',
    hour: '',
    minute: '00',
  });
  const [appliedAppointmentFilters, setAppliedAppointmentFilters] = useState({
    mode: 'all',
    professionalId: '',
    patientId: '',
    day: '',
    hour: '',
    minute: '00',
  });
  const [filterNotice, setFilterNotice] = useState(null);

  const buildTimeRangeFilter = useCallback((filters) => {
    if (filters.day === '' || filters.hour === '' || filters.minute === '') {
      return null;
    }

    const day = Number(filters.day);
    const hour = Number(filters.hour);
    const minute = Number(filters.minute);
    const lastDayOfMonth = new Date(selectedYear, selectedMonthIndex + 1, 0).getDate();

    if (!Number.isInteger(day) || day < 1 || day > lastDayOfMonth) {
      return null;
    }

    if (!Number.isInteger(hour) || hour < 0 || hour > 23) {
      return null;
    }

    if (![0, 30].includes(minute)) {
      return null;
    }

    const startDate = new Date(selectedYear, selectedMonthIndex, day, hour, minute, 0, 0);
    const endDate = new Date(startDate);
    endDate.setMinutes(endDate.getMinutes() + 30);

    return {
      startAt: startDate.toISOString(),
      endAt: endDate.toISOString(),
    };
  }, [selectedMonthIndex, selectedYear]);

  const buildAppointmentQueryFilters = useCallback((filters = appliedAppointmentFilters) => {
    switch (filters.mode) {
      case 'professional':
        return filters.professionalId
          ? { professionalId: filters.professionalId }
          : null;
      case 'patient':
        return filters.patientId
          ? { patientId: filters.patientId }
          : null;
      case 'time': {
        return buildTimeRangeFilter(filters);
      }
      default:
        return {};
    }
  }, [appliedAppointmentFilters, buildTimeRangeFilter]);

  const handleMonthPrev = () => {
    if (selectedMonthIndex === 0) {
      setSelectedMonthIndex(11);
      setSelectedYear(prev => prev - 1);
    } else {
      setSelectedMonthIndex(prev => prev - 1);
    }
  };

  const handleMonthNext = () => {
    if (selectedMonthIndex === 11) {
      setSelectedMonthIndex(0);
      setSelectedYear(prev => prev + 1);
    } else {
      setSelectedMonthIndex(prev => prev + 1);
    }
  };

  const handleFilterModeChange = (mode) => {
    setAppointmentFilters(prev => ({
      mode,
      professionalId: mode === 'professional' ? prev.professionalId : '',
      patientId: mode === 'patient' ? prev.patientId : '',
      day: mode === 'time' ? prev.day : '',
      hour: mode === 'time' ? prev.hour : '',
      minute: mode === 'time' ? prev.minute : '00',
    }));
    setFilterNotice(null);
  };

  const handleFilterFieldChange = (field, value) => {
    setAppointmentFilters(prev => ({
      ...prev,
      [field]: value,
    }));
    setFilterNotice(null);
  };

  const handleApplyFilters = () => {
    if (appointmentFilters.mode === 'professional' && !appointmentFilters.professionalId) {
      setFilterNotice({ type: 'warning', message: 'Elegí un profesional para aplicar el filtro.' });
      return;
    }

    if (appointmentFilters.mode === 'patient' && !appointmentFilters.patientId) {
      setFilterNotice({ type: 'warning', message: 'Elegí un paciente para aplicar el filtro.' });
      return;
    }

    if (appointmentFilters.mode === 'time') {
      const rangeFilters = buildTimeRangeFilter(appointmentFilters);

      if (!rangeFilters) {
        setFilterNotice({ type: 'warning', message: 'Completá día, hora y minutos válidos para aplicar el filtro horario.' });
        return;
      }
    }

    setAppliedAppointmentFilters({ ...appointmentFilters });
    setFilterNotice({ type: 'success', message: 'Filtros aplicados.' });
  };

  const handleClearFilters = () => {
    const initialFilters = {
      mode: 'all',
      professionalId: '',
      patientId: '',
      day: '',
      hour: '',
      minute: '00',
    };

    setAppointmentFilters({ ...initialFilters });
    setAppliedAppointmentFilters({ ...initialFilters });
    setFilterNotice(null);
  };

  const loadAppointments = async () => {
    const token = getAuthToken();
    const queryFilters = buildAppointmentQueryFilters(appliedAppointmentFilters);

    if (!token || specialtiesList.length === 0) {
      setAppointments([]);
      return;
    }

    if (queryFilters === null) {
      setAppointments([]);
      return;
    }

    const realAppointments = await fetchAppointmentsForMonth(
      specialtiesList,
      selectedYear,
      selectedMonthIndex,
      token,
      queryFilters,
    );
    setAppointments(realAppointments);
  };

  const [isProcessingAppointment, setIsProcessingAppointment] = useState(false);

  const handleMarkAttendance = async (appointmentId) => {
    const token = getAuthToken();

    if (!token) {
      throw new Error('No se encontró una sesión válida para marcar la asistencia.');
    }

    await markAppointmentAttendance(appointmentId, token);
    setAppointments(prev => prev.map(appointment => (
      appointment.id === appointmentId
        ? { ...appointment, asistence: true, hasAttendanceData: true, status: 'Presente' }
        : appointment
    )));
  };

  const handleCancelAppointment = useCallback(async (appointmentId) => {
    const token = getAuthToken();
    if (!token) throw new Error('No hay sesión activa.');

    setIsProcessingAppointment(true);
    try {
      await cancelAppointment(appointmentId, token);
      setAppointments(prev => prev.filter(a => a.id !== appointmentId));
      triggerAlert('Turno cancelado correctamente.');
    } finally {
      setIsProcessingAppointment(false);
    }
  }, [triggerAlert]);

  const handleRescheduleAppointment = useCallback(async (appointmentId, startAt, endAt) => {
    const token = getAuthToken();
    if (!token) throw new Error('No hay sesión activa.');

    setIsProcessingAppointment(true);
    try {
      await rescheduleAppointment(appointmentId, { startAt, endAt }, token);
      setAppointments(prev => prev.map(a =>
        a.id === appointmentId
          ? { ...a, startAt, endAt, status: 'Reagendado' }
          : a
      ));
      triggerAlert('Turno reagendado correctamente.');
    } finally {
      setIsProcessingAppointment(false);
    }
  }, [triggerAlert]);

  useEffect(() => {
    const token = getAuthToken();
    const queryFilters = buildAppointmentQueryFilters(appliedAppointmentFilters);

    if (!token || specialtiesList.length === 0) {
      setTimeout(() => setAppointments([]), 0);
      return undefined;
    }

    const timerId = setTimeout(() => {
      fetchAppointmentsForMonth(
        specialtiesList,
        selectedYear,
        selectedMonthIndex,
        token,
        queryFilters,
      )
        .then(setAppointments)
        .catch(() => triggerAlert('No se pudieron cargar los turnos reales.', 'danger'));
    }, 0);

    return () => clearTimeout(timerId);
  }, [specialtiesList, selectedMonthIndex, selectedYear, appliedAppointmentFilters, buildAppointmentQueryFilters, triggerAlert]);

  return {
    appointments,
    selectedMonthIndex,
    selectedYear,
    appointmentFilters,
    appliedAppointmentFilters,
    handleFilterModeChange,
    handleFilterFieldChange,
    handleApplyFilters,
    handleClearFilters,
    filterNotice,
    handleMonthPrev,
    handleMonthNext,
    loadAppointments,
    handleMarkAttendance,
    handleCancelAppointment,
    handleRescheduleAppointment,
    isProcessingAppointment,
  };
}
