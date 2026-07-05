import { useEffect, useState } from 'react';
import {
  appointmentBaseUrl,
  appointmentDisciplineMap,
  buildAvailableTimes,
  buildMonthAvailability,
  getAuthToken,
  getDateParts,
} from '../services/secretaryDashboardService';

export default function useSecretaryAvailability({
  selectedDoctorId,
  selectedSpecialtyId,
  appointmentData,
  setAppointmentData,
  triggerAlert,
}) {
  const [availableTimes, setAvailableTimes] = useState([]);
  const [professionalAgenda, setProfessionalAgenda] = useState([]);
  const [monthAvailability, setMonthAvailability] = useState({ workingWeekdays: new Set(), days: [], byDate: {} });
  const [isLoadingAvailability, setIsLoadingAvailability] = useState(false);
  const [availabilityMonthDate, setAvailabilityMonthDate] = useState(appointmentData.date);
  const [refreshAvailabilityKey, setRefreshAvailabilityKey] = useState(0);
  const loadedMonthKey = monthAvailability.days[0]?.dateKey?.slice(0, 7) ?? '';

  useEffect(() => {
    setAvailabilityMonthDate(appointmentData.date);
  }, [appointmentData.date, selectedDoctorId, selectedSpecialtyId]);

  // Fetch agenda siempre que haya un médico seleccionado
  useEffect(() => {
    const token = getAuthToken();
    if (!token || !selectedDoctorId) {
      setProfessionalAgenda([]);
      return;
    }
    const controller = new AbortController();
    fetch(`${appointmentBaseUrl()}/professionals/${selectedDoctorId}/agenda`, {
      headers: { Authorization: `Bearer ${token}` },
      signal: controller.signal,
    })
      .then(res => res.ok ? res.json() : [])
      .then(agenda => setProfessionalAgenda(Array.isArray(agenda) ? agenda : []))
      .catch(() => {});
    return () => controller.abort();
  }, [selectedDoctorId]);

  useEffect(() => {
    const token = getAuthToken();
    const discipline = appointmentDisciplineMap[selectedSpecialtyId];
    const monthDate = availabilityMonthDate || appointmentData.date;

    if (!token || !selectedDoctorId || !discipline || !appointmentData.date || !monthDate) {
      setTimeout(() => setAvailableTimes([]), 0);
      setTimeout(() => setMonthAvailability({ workingWeekdays: new Set(), days: [], byDate: {} }), 0);
      setTimeout(() => setIsLoadingAvailability(false), 0);
      return undefined;
    }

    const timerId = setTimeout(() => {
      const headers = {
        Authorization: `Bearer ${token}`
      };

      const visibleMonthParts = getDateParts(monthDate);
      const selectedDateParts = getDateParts(appointmentData.date);
      const buildAppointmentsUrl = (dateParts) => (
        `${appointmentBaseUrl()}/appointments/discipline/${discipline}?professionalId=${selectedDoctorId}&year=${dateParts.year}&month=${dateParts.month}`
      );
      const selectedMonthIsVisible = visibleMonthParts.year === selectedDateParts.year
        && visibleMonthParts.month === selectedDateParts.month;
      const visibleMonthKey = `${visibleMonthParts.year}-${String(visibleMonthParts.month).padStart(2, '0')}`;
      const needsCalendarRefresh = loadedMonthKey !== visibleMonthKey;

      if (needsCalendarRefresh) {
        setIsLoadingAvailability(true);
      }

      Promise.all([
        fetch(`${appointmentBaseUrl()}/professionals/${selectedDoctorId}/agenda`, { headers }),
        fetch(buildAppointmentsUrl(visibleMonthParts), { headers }).catch(() => null),
        selectedMonthIsVisible
          ? Promise.resolve(null)
          : fetch(buildAppointmentsUrl(selectedDateParts), { headers }).catch(() => null)
      ])
        .then(async ([agendaResponse, visibleAppointmentsResponse, selectedAppointmentsResponse]) => {
          if (!agendaResponse.ok) {
            throw new Error('No se pudo consultar la agenda del profesional.');
          }

          const agenda = await agendaResponse.json();
          setProfessionalAgenda(Array.isArray(agenda) ? agenda : []);
          const visibleWeeks = visibleAppointmentsResponse?.ok ? await visibleAppointmentsResponse.json() : [];
          const selectedWeeks = selectedMonthIsVisible
            ? visibleWeeks
            : selectedAppointmentsResponse?.ok ? await selectedAppointmentsResponse.json() : [];
          const visibleOccupiedAppointments = visibleWeeks.flatMap(week => week.flatMap(day => day.appointments ?? day.Appointments ?? []));
          const selectedOccupiedAppointments = selectedWeeks.flatMap(week => week.flatMap(day => day.appointments ?? day.Appointments ?? []));
          const monthPlan = buildMonthAvailability(
            Array.isArray(agenda) ? agenda : [],
            visibleMonthParts.year,
            visibleMonthParts.month - 1,
            appointmentData.durationMinutes,
            visibleOccupiedAppointments,
          );
          const selectedDateInfo = monthPlan.byDate[appointmentData.date];
          const todayKey = new Date().toISOString().slice(0, 10);

          if (selectedDateInfo && !selectedDateInfo.isWorkingDay) {
            const nextWorkingDay = monthPlan.days.find(day => (
              day.isWorkingDay && day.dateKey >= todayKey
            ));

            setAvailableTimes([]);
            setMonthAvailability(monthPlan);
            setAppointmentData(current => (
              current.date === appointmentData.date
                ? { ...current, date: nextWorkingDay?.dateKey ?? current.date, startTime: '' }
                : current
            ));
            setIsLoadingAvailability(false);
            return;
          }

          const slots = buildAvailableTimes(
            Array.isArray(agenda) ? agenda : [],
            appointmentData.date,
            appointmentData.durationMinutes,
            selectedOccupiedAppointments
          );

          setAvailableTimes(slots);
          setMonthAvailability(monthPlan);
          setAppointmentData(current => ({
            ...current,
            startTime: slots.includes(current.startTime) ? current.startTime : slots[0] ?? ''
          }));
          setIsLoadingAvailability(false);
        })
        .catch(() => {
          setAvailableTimes([]);
          setProfessionalAgenda([]);
          setMonthAvailability({ workingWeekdays: new Set(), days: [], byDate: {} });
          setAppointmentData(current => ({ ...current, startTime: '' }));
          setIsLoadingAvailability(false);
          triggerAlert('No se pudo cargar la disponibilidad del profesional.', 'danger');
        });
    }, 0);

    return () => clearTimeout(timerId);
  }, [selectedDoctorId, selectedSpecialtyId, appointmentData.date, appointmentData.durationMinutes, availabilityMonthDate, loadedMonthKey, refreshAvailabilityKey, setAppointmentData, triggerAlert]);

  return {
    availableTimes,
    professionalAgenda,
    monthAvailability,
    isLoadingAvailability,
    setAvailabilityMonthDate,
    refreshAvailability: () => setRefreshAvailabilityKey(currentKey => currentKey + 1),
  };
}
