import { useCallback, useEffect, useState } from 'react';
import {
  disciplineLabels,
  evolutionLabels,
  fallbackSpecialties,
  getAuthHeaders,
  getDisciplineBySpecialty,
  getDisciplineFromSpecialtyName,
  getResponseItems,
  getStoredUser,
  renderReadOnlyMetrics,
  sessionResultLabels,
  userBaseUrl,
} from '../services/doctorDashboardService.jsx';
import { clearAuthSession } from '../services/authStorageService';
import { deleteCurrentUserAccount } from '../services/accountService';
import useDoctorCalendar from './doctor/useDoctorCalendar';
import useDoctorMetrics from './doctor/useDoctorMetrics';
import useDoctorSessionSubmission from './doctor/useDoctorSessionSubmission';
import useDoctorTodayAppointments from './doctor/useDoctorTodayAppointments';

export default function useDoctorDashboard() {
  const [currentView, setCurrentView] = useState('dashboard');
  const [user, setUser] = useState(getStoredUser);
  const [professionalData, setProfessionalData] = useState(null);
  const [patients, setPatients] = useState([]);
  const [specialtiesList, setSpecialtiesList] = useState([]);
  const [selectedAppointment, setSelectedAppointment] = useState(null);
  const [searchPatientQuery, setSearchPatientQuery] = useState('');
  const [, setSelectedPatient] = useState(null);
  const [alert, setAlert] = useState(null);
  const [isDeletingOwnAccount, setIsDeletingOwnAccount] = useState(false);

  const triggerAlert = useCallback((message, type = 'success') => {
    setAlert({ message, type });
    window.setTimeout(() => setAlert(null), 5000);
  }, []);

  const getAppointmentDiscipline = useCallback((appointment) => (
    getDisciplineFromSpecialtyName(appointment?.specialtyName)
    || getDisciplineBySpecialty(appointment?.specialtyId, specialtiesList)
  ), [specialtiesList]);

  useEffect(() => {
    const headers = getAuthHeaders();

    fetch(`${userBaseUrl}/api/v1/users?role=Patient&pageSize=100`, { headers })
      .then((response) => response.json())
      .then((data) => setPatients(getResponseItems(data)))
      .catch(() => {
        setPatients([]);
      });

    fetch(`${userBaseUrl}/api/v1/specialities`, { headers })
      .then((response) => response.json())
      .then((data) => setSpecialtiesList(getResponseItems(data)))
      .catch(() => {
        setSpecialtiesList(fallbackSpecialties);
      });
  }, []);

  const {
    dailyAppointments,
    loadingAppointments,
    sessionLogs,
    loadTodayAppointments,
  } = useDoctorTodayAppointments({
    professionalData,
    setProfessionalData,
    specialtiesList,
    patients,
    currentView,
    triggerAlert,
  });

  const {
    doctorCalendarDate,
    setDoctorCalendarDate,
    doctorCalendarAppointments,
    doctorCalendarAgenda,
    loadingDoctorCalendar,
    doctorCalendarError,
    handleDoctorCalendarMonthChange,
    handleCreateCalendarBlock,
    isCreatingCalendarBlock,
  } = useDoctorCalendar({
    professionalData,
    user,
    specialtiesList,
    patients,
  });

  const {
    metricsHistory,
    loadingMetrics,
    completedSessionDetails,
    loadingCompletedSessionDetails,
    handleViewCompletedSessionDetails,
    handleCloseCompletedSessionDetails,
  } = useDoctorMetrics({
    currentView,
    selectedAppointment,
    professionalData,
    user,
    sessionLogs,
    getAppointmentDiscipline,
    triggerAlert,
  });

  const {
    formData,
    isSubmittingSession,
    handleFieldChange,
    handleFilesChange,
    handleRemoveFile,
    handleLimitedNumberChange,
    handleSessionSubmit,
  } = useDoctorSessionSubmission({
    selectedAppointment,
    patients,
    getAppointmentDiscipline,
    triggerAlert,
    loadTodayAppointments,
    setSelectedAppointment,
    setCurrentView,
  });

  const handleLogout = () => {
    clearAuthSession();
    window.location.href = '/login';
  };

  const handleDeleteOwnAccount = async () => {
    try {
      setIsDeletingOwnAccount(true);
      await deleteCurrentUserAccount();
    } catch (error) {
      triggerAlert(error.message, 'danger');
      setIsDeletingOwnAccount(false);
    }
  };

  const userName = user ? `Dr. ${user.name} ${user.surname || ''}`.trim() : 'Dr. Profesional';
  const discipline = selectedAppointment
    ? getAppointmentDiscipline(selectedAppointment)
    : getDisciplineBySpecialty(user?.specialityId ?? user?.specialtyId, specialtiesList);

  const handleSidebarNavigation = (view) => {
    setCurrentView(view === 'patients' ? 'profile' : view);
  };

  return {
    currentView,
    setCurrentView,
    user,
    setUser,
    professionalData,
    patients,
    dailyAppointments,
    loadingAppointments,
    specialtiesList,
    selectedAppointment,
    setSelectedAppointment,
    formData,
    sessionLogs,
    completedSessionDetails,
    loadingCompletedSessionDetails,
    metricsHistory,
    loadingMetrics,
    isSubmittingSession,
    doctorCalendarDate,
    setDoctorCalendarDate,
    handleDoctorCalendarMonthChange,
    doctorCalendarAppointments,
    doctorCalendarAgenda,
    loadingDoctorCalendar,
    doctorCalendarError,
    handleCreateCalendarBlock,
    isCreatingCalendarBlock,
    searchPatientQuery,
    setSearchPatientQuery,
    setSelectedPatient,
    alert,
    setAlert,
    isDeletingOwnAccount,
    handleLogout,
    handleDeleteOwnAccount,
    handleViewCompletedSessionDetails,
    handleCloseCompletedSessionDetails,
    handleFieldChange,
    handleFilesChange,
    handleRemoveFile,
    handleLimitedNumberChange,
    handleSessionSubmit,
    userName,
    discipline,
    handleSidebarNavigation,
    getDisciplineBySpecialty,
    renderReadOnlyMetrics,
    sessionResultLabels,
    evolutionLabels,
    disciplineLabels,
  };
}
