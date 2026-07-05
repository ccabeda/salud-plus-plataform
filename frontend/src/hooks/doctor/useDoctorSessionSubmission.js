import { useEffect, useRef, useState } from 'react';
import {
  getAppointmentBaseUrl,
  disciplineMapping,
  getInitialFormState,
  parseApiError,
} from '../../services/doctorDashboardService.jsx';
import { getAuthToken } from '../../services/authStorageService';
import { sessionFormFieldMap } from './helpers';

export default function useDoctorSessionSubmission({
  selectedAppointment,
  patients,
  getAppointmentDiscipline,
  triggerAlert,
  loadTodayAppointments,
  setSelectedAppointment,
  setCurrentView,
}) {
  const [formData, setFormData] = useState({});
  const [isSubmittingSession, setIsSubmittingSession] = useState(false);
  const isSubmittingSessionRef = useRef(false);

  useEffect(() => {
    queueMicrotask(() => {
      if (selectedAppointment && selectedAppointment.workflowStatus !== 'Realizado') {
        const discipline = getAppointmentDiscipline(selectedAppointment);
        setFormData(getInitialFormState(discipline));
      } else {
        setFormData({});
      }
    });
  }, [selectedAppointment, getAppointmentDiscipline]);

  const handleFieldChange = (name, value) => {
    setFormData((prev) => ({
      ...prev,
      [name]: value,
    }));
  };

  const getFileKey = (file) => `${file.name}-${file.size}-${file.lastModified}`;

  const handleFilesChange = (selectedFiles) => {
    setFormData((prev) => {
      const currentFiles = Array.isArray(prev.files) ? prev.files : [];
      const existingKeys = new Set(currentFiles.map(getFileKey));
      const nextFiles = [...currentFiles];

      selectedFiles.forEach((file) => {
        const fileKey = getFileKey(file);
        if (!existingKeys.has(fileKey)) {
          existingKeys.add(fileKey);
          nextFiles.push(file);
        }
      });

      return {
        ...prev,
        files: nextFiles,
      };
    });
  };

  const handleRemoveFile = (fileToRemove) => {
    const fileKey = getFileKey(fileToRemove);
    setFormData((prev) => ({
      ...prev,
      files: (Array.isArray(prev.files) ? prev.files : []).filter((file) => getFileKey(file) !== fileKey),
    }));
  };

  const handleLimitedNumberChange = (name, value, min, max, parser = Number) => {
    if (value === '') {
      handleFieldChange(name, '');
      return;
    }

    const parsedValue = parser(value);
    if (Number.isNaN(parsedValue)) {
      return;
    }

    handleFieldChange(name, Math.min(Math.max(parsedValue, min), max));
  };

  const validateSessionForm = (discipline) => {
    const requiredFieldsByDiscipline = {
      Kinesiology: [
        ['painScale', 'Completa la escala de dolor.'],
        ['rangeOfMotion', 'Completa el rango de movimiento.'],
        ['muscleStrength', 'Completa la fuerza muscular.'],
      ],
      SpeechTherapy: [
        ['speechIntelligibility', 'Completa la inteligibilidad del habla.'],
      ],
      Occupational: [
        ['independenceScale', 'Completa la escala de independencia.'],
      ],
      Psychology: [
        ['moodScale', 'Completa el estado de animo.'],
        ['anxietyLevel', 'Completa el nivel de ansiedad.'],
      ],
    };

    const missingField = requiredFieldsByDiscipline[discipline]?.find(([fieldName]) => (
      formData[fieldName] === ''
      || formData[fieldName] === null
      || formData[fieldName] === undefined
    ));

    if (missingField) {
      return missingField[1];
    }

    if (!formData.observations?.trim()) {
      return 'Completa las observaciones generales.';
    }

    return '';
  };

  const getSessionPatientName = (appointment) => {
    if (!appointment.patientName?.startsWith('Paciente #')) {
      return appointment.patientName;
    }

    const fallbackPatient = patients.find((patient) => (
      Number(patient.patientId ?? patient.PatientId) === Number(appointment.patientId)
      || Number(patient.id ?? patient.Id) === Number(appointment.patientId)
    ));
    return fallbackPatient
      ? `${fallbackPatient.name} ${fallbackPatient.surname ?? fallbackPatient.lastName ?? ''}`.trim()
      : appointment.patientName;
  };

  const handleSessionSubmit = async (e) => {
    e.preventDefault();
    if (isSubmittingSessionRef.current || !selectedAppointment) return;

    if (!selectedAppointment.asistence) {
      triggerAlert('No se puede registrar una metrica para un paciente ausente.', 'danger');
      return;
    }

    const discipline = getAppointmentDiscipline(selectedAppointment);
    const validationError = validateSessionForm(discipline);
    if (validationError) {
      triggerAlert(validationError, 'danger');
      return;
    }

    const appointmentId = selectedAppointment.id;
    const disciplineInfo = disciplineMapping[discipline] || { endpoint: discipline, bodyValue: discipline };
    const selectedFiles = Array.isArray(formData.files) ? formData.files : [];
    const payload = new FormData();

    Object.entries(formData).forEach(([key, value]) => {
      if (key === 'files' || value === undefined || value === null) {
        return;
      }

      const formKey = sessionFormFieldMap[key];
      if (formKey) {
        payload.append(formKey, String(value));
      }
    });

    selectedFiles.forEach((file) => {
      payload.append('Files', file);
    });

    const token = getAuthToken();
    const headers = token ? { Authorization: `Bearer ${token}` } : {};

    try {
      isSubmittingSessionRef.current = true;
      setIsSubmittingSession(true);

      const sessionResponse = await fetch(`${getAppointmentBaseUrl()}/appointments/${appointmentId}/sessions/${disciplineInfo.endpoint}`, {
        method: 'POST',
        headers,
        body: payload,
      });

      if (!sessionResponse.ok) {
        const errorData = await parseApiError(sessionResponse);
        throw new Error(errorData);
      }

      await sessionResponse.json();
      triggerAlert(`Sesion medica registrada con exito para ${getSessionPatientName(selectedAppointment)}`, 'success');

      setFormData((prev) => ({ ...prev, files: [] }));
      setSelectedAppointment(null);
      setCurrentView('dashboard');
      await loadTodayAppointments({ silent: true });
    } catch (error) {
      triggerAlert(error.message, 'danger');
    } finally {
      isSubmittingSessionRef.current = false;
      setIsSubmittingSession(false);
    }
  };

  return {
    formData,
    isSubmittingSession,
    handleFieldChange,
    handleFilesChange,
    handleRemoveFile,
    handleLimitedNumberChange,
    handleSessionSubmit,
  };
}
