import { useEffect, useState } from 'react';
import { apiConfig } from '../config/apiConfig';
import { getAuthToken } from '../services/authStorageService';
import { getResponseItems } from '../services/secretaryDashboardService';

const emptyPatientForm = {
  name: '',
  surname: '',
  email: '',
  password: '',
  phone: '',
  dni: '',
};

export default function useSecretaryPatients(triggerAlert) {
  const [patients, setPatients] = useState([]);
  const [searchPatientQuery, setSearchPatientQuery] = useState('');
  const [showPatientResults, setShowPatientResults] = useState(false);
  const [selectedPatient, setSelectedPatient] = useState(null);
  const [showNewPatientForm, setShowNewPatientForm] = useState(false);
  const [newPatientData, setNewPatientData] = useState(emptyPatientForm);
  const [newPatientErrors, setNewPatientErrors] = useState({});
  const [isCreatingPatient, setIsCreatingPatient] = useState(false);

  useEffect(() => {
    const token = getAuthToken();

    if (!token) {
      setTimeout(() => triggerAlert('Iniciá sesión para cargar pacientes.', 'danger'), 0);
      return;
    }

    fetch(`${apiConfig.userApiUrl}/users?role=Patient&pageSize=100`, {
      headers: {
        Authorization: `Bearer ${token}`
      }
    })
      .then(res => {
        if (!res.ok) {
          throw new Error('Error loading patients');
        }

        return res.json();
      })
      .then(data => {
        const mappedPatients = getResponseItems(data).map(patient => ({
          id: patient.patientId ?? patient.PatientId ?? patient.id,
          userId: patient.id ?? patient.Id,
          name: `${patient.name} ${patient.surname}`.trim(),
          email: patient.email,
          surname: patient.surname,
          phone: patient.phoneNumber ?? patient.PhoneNumber,
          points: patient.points ?? patient.Points
        }));

        setPatients(mappedPatients);
      })
      .catch(() => triggerAlert('No se pudieron cargar los pacientes.', 'danger'));
  }, [triggerAlert]);

  const updateNewPatientField = (fieldName, value) => {
    setNewPatientData(currentData => ({
      ...currentData,
      [fieldName]: fieldName === 'phone' || fieldName === 'dni' ? value.replace(/\D/g, '') : value
    }));
    setNewPatientErrors(currentErrors => ({
      ...currentErrors,
      [fieldName]: ''
    }));
  };

  const handlePatientSearchFocus = () => {
    if (!selectedPatient && searchPatientQuery.trim() !== '') {
      setShowPatientResults(true);
    }
  };

  const handlePatientSearchChange = (value) => {
    setSearchPatientQuery(value);
    setShowPatientResults(value.trim() !== '');
    if (selectedPatient && value !== selectedPatient.name) {
      setSelectedPatient(null);
    }
  };

  const handlePatientSelect = (patient) => {
    setSelectedPatient(patient);
    setSearchPatientQuery(patient.name);
    setShowPatientResults(false);
  };

  const searchedPatients = searchPatientQuery.trim() === '' ? [] : patients.filter((patient) => {
    const query = searchPatientQuery.toLowerCase();
    const searchableText = [
      patient.name,
      patient.surname,
      patient.email
    ].filter(Boolean).join(' ').toLowerCase();

    return searchableText.includes(query);
  });

  const validateNewPatient = () => {
    const nextErrors = {};

    if (!newPatientData.name.trim()) {
      nextErrors.name = 'Ingresá el nombre del paciente.';
    }
    if (!newPatientData.surname.trim()) {
      nextErrors.surname = 'Ingresá el apellido del paciente.';
    }
    if (!newPatientData.email.trim()) {
      nextErrors.email = 'Ingresá el email del paciente.';
    } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(newPatientData.email)) {
      nextErrors.email = 'Mail incorrecto.';
    }
    if (!newPatientData.password.trim()) {
      nextErrors.password = 'Ingresá la contraseña del paciente.';
    }
    if (!newPatientData.phone.trim()) {
      nextErrors.phone = 'Ingresá el teléfono del paciente.';
    }

    setNewPatientErrors(nextErrors);
    return Object.keys(nextErrors).length === 0;
  };

  const handleCreatePatientSubmit = async (event) => {
    event.preventDefault();

    if (!validateNewPatient()) {
      return;
    }

    try {
      setIsCreatingPatient(true);
      const token = getAuthToken();
      const response = await fetch(`${apiConfig.userApiUrl}/users/patients`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          ...(token ? { Authorization: `Bearer ${token}` } : {})
        },
        body: JSON.stringify({
          name: newPatientData.name,
          surname: newPatientData.surname,
          email: newPatientData.email,
          password: newPatientData.password,
          phoneNumber: newPatientData.phone,
          birthDate: '2000-01-01T00:00:00.000Z',
          healthInsurance: 'Sin seguro informado'
        })
      });

      if (!response.ok) {
        const errorData = await response.json().catch(() => null);
        throw new Error(errorData?.message ?? errorData?.Message ?? 'No se pudo registrar el paciente.');
      }

      const patientsResponse = await fetch(`${apiConfig.userApiUrl}/users?role=Patient&pageSize=100`, {
        headers: {
          ...(token ? { Authorization: `Bearer ${token}` } : {})
        }
      });

      if (!patientsResponse.ok) {
        throw new Error('Paciente creado, pero no se pudo actualizar la lista.');
      }

      const patientsData = await patientsResponse.json();
      const createdPatient = getResponseItems(patientsData).find(patient => (
        String(patient.email ?? '').toLowerCase() === newPatientData.email.toLowerCase()
      ));

      const created = {
        id: createdPatient?.patientId ?? createdPatient?.PatientId ?? createdPatient?.id,
        userId: createdPatient?.id ?? createdPatient?.Id,
        name: `${createdPatient?.name ?? newPatientData.name} ${createdPatient?.surname ?? newPatientData.surname}`.trim(),
        email: createdPatient?.email ?? newPatientData.email,
        surname: createdPatient?.surname ?? newPatientData.surname,
        phone: createdPatient?.phoneNumber ?? createdPatient?.PhoneNumber ?? newPatientData.phone,
        points: createdPatient?.points ?? createdPatient?.Points
      };

      setPatients(currentPatients => [...currentPatients, created]);
      setSelectedPatient(created);
      setSearchPatientQuery(created.name);
      setShowPatientResults(false);
      setNewPatientData(emptyPatientForm);
      setNewPatientErrors({});
      setShowNewPatientForm(false);
      triggerAlert('Paciente registrado correctamente.');
    } catch (error) {
      triggerAlert(error.message, 'danger');
    } finally {
      setIsCreatingPatient(false);
    }
  };

  return {
    patients,
    setPatients,
    searchPatientQuery,
    setSearchPatientQuery,
    showPatientResults,
    setShowPatientResults,
    selectedPatient,
    setSelectedPatient,
    showNewPatientForm,
    setShowNewPatientForm,
    newPatientData,
    newPatientErrors,
    isCreatingPatient,
    searchedPatients,
    updateNewPatientField,
    handlePatientSearchFocus,
    handlePatientSearchChange,
    handlePatientSelect,
    handleCreatePatientSubmit,
  };
}
