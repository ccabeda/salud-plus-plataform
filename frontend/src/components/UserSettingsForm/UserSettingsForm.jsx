import { useState } from 'react';
import { getAuthToken } from '../../utils/auth';
import { apiConfig } from '../../config/apiConfig';
import './UserSettingsForm.css';

const USER_API_URL = `${apiConfig.userApiUrl}/users/me`;

function getStoredUserLocation() {
  if (localStorage.getItem('authUser')) {
    return localStorage;
  }

  return sessionStorage;
}

function getErrorMessage(error) {
  if (error instanceof Error && error.message) {
    return error.message;
  }

  return 'No se pudo guardar la configuración.';
}

export default function UserSettingsForm({ user, accountLabel = 'usuario', onUserUpdated }) {
  const [formData, setFormData] = useState({
    name: user?.name ?? '',
    surname: user?.surname ?? '',
    phoneNumber: user?.phoneNumber ?? '',
  });
  const [status, setStatus] = useState({
    isSaving: false,
    message: '',
    type: '',
  });

  const handleChange = (event) => {
    const { name, value } = event.target;
    setFormData((currentData) => ({
      ...currentData,
      [name]: value,
    }));
    setStatus((currentStatus) => ({
      ...currentStatus,
      message: '',
      type: '',
    }));
  };

  const handleSubmit = async (event) => {
    event.preventDefault();

    if (!formData.name.trim() || !formData.surname.trim()) {
      setStatus({
        isSaving: false,
        message: 'Nombre y apellido son obligatorios.',
        type: 'warning',
      });
      return;
    }

    const token = getAuthToken();
    if (!token) {
      setStatus({
        isSaving: false,
        message: 'No tenes una sesión activa.',
        type: 'danger',
      });
      return;
    }

    setStatus({
      isSaving: true,
      message: '',
      type: '',
    });

    try {
      const response = await fetch(USER_API_URL, {
        method: 'PUT',
        headers: {
          Authorization: `Bearer ${token}`,
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          name: formData.name.trim(),
          surname: formData.surname.trim(),
          phoneNumber: formData.phoneNumber.trim() || null,
        }),
      });

      const data = await response.json().catch(() => null);
      if (!response.ok) {
        throw new Error(data?.message ?? 'No se pudo guardar la configuración.');
      }

      const updatedUser = {
        ...user,
        ...data,
        name: data?.name ?? formData.name.trim(),
        surname: data?.surname ?? formData.surname.trim(),
        phoneNumber: data?.phoneNumber ?? formData.phoneNumber.trim(),
      };
      const storage = getStoredUserLocation();
      storage.setItem('authUser', JSON.stringify(updatedUser));
      onUserUpdated?.(updatedUser);

      setStatus({
        isSaving: false,
        message: 'Configuración guardada correctamente.',
        type: 'success',
      });
    } catch (error) {
      setStatus({
        isSaving: false,
        message: getErrorMessage(error),
        type: 'danger',
      });
    }
  };

  return (
    <div className="card shadow-sm border-0 rounded-4 p-4 bg-white user-settings-card">
      <h4 className="fw-bold mb-4 text-teal-custom">Configuración del Perfil</h4>
      <p className="text-muted">Gestión de la cuenta de {accountLabel}.</p>

      {status.message && (
        <div className={`alert alert-${status.type} shadow-sm`} role="alert">
          {status.message}
        </div>
      )}

      <form className="user-settings-form" onSubmit={handleSubmit} noValidate>
        <div className="mb-3">
          <label className="form-label fw-semibold text-secondary small" htmlFor="settings-name">Nombre</label>
          <input
            id="settings-name"
            name="name"
            type="text"
            className="form-control bg-light"
            value={formData.name}
            onChange={handleChange}
          />
        </div>

        <div className="mb-3">
          <label className="form-label fw-semibold text-secondary small" htmlFor="settings-surname">Apellido</label>
          <input
            id="settings-surname"
            name="surname"
            type="text"
            className="form-control bg-light"
            value={formData.surname}
            onChange={handleChange}
          />
        </div>

        <div className="mb-3">
          <label className="form-label fw-semibold text-secondary small" htmlFor="settings-phone">Teléfono</label>
          <input
            id="settings-phone"
            name="phoneNumber"
            type="tel"
            className="form-control bg-light"
            value={formData.phoneNumber}
            onChange={handleChange}
          />
        </div>

        <button type="submit" className="btn btn-salud px-4" disabled={status.isSaving}>
          {status.isSaving ? 'Guardando...' : 'Guardar cambios'}
        </button>
      </form>
    </div>
  );
}
