import { useEffect, useMemo, useState } from 'react';
import { apiConfig } from '../../config/apiConfig';
import { fetchClinicApi, normalizeClinic } from '../../services/clinicService';
import { getAuthHeaders, getAuthToken, getStoredAuthUser } from '../../services/authStorageService';
import { decodeToken } from '../../utils/auth';
import './AdminForms.css';

const pageSize = 10;

const roleOptions = [
  { value: '', label: 'Todos los roles' },
  { value: 'Admin', label: 'Administrador' },
  { value: 'Secretary', label: 'Secretaria' },
  { value: 'Professional', label: 'Profesional' },
  { value: 'Patient', label: 'Paciente' },
];

const createUserTypeOptions = [
  { value: 'Patient', label: 'Paciente' },
  { value: 'Secretary', label: 'Secretaria' },
  { value: 'Admin', label: 'Administrador' },
  { value: 'Professional', label: 'Profesional' },
];

const weekDayOptions = [
  { value: 'Monday', label: 'Lunes' },
  { value: 'Tuesday', label: 'Martes' },
  { value: 'Wednesday', label: 'Miércoles' },
  { value: 'Thursday', label: 'Jueves' },
  { value: 'Friday', label: 'Viernes' },
  { value: 'Saturday', label: 'Sábado' },
  { value: 'Sunday', label: 'Domingo' },
];

const timeOptions = Array.from({ length: 25 }, (_, index) => {
  const hour = String(index).padStart(2, '0');
  return { value: `${hour}:00`, label: `${hour}:00` };
});

const emptyCreateForm = {
  type: '',
  email: '',
  password: '',
  name: '',
  surname: '',
  phoneNumber: '',
  clinicId: '',
  birthDate: '',
  healthInsurance: '',
  specialityId: '',
  licence: '',
  weekDay: 'Monday',
  startHour: '09:00',
  endHour: '17:00',
  agendas: [],
};

const roleLabels = {
  Admin: 'Administrador',
  Administrator: 'Administrador',
  Secretary: 'Secretaria',
  Professional: 'Profesional',
  Patient: 'Paciente',
};

const internalRoles = new Set(['ClinicService', 'ClinicWorker']);

function getResponseItems(data) {
  return data?.items ?? data?.Items ?? (Array.isArray(data) ? data : []);
}

function getTotalCount(data, fallbackCount) {
  return data?.totalCount ?? data?.TotalCount ?? fallbackCount;
}

function normalizeUser(user) {
  return {
    id: user.id ?? user.Id,
    patientId: user.patientId ?? user.PatientId,
    clinicId: user.clinicId ?? user.ClinicId,
    email: user.email ?? user.Email ?? '',
    name: user.name ?? user.Name ?? '',
    surname: user.surname ?? user.Surname ?? '',
    phoneNumber: user.phoneNumber ?? user.PhoneNumber ?? '',
    role: user.role ?? user.Role ?? '',
    specialityId: user.specialityId ?? user.SpecialityId ?? '',
    licence: user.licence ?? user.Licence ?? '',
  };
}

function getVisibleUsers(items) {
  return items
    .map(normalizeUser)
    .filter((user) => !internalRoles.has(user.role));
}

function normalizeSpeciality(speciality) {
  return {
    id: speciality.id ?? speciality.Id,
    name: speciality.name ?? speciality.Name ?? 'Especialidad sin nombre',
    description: speciality.description ?? speciality.Description ?? '',
    disciplineId: speciality.disciplineId ?? speciality.DisciplineId,
  };
}

function agendaOverlaps(existingAgenda, nextAgenda) {
  return existingAgenda.weekDay === nextAgenda.weekDay
    && nextAgenda.startHour < existingAgenda.endHour
    && nextAgenda.endHour > existingAgenda.startHour;
}

function getCurrentUserId() {
  const storedUser = getStoredAuthUser();
  const storedId = storedUser?.id ?? storedUser?.Id;
  if (storedId) {
    return String(storedId);
  }

  const decodedToken = decodeToken(getAuthToken());
  const idClaim = 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier';
  const tokenId = decodedToken?.[idClaim] ?? decodedToken?.nameid ?? decodedToken?.sub ?? decodedToken?.id;

  return tokenId ? String(tokenId) : '';
}

export default function AdminUserSearch() {
  const [query, setQuery] = useState('');
  const [selectedRole, setSelectedRole] = useState('');
  const [isRoleFilterOpen, setIsRoleFilterOpen] = useState(false);
  const [users, setUsers] = useState([]);
  const [currentPage, setCurrentPage] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [status, setStatus] = useState({ type: '', message: '' });
  const [isLoading, setIsLoading] = useState(false);
  const [selectedUser, setSelectedUser] = useState(null);
  const [editingUser, setEditingUser] = useState(null);
  const [editForm, setEditForm] = useState(null);
  const [editErrors, setEditErrors] = useState({});
  const [editStatus, setEditStatus] = useState('');
  const [openEditSelect, setOpenEditSelect] = useState('');
  const [isCreateModalOpen, setIsCreateModalOpen] = useState(false);
  const [createForm, setCreateForm] = useState(emptyCreateForm);
  const [createErrors, setCreateErrors] = useState({});
  const [createStatus, setCreateStatus] = useState('');
  const [openCreateSelect, setOpenCreateSelect] = useState('');
  const [isCreatingUser, setIsCreatingUser] = useState(false);
  const [deletingUser, setDeletingUser] = useState(null);
  const [deleteStatus, setDeleteStatus] = useState('');
  const [isSavingUser, setIsSavingUser] = useState(false);
  const [isDeletingUser, setIsDeletingUser] = useState(false);
  const [clinicOptions, setClinicOptions] = useState([]);
  const [specialityOptions, setSpecialityOptions] = useState([]);
  const trimmedQuery = query.trim();

  useEffect(() => {
    let isMounted = true;

    const loadClinics = async () => {
      try {
        const clinics = await fetchClinicApi('/Clinic');
        if (isMounted) {
          setClinicOptions((Array.isArray(clinics) ? clinics : []).map(normalizeClinic));
        }
      } catch {
        if (isMounted) {
          setClinicOptions([]);
        }
      }
    };

    loadClinics();

    return () => {
      isMounted = false;
    };
  }, []);

  useEffect(() => {
    let isMounted = true;

    const loadSpecialities = async () => {
      try {
        const response = await fetch(`${apiConfig.userApiUrl}/specialities?pageSize=100`, {
          headers: getAuthHeaders(),
        });

        if (!response.ok) {
          throw new Error();
        }

        const data = await response.json();
        if (isMounted) {
          setSpecialityOptions(getResponseItems(data).map(normalizeSpeciality));
        }
      } catch {
        if (isMounted) {
          setSpecialityOptions([]);
        }
      }
    };

    loadSpecialities();

    return () => {
      isMounted = false;
    };
  }, []);

  useEffect(() => {
    let isMounted = true;
    const controller = new AbortController();

    const loadUsers = async () => {
      try {
        setIsLoading(true);
        setStatus({ type: '', message: '' });

        const params = new URLSearchParams({
          page: String(currentPage),
          pageSize: String(pageSize),
        });

        if (trimmedQuery) {
          params.set(trimmedQuery.includes('@') ? 'email' : 'name', trimmedQuery);
        }

        if (selectedRole) {
          params.set('role', selectedRole);
        }

        const response = await fetch(`${apiConfig.userApiUrl}/users?${params.toString()}`, {
          headers: getAuthHeaders(),
          signal: controller.signal,
        });

        if (!response.ok) {
          throw new Error('No se pudieron cargar los usuarios.');
        }

        const data = await response.json();
        if (isMounted) {
          const items = getResponseItems(data);
          setUsers(getVisibleUsers(items));
          setTotalCount(getTotalCount(data, items.length));
        }
      } catch (error) {
        if (error.name === 'AbortError' || !isMounted) {
          return;
        }

        setUsers([]);
        setTotalCount(0);
        setStatus({ type: 'danger', message: error.message });
      } finally {
        if (isMounted) {
          setIsLoading(false);
        }
      }
    };

    loadUsers();

    return () => {
      isMounted = false;
      controller.abort();
    };
  }, [currentPage, selectedRole, trimmedQuery]);

  const currentUserId = useMemo(() => getCurrentUserId(), []);
  const visibleUsers = useMemo(
    () => users.filter((user) => !currentUserId || String(user.id) !== currentUserId),
    [currentUserId, users]
  );
  const selectedRoleOption = roleOptions.find((role) => role.value === selectedRole) ?? roleOptions[0];
  const totalVisibleCount = currentUserId && (!selectedRole || selectedRole === 'Admin' || selectedRole === 'Administrator')
    ? Math.max(0, totalCount - 1)
    : totalCount;
  const totalPages = Math.max(1, Math.ceil(totalVisibleCount / pageSize));
  const hasNextPage = currentPage < totalPages;
  const selectedEditClinic = editForm
    ? clinicOptions.find((clinic) => String(clinic.id) === String(editForm.clinicId))
    : null;
  const selectedCreateType = createUserTypeOptions.find((type) => type.value === createForm.type);
  const selectedCreateClinic = clinicOptions.find((clinic) => String(clinic.id) === String(createForm.clinicId));
  const selectedCreateSpeciality = specialityOptions.find((speciality) => String(speciality.id) === String(createForm.specialityId));
  const selectedCreateWeekDay = weekDayOptions.find((day) => day.value === createForm.weekDay);

  useEffect(() => {
    if (!isLoading && currentPage > totalPages) {
      setCurrentPage(totalPages);
    }
  }, [currentPage, isLoading, totalPages]);

  const handleRoleSelect = (role) => {
    setSelectedRole(role.value);
    setCurrentPage(1);
    setIsRoleFilterOpen(false);
  };

  const loadUsersPage = async () => {
    const params = new URLSearchParams({
      page: String(currentPage),
      pageSize: String(pageSize),
    });

    if (trimmedQuery) {
      params.set(trimmedQuery.includes('@') ? 'email' : 'name', trimmedQuery);
    }

    if (selectedRole) {
      params.set('role', selectedRole);
    }

    const response = await fetch(`${apiConfig.userApiUrl}/users?${params.toString()}`, {
      headers: getAuthHeaders(),
    });

    if (!response.ok) {
      throw new Error('No se pudieron cargar los usuarios.');
    }

    const data = await response.json();
    const items = getResponseItems(data);
    setUsers(getVisibleUsers(items));
    setTotalCount(getTotalCount(data, items.length));
  };

  const openEditUser = (user) => {
    setEditingUser(user);
    setEditErrors({});
    setEditStatus('');
    setOpenEditSelect('');
    setEditForm({
      email: user.email,
      name: user.name,
      surname: user.surname,
      phoneNumber: user.phoneNumber,
      clinicId: user.clinicId ?? '',
      price: '',
    });

    if (user.role === 'Professional') {
      const specialityId = user.specialityId ?? user.SpecialityId;
      if (specialityId) {
        fetch(`${apiConfig.userApiUrl}/specialities/${specialityId}`, {
          headers: getAuthHeaders(),
        })
          .then((res) => res.json())
          .then((data) => {
            const currentPrice = data.price ?? data.Price ?? '';
            setEditForm((prev) => ({ ...prev, price: currentPrice }));
          })
          .catch(() => {});
      }
    }
  };

  const updateEditField = (fieldName, value) => {
    setEditForm((currentForm) => {
      const nextForm = {
        ...currentForm,
        [fieldName]: fieldName === 'phoneNumber' ? value.replace(/\D/g, '') : value,
      };

      return nextForm;
    });
    setEditErrors((currentErrors) => ({
      ...currentErrors,
      [fieldName]: '',
    }));
    setEditStatus('');
  };

  const updateCreateField = (fieldName, value) => {
    setCreateForm((currentForm) => ({
      ...currentForm,
      [fieldName]: fieldName === 'phoneNumber' ? value.replace(/\D/g, '') : value,
    }));
    setCreateErrors((currentErrors) => ({
      ...currentErrors,
      [fieldName]: '',
    }));
    setCreateStatus('');
  };

  const handleEditSelect = (fieldName, value) => {
    updateEditField(fieldName, value);
    setOpenEditSelect('');
  };

  const handleCreateSelect = (fieldName, value) => {
    setCreateForm((currentForm) => ({
      ...currentForm,
      [fieldName]: String(value),
      ...(fieldName === 'type' ? { specialityId: '', licence: '', birthDate: '', healthInsurance: '', agendas: [] } : {}),
    }));
    setCreateErrors((currentErrors) => ({
      ...currentErrors,
      [fieldName]: '',
    }));
    setCreateStatus('');
    setOpenCreateSelect('');
  };

  const handleAddAgenda = () => {
    const nextErrors = {};

    if (!createForm.weekDay) {
      nextErrors.weekDay = 'Seleccioná el día de atención.';
    }
    if (!createForm.startHour) {
      nextErrors.startHour = 'Ingresá la hora de inicio.';
    }
    if (!createForm.endHour) {
      nextErrors.endHour = 'Ingresá la hora de fin.';
    }
    if (createForm.startHour && createForm.endHour && createForm.startHour >= createForm.endHour) {
      nextErrors.endHour = 'La hora de fin debe ser mayor a la hora de inicio.';
    }

    if (Object.keys(nextErrors).length > 0) {
      setCreateErrors((currentErrors) => ({
        ...currentErrors,
        ...nextErrors,
      }));
      return;
    }

    const nextAgenda = {
      weekDay: createForm.weekDay,
      startHour: createForm.startHour,
      endHour: createForm.endHour,
    };

    const duplicatedAgenda = createForm.agendas.some((agenda) => (
      agenda.weekDay === nextAgenda.weekDay
      && agenda.startHour === nextAgenda.startHour
      && agenda.endHour === nextAgenda.endHour
    ));

    if (duplicatedAgenda) {
      setCreateErrors((currentErrors) => ({
        ...currentErrors,
        agendas: 'Ese horario ya fue agregado.',
      }));
      return;
    }

    const overlappedAgenda = createForm.agendas.some((agenda) => agendaOverlaps(agenda, nextAgenda));
    if (overlappedAgenda) {
      setCreateErrors((currentErrors) => ({
        ...currentErrors,
        agendas: 'Ese horario se superpone con otro horario del mismo día.',
      }));
      return;
    }

    setCreateForm((currentForm) => ({
      ...currentForm,
      agendas: [
        ...currentForm.agendas,
        nextAgenda,
      ],
    }));
    setCreateErrors((currentErrors) => ({
      ...currentErrors,
      weekDay: '',
      startHour: '',
      endHour: '',
      agendas: '',
    }));
    setCreateStatus('');
  };

  const handleRemoveAgenda = (agendaIndex) => {
    setCreateForm((currentForm) => ({
      ...currentForm,
      agendas: currentForm.agendas.filter((_, index) => index !== agendaIndex),
    }));
    setCreateErrors((currentErrors) => ({
      ...currentErrors,
      agendas: '',
    }));
  };

  const validateEditForm = () => {
    const nextErrors = {};

    if (!editForm.name.trim()) {
      nextErrors.name = 'Ingresá el nombre del usuario.';
    }
    if (!editForm.surname.trim()) {
      nextErrors.surname = 'Ingresá el apellido del usuario.';
    }
    if (!editForm.email.trim()) {
      nextErrors.email = 'Ingresá el email del usuario.';
    } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(editForm.email)) {
      nextErrors.email = 'Mail incorrecto.';
    }
    if (!String(editForm.clinicId ?? '').trim()) {
      nextErrors.clinicId = 'Seleccioná una clínica.';
    }

    if (editingUser.role === 'Professional' && editForm.price && Number(editForm.price) < 30000) {
      nextErrors.price = 'El precio mínimo es $30000.';
    }

    setEditErrors(nextErrors);
    return Object.keys(nextErrors).length === 0;
  };

  const validateCreateForm = () => {
    const nextErrors = {};

    if (!createForm.type) {
      nextErrors.type = 'Seleccioná el tipo de usuario.';
    }
    if (!createForm.name.trim()) {
      nextErrors.name = 'Ingresá el nombre del usuario.';
    }
    if (!createForm.surname.trim()) {
      nextErrors.surname = 'Ingresá el apellido del usuario.';
    }
    if (!createForm.email.trim()) {
      nextErrors.email = 'Ingresá el email del usuario.';
    } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(createForm.email)) {
      nextErrors.email = 'Mail incorrecto.';
    }
    if (!createForm.password.trim()) {
      nextErrors.password = 'Ingresá una contraseña.';
    }
    if (!String(createForm.clinicId ?? '').trim()) {
      nextErrors.clinicId = 'Seleccioná una clínica.';
    }

    if (createForm.type === 'Patient') {
      if (!createForm.phoneNumber.trim()) {
        nextErrors.phoneNumber = 'Ingresá el teléfono del paciente.';
      }
      if (!createForm.birthDate) {
        nextErrors.birthDate = 'Seleccioná la fecha de nacimiento.';
      }
      if (!createForm.healthInsurance.trim()) {
        nextErrors.healthInsurance = 'Ingresá el seguro de salud.';
      }
    }

    if (createForm.type === 'Professional') {
      if (!String(createForm.specialityId ?? '').trim()) {
        nextErrors.specialityId = 'Seleccioná una especialidad.';
      }
      if (!createForm.licence.trim()) {
        nextErrors.licence = 'Ingresá la matrícula del profesional.';
      }
      if (createForm.agendas.length === 0) {
        nextErrors.agendas = 'Agregá al menos un horario de atención.';
      }
    }

    setCreateErrors(nextErrors);
    return Object.keys(nextErrors).length === 0;
  };

  const handleUpdateUser = async (event) => {
    event.preventDefault();
    if (!editingUser || !editForm) {
      return;
    }

    if (!validateEditForm()) {
      return;
    }

    try {
      setIsSavingUser(true);
      setEditStatus('');
      const response = await fetch(`${apiConfig.userApiUrl}/users/${editingUser.id}`, {
        method: 'PUT',
        headers: {
          ...getAuthHeaders(),
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          email: editForm.email.trim(),
          name: editForm.name.trim(),
          surname: editForm.surname.trim(),
          phoneNumber: editForm.phoneNumber.trim() || null,
          clinicId: Number(editForm.clinicId) || 0,
          role: editingUser.role,
          ...(editingUser.role === 'Professional' ? {
            specialityId: Number(editingUser.specialityId) || 0,
            licence: editingUser.licence ?? '',
          } : {}),
        }),
      });

      const data = await response.json().catch(() => null);
      if (!response.ok) {
        throw new Error(data?.message ?? 'No se pudo editar el usuario.');
      }

      const specialityId = editingUser.specialityId ?? editingUser.SpecialityId;
      if (editingUser.role === 'Professional' && specialityId && editForm.price) {
        const priceResponse = await fetch(`${apiConfig.userApiUrl}/specialities/${specialityId}/price`, {
          method: 'PATCH',
          headers: {
            ...getAuthHeaders(),
            'Content-Type': 'application/json',
          },
          body: JSON.stringify({ price: Number(editForm.price) }),
        });

        if (!priceResponse.ok) {
          const priceData = await priceResponse.json().catch(() => null);
          setEditStatus(priceData?.message ?? 'Error al actualizar el precio.');
          return;
        }
      }

      setEditingUser(null);
      setEditForm(null);
      setStatus({ type: 'success', message: 'Usuario editado correctamente.' });
      await loadUsersPage();
    } catch (error) {
      setEditStatus(error.message);
    } finally {
      setIsSavingUser(false);
    }
  };

  const closeCreateModal = () => {
    setIsCreateModalOpen(false);
    setCreateForm(emptyCreateForm);
    setCreateErrors({});
    setCreateStatus('');
    setOpenCreateSelect('');
  };

  const buildCreatePayload = () => {
    const basePayload = {
      email: createForm.email.trim(),
      password: createForm.password.trim(),
      name: createForm.name.trim(),
      surname: createForm.surname.trim(),
      phoneNumber: createForm.phoneNumber.trim() || null,
      clinicId: Number(createForm.clinicId) || 0,
    };

    if (createForm.type === 'Patient') {
      return {
        endpoint: '/users/patients',
        payload: {
          ...basePayload,
          phoneNumber: createForm.phoneNumber.trim(),
          birthDate: createForm.birthDate,
          healthInsurance: createForm.healthInsurance.trim(),
        },
      };
    }

    if (createForm.type === 'Professional') {
      return {
        endpoint: '/professionals',
        payload: {
          ...basePayload,
          specialityId: Number(createForm.specialityId),
          licence: createForm.licence.trim(),
          agendas: createForm.agendas.map((agenda) => ({
            weekDay: agenda.weekDay,
            startHour: `${agenda.startHour}:00`,
            endHour: `${agenda.endHour}:00`,
          })),
        },
      };
    }

    return {
      endpoint: createForm.type === 'Admin' ? '/users/admins' : '/users/secretaries',
      payload: basePayload,
    };
  };

  const handleCreateUser = async (event) => {
    event.preventDefault();

    if (!validateCreateForm()) {
      return;
    }

    try {
      setIsCreatingUser(true);
      setCreateStatus('');
      const { endpoint, payload } = buildCreatePayload();
      const response = await fetch(`${apiConfig.userApiUrl}${endpoint}`, {
        method: 'POST',
        headers: {
          ...getAuthHeaders(),
          'Content-Type': 'application/json',
        },
        body: JSON.stringify(payload),
      });

      const data = await response.json().catch(() => null);
      if (!response.ok) {
        throw new Error(data?.message ?? 'No se pudo crear el usuario.');
      }

      closeCreateModal();
      setStatus({ type: 'success', message: 'Usuario creado correctamente.' });
      await loadUsersPage();
    } catch (error) {
      setCreateStatus(error.message);
    } finally {
      setIsCreatingUser(false);
    }
  };

  const handleDeleteUser = async () => {
    if (!deletingUser) {
      return;
    }

    try {
      setIsDeletingUser(true);
      setStatus({ type: '', message: '' });
      setDeleteStatus('');
      const response = await fetch(`${apiConfig.userApiUrl}/users/${deletingUser.id}/DeleteUser`, {
        method: 'DELETE',
        headers: getAuthHeaders(),
      });

      if (!response.ok) {
        const data = await response.json().catch(() => null);
        throw new Error(data?.message ?? 'No se pudo borrar el usuario.');
      }

      setDeletingUser(null);
      setStatus({ type: 'success', message: 'Usuario borrado correctamente.' });
      if (visibleUsers.length <= 1 && currentPage > 1) {
        setCurrentPage((page) => Math.max(1, page - 1));
      } else {
        await loadUsersPage();
      }
    } catch (error) {
      setDeleteStatus(error.message);
    } finally {
      setIsDeletingUser(false);
    }
  };

  return (
    <section className="admin-page-section admin-user-search-section">
      <div className="admin-user-search-header">
        <div>
          <span className="context-eyebrow">Usuarios</span>
          <h1>Buscar usuarios</h1>
          <p>Consultá usuarios registrados por nombre, email y rol.</p>
        </div>
        <div className="admin-user-header-actions">
          <div className="admin-user-search-total">
            <span>{totalVisibleCount}</span>
            <small>resultados</small>
          </div>
          <button className="btn btn-salud admin-user-create-button" type="button" onClick={() => setIsCreateModalOpen(true)}>
            <i className="bi bi-person-plus" /> Crear usuario
          </button>
        </div>
      </div>

      <div className="admin-user-search-toolbar">
        <label className="admin-user-search-input">
          <i className="bi bi-search" />
          <input
            type="text"
            value={query}
            onChange={(event) => {
              setQuery(event.target.value);
              setCurrentPage(1);
            }}
            placeholder="Buscar por nombre o email"
            aria-label="Buscar usuarios por nombre o email"
          />
        </label>

        <label
          className="admin-user-role-filter"
          onBlur={(event) => {
            if (!event.currentTarget.contains(event.relatedTarget)) {
              setIsRoleFilterOpen(false);
            }
          }}
        >
          <span>Rol</span>
          <div className="admin-custom-select">
            <button
              className="admin-select-trigger"
              type="button"
              onClick={() => setIsRoleFilterOpen((currentValue) => !currentValue)}
              aria-label="Filtrar por rol"
              aria-expanded={isRoleFilterOpen}
            >
              <span className="admin-select-value">{selectedRoleOption.label}</span>
              <span className="admin-select-chevron">
                <i className={`bi ${isRoleFilterOpen ? 'bi-chevron-up' : 'bi-chevron-down'}`} />
              </span>
            </button>

            {isRoleFilterOpen && (
              <div className="admin-select-menu">
                {roleOptions.map((role) => (
                  <button
                    className="admin-select-option"
                    key={role.value || 'all'}
                    type="button"
                    onClick={() => handleRoleSelect(role)}
                  >
                    <span className="admin-option-main">{role.label}</span>
                    <span className="admin-option-detail">
                      {role.value === selectedRole ? 'Filtro seleccionado' : 'Filtrar usuarios por este rol'}
                    </span>
                  </button>
                ))}
              </div>
            )}
          </div>
        </label>
      </div>

      {status.message && (
        <div className={`alert alert-${status.type} alert-dismissible fade show shadow-sm`} role="alert">
          {status.message}
          <button className="btn-close" type="button" onClick={() => setStatus({ type: '', message: '' })} aria-label="Cerrar" />
        </div>
      )}

      <div className="admin-user-results">
        {isLoading && (
          <div className="admin-user-empty">
            <i className="bi bi-hourglass-split" />
            <p>Cargando usuarios...</p>
          </div>
        )}

        {!isLoading && visibleUsers.length === 0 && (
          <div className="admin-user-empty">
            <i className="bi bi-person-x" />
            <p>No se encontraron usuarios con esos filtros.</p>
          </div>
        )}

        {!isLoading && visibleUsers.map((user) => {
          const isCurrentUser = currentUserId && String(user.id) === currentUserId;

          return (
            <article className="admin-user-card" key={`${user.role}-${user.id}-${user.email}`}>
              <div className="admin-user-avatar">
                <i className="bi bi-person" />
              </div>
              <div className="admin-user-main">
                <h2>{`${user.name} ${user.surname}`.trim() || 'Usuario sin nombre'}</h2>
                <p>{user.email || 'Sin email registrado'}</p>
              </div>
              <span className="admin-user-role">{roleLabels[user.role] ?? (user.role || 'Sin rol')}</span>
              <div className="admin-user-actions">
                <button className="btn btn-salud admin-user-detail-button" type="button" onClick={() => setSelectedUser(user)}>
                  Ver detalles
                </button>
                <button className="btn btn-outline-secondary admin-user-icon-button" type="button" onClick={() => openEditUser(user)} aria-label="Editar usuario">
                  <i className="bi bi-pencil" />
                </button>
                {!isCurrentUser && (
                  <button className="btn btn-outline-danger admin-user-icon-button" type="button" onClick={() => {
                    setDeleteStatus('');
                    setDeletingUser(user);
                  }} aria-label="Borrar usuario">
                    <i className="bi bi-trash" />
                  </button>
                )}
              </div>
            </article>
          );
        })}

        {!isLoading && totalVisibleCount > pageSize && (
          <div className="d-flex justify-content-center align-items-center mt-4 mb-2 gap-3 directory-pagination">
            <button
              className={`btn btn-salud px-4 ${currentPage === 1 ? 'invisible' : ''}`}
              type="button"
              onClick={() => setCurrentPage((page) => Math.max(1, page - 1))}
              disabled={currentPage === 1}
            >
              <i className="bi bi-chevron-left me-2" /> Anterior
            </button>
            <span className="text-teal-custom fw-bold">Página {currentPage}</span>
            <button
              className={`btn btn-salud px-4 ${!hasNextPage ? 'invisible' : ''}`}
              type="button"
              onClick={() => setCurrentPage((page) => Math.min(totalPages, page + 1))}
              disabled={!hasNextPage}
            >
              Siguiente <i className="bi bi-chevron-right ms-2" />
            </button>
          </div>
        )}
      </div>

      {selectedUser && (
        <div className="admin-user-modal-backdrop" role="presentation">
          <section className="admin-user-modal" role="dialog" aria-modal="true" aria-labelledby="admin-user-detail-title">
            <button className="btn-close admin-user-modal-close" type="button" onClick={() => setSelectedUser(null)} aria-label="Cerrar" />
            <div className="admin-user-avatar admin-user-modal-avatar">
              <i className="bi bi-person" />
            </div>
            <h2 id="admin-user-detail-title">{`${selectedUser.name} ${selectedUser.surname}`.trim() || 'Usuario sin nombre'}</h2>
            <div className="admin-user-detail-grid">
              <div>
                <span>Email</span>
                <strong>{selectedUser.email || 'Sin email registrado'}</strong>
              </div>
              <div>
                <span>Rol</span>
                <strong>{roleLabels[selectedUser.role] ?? (selectedUser.role || 'Sin rol')}</strong>
              </div>
              <div>
                <span>Teléfono</span>
                <strong>{selectedUser.phoneNumber || 'Sin teléfono'}</strong>
              </div>
              <div>
                <span>Clínica</span>
                <strong>{clinicOptions.find((clinic) => String(clinic.id) === String(selectedUser.clinicId))?.name ?? 'Sin clínica asignada'}</strong>
              </div>
            </div>
          </section>
        </div>
      )}

      {editingUser && editForm && (
        <div className="admin-user-modal-backdrop" role="presentation">
          <section className="admin-user-modal admin-user-edit-modal" role="dialog" aria-modal="true" aria-labelledby="admin-user-edit-title">
            <button className="btn-close admin-user-modal-close" type="button" onClick={() => {
              setEditingUser(null);
              setEditErrors({});
              setEditStatus('');
              setOpenEditSelect('');
            }} aria-label="Cerrar" />
            <h2 id="admin-user-edit-title">Editar usuario</h2>
            <form className="admin-user-edit-form" onSubmit={handleUpdateUser} noValidate>
              <label>Nombre
                <input className="form-control" type="text" value={editForm.name} onChange={(event) => updateEditField('name', event.target.value)} aria-invalid={Boolean(editErrors.name)} />
                {editErrors.name && <span className="admin-field-error">{editErrors.name}</span>}
              </label>
              <label>Apellido
                <input className="form-control" type="text" value={editForm.surname} onChange={(event) => updateEditField('surname', event.target.value)} aria-invalid={Boolean(editErrors.surname)} />
                {editErrors.surname && <span className="admin-field-error">{editErrors.surname}</span>}
              </label>
              <label>Email
                <input className="form-control" type="email" value={editForm.email} onChange={(event) => updateEditField('email', event.target.value)} aria-invalid={Boolean(editErrors.email)} />
                {editErrors.email && <span className="admin-field-error">{editErrors.email}</span>}
              </label>
              <label>Teléfono
                <input className="form-control" type="tel" inputMode="numeric" value={editForm.phoneNumber} onChange={(event) => updateEditField('phoneNumber', event.target.value)} />
              </label>
              <label>Clínica
                <div className="admin-custom-select">
                  <button className={`admin-select-trigger ${editErrors.clinicId ? 'is-invalid' : ''}`} type="button" onClick={() => setOpenEditSelect(openEditSelect === 'clinic' ? '' : 'clinic')}>
                    <span className="admin-select-value">
                      {selectedEditClinic?.name ?? (clinicOptions.length ? 'Seleccioná una clínica' : 'No hay clínicas cargadas')}
                    </span>
                    <span className="admin-select-chevron"><i className="bi bi-chevron-down" /></span>
                  </button>
                  {openEditSelect === 'clinic' && (
                    <div className="admin-select-menu">
                      {clinicOptions.map((clinic) => (
                        <button className="admin-select-option" key={clinic.id} type="button" onClick={() => handleEditSelect('clinicId', clinic.id)}>
                          <span className="admin-option-main">{clinic.name}</span>
                          {clinic.venue && <span className="admin-option-detail">{clinic.venue}</span>}
                        </button>
                      ))}
                    </div>
                  )}
                </div>
                {editErrors.clinicId && <span className="admin-field-error">{editErrors.clinicId}</span>}
              </label>
              {editingUser.role === 'Professional' && (
                <label>Precio de consulta ($)
                  <input className="form-control" type="number" min="30000" step="0.01" value={editForm.price} onChange={(event) => updateEditField('price', event.target.value)} aria-invalid={Boolean(editErrors.price)} />
                  {editErrors.price && <span className="admin-field-error">{editErrors.price}</span>}
                </label>
              )}
              {editStatus && <span className="admin-field-error">{editStatus}</span>}
              <button className="btn btn-salud w-100 fw-bold" type="submit" disabled={isSavingUser}>
                {isSavingUser ? 'Guardando...' : 'Guardar cambios'}
              </button>
            </form>
          </section>
        </div>
      )}

      {isCreateModalOpen && (
        <div className="admin-user-modal-backdrop" role="presentation">
          <section className="admin-user-modal admin-user-edit-modal" role="dialog" aria-modal="true" aria-labelledby="admin-user-create-title">
            <button className="btn-close admin-user-modal-close" type="button" onClick={closeCreateModal} aria-label="Cerrar" />
            <h2 id="admin-user-create-title">Crear usuario</h2>
            <form className="admin-user-edit-form" onSubmit={handleCreateUser} noValidate>
              <label>Tipo de usuario
                <div className="admin-custom-select">
                  <button className={`admin-select-trigger ${createErrors.type ? 'is-invalid' : ''}`} type="button" onClick={() => setOpenCreateSelect(openCreateSelect === 'type' ? '' : 'type')}>
                    <span className="admin-select-value">{selectedCreateType?.label ?? 'Seleccioná un tipo de usuario'}</span>
                    <span className="admin-select-chevron"><i className="bi bi-chevron-down" /></span>
                  </button>
                  {openCreateSelect === 'type' && (
                    <div className="admin-select-menu">
                      {createUserTypeOptions.map((type) => (
                        <button className="admin-select-option" key={type.value} type="button" onClick={() => handleCreateSelect('type', type.value)}>
                          <span className="admin-option-main">{type.label}</span>
                          <span className="admin-option-detail">Crear usuario {type.label.toLowerCase()}</span>
                        </button>
                      ))}
                    </div>
                  )}
                </div>
                {createErrors.type && <span className="admin-field-error">{createErrors.type}</span>}
              </label>

              {createForm.type && (
                <>
                  <label>Nombre
                    <input className="form-control" type="text" value={createForm.name} onChange={(event) => updateCreateField('name', event.target.value)} aria-invalid={Boolean(createErrors.name)} />
                    {createErrors.name && <span className="admin-field-error">{createErrors.name}</span>}
                  </label>
                  <label>Apellido
                    <input className="form-control" type="text" value={createForm.surname} onChange={(event) => updateCreateField('surname', event.target.value)} aria-invalid={Boolean(createErrors.surname)} />
                    {createErrors.surname && <span className="admin-field-error">{createErrors.surname}</span>}
                  </label>
                  <label>Email
                    <input className="form-control" type="email" value={createForm.email} onChange={(event) => updateCreateField('email', event.target.value)} aria-invalid={Boolean(createErrors.email)} />
                    {createErrors.email && <span className="admin-field-error">{createErrors.email}</span>}
                  </label>
                  <label>Contraseña
                    <input className="form-control" type="password" value={createForm.password} onChange={(event) => updateCreateField('password', event.target.value)} aria-invalid={Boolean(createErrors.password)} />
                    {createErrors.password && <span className="admin-field-error">{createErrors.password}</span>}
                  </label>
                  <label>Teléfono
                    <input className="form-control" type="tel" inputMode="numeric" value={createForm.phoneNumber} onChange={(event) => updateCreateField('phoneNumber', event.target.value)} aria-invalid={Boolean(createErrors.phoneNumber)} />
                    {createErrors.phoneNumber && <span className="admin-field-error">{createErrors.phoneNumber}</span>}
                  </label>
                  <label>Clínica
                    <div className="admin-custom-select">
                      <button className={`admin-select-trigger ${createErrors.clinicId ? 'is-invalid' : ''}`} type="button" onClick={() => setOpenCreateSelect(openCreateSelect === 'clinic' ? '' : 'clinic')}>
                        <span className="admin-select-value">
                          {selectedCreateClinic?.name ?? (clinicOptions.length ? 'Seleccioná una clínica' : 'No hay clínicas cargadas')}
                        </span>
                        <span className="admin-select-chevron"><i className="bi bi-chevron-down" /></span>
                      </button>
                      {openCreateSelect === 'clinic' && (
                        <div className="admin-select-menu">
                          {clinicOptions.map((clinic) => (
                            <button className="admin-select-option" key={clinic.id} type="button" onClick={() => handleCreateSelect('clinicId', clinic.id)}>
                              <span className="admin-option-main">{clinic.name}</span>
                              {clinic.venue && <span className="admin-option-detail">{clinic.venue}</span>}
                            </button>
                          ))}
                        </div>
                      )}
                    </div>
                    {createErrors.clinicId && <span className="admin-field-error">{createErrors.clinicId}</span>}
                  </label>

                  {createForm.type === 'Patient' && (
                    <>
                      <label>Fecha de nacimiento
                        <input className="form-control" type="date" value={createForm.birthDate} onChange={(event) => updateCreateField('birthDate', event.target.value)} aria-invalid={Boolean(createErrors.birthDate)} />
                        {createErrors.birthDate && <span className="admin-field-error">{createErrors.birthDate}</span>}
                      </label>
                      <label>Seguro de salud
                        <input className="form-control" type="text" value={createForm.healthInsurance} onChange={(event) => updateCreateField('healthInsurance', event.target.value)} aria-invalid={Boolean(createErrors.healthInsurance)} />
                        {createErrors.healthInsurance && <span className="admin-field-error">{createErrors.healthInsurance}</span>}
                      </label>
                    </>
                  )}

                  {createForm.type === 'Professional' && (
                    <>
                      <label>Especialidad
                        <div className="admin-custom-select">
                          <button className={`admin-select-trigger ${createErrors.specialityId ? 'is-invalid' : ''}`} type="button" onClick={() => setOpenCreateSelect(openCreateSelect === 'speciality' ? '' : 'speciality')}>
                            <span className="admin-select-value">
                              {selectedCreateSpeciality?.name ?? (specialityOptions.length ? 'Seleccioná una especialidad' : 'No hay especialidades cargadas')}
                            </span>
                            <span className="admin-select-chevron"><i className="bi bi-chevron-down" /></span>
                          </button>
                          {openCreateSelect === 'speciality' && (
                            <div className="admin-select-menu">
                              {specialityOptions.map((speciality) => (
                                <button className="admin-select-option" key={speciality.id} type="button" onClick={() => handleCreateSelect('specialityId', speciality.id)}>
                                  <span className="admin-option-main">{speciality.name}</span>
                                  {speciality.description && <span className="admin-option-detail">{speciality.description}</span>}
                                </button>
                              ))}
                            </div>
                          )}
                        </div>
                        {createErrors.specialityId && <span className="admin-field-error">{createErrors.specialityId}</span>}
                      </label>
                      <label>Matrícula
                        <input className="form-control" type="text" value={createForm.licence} onChange={(event) => updateCreateField('licence', event.target.value)} aria-invalid={Boolean(createErrors.licence)} />
                        {createErrors.licence && <span className="admin-field-error">{createErrors.licence}</span>}
                      </label>
                      <label>Día de atención
                        <div className="admin-custom-select">
                          <button className={`admin-select-trigger ${createErrors.weekDay ? 'is-invalid' : ''}`} type="button" onClick={() => setOpenCreateSelect(openCreateSelect === 'weekDay' ? '' : 'weekDay')}>
                            <span className="admin-select-value">{selectedCreateWeekDay?.label ?? 'Seleccioná un día'}</span>
                            <span className="admin-select-chevron"><i className="bi bi-chevron-down" /></span>
                          </button>
                          {openCreateSelect === 'weekDay' && (
                            <div className="admin-select-menu">
                              {weekDayOptions.map((day) => (
                                <button className="admin-select-option" key={day.value} type="button" onClick={() => handleCreateSelect('weekDay', day.value)}>
                                  <span className="admin-option-main">{day.label}</span>
                                  <span className="admin-option-detail">Día disponible para turnos</span>
                                </button>
                              ))}
                            </div>
                          )}
                        </div>
                        {createErrors.weekDay && <span className="admin-field-error">{createErrors.weekDay}</span>}
                      </label>
                      <div className="admin-user-time-grid">
                        <label>Hora inicio
                          <div className="admin-custom-select">
                            <button className={`admin-select-trigger ${createErrors.startHour ? 'is-invalid' : ''}`} type="button" onClick={() => setOpenCreateSelect(openCreateSelect === 'startHour' ? '' : 'startHour')}>
                              <span className="admin-select-value">{createForm.startHour || 'Seleccioná hora de inicio'}</span>
                              <span className="admin-select-chevron"><i className="bi bi-chevron-down" /></span>
                            </button>
                            {openCreateSelect === 'startHour' && (
                              <div className="admin-select-menu admin-time-select-menu">
                                {timeOptions.map((time) => (
                                  <button className="admin-select-option" key={time.value} type="button" onClick={() => handleCreateSelect('startHour', time.value)}>
                                    <span className="admin-option-main">{time.label}</span>
                                    <span className="admin-option-detail">{time.value === createForm.startHour ? 'Hora seleccionada' : 'Usar como inicio'}</span>
                                  </button>
                                ))}
                              </div>
                            )}
                          </div>
                          {createErrors.startHour && <span className="admin-field-error">{createErrors.startHour}</span>}
                        </label>
                        <label>Hora fin
                          <div className="admin-custom-select">
                            <button className={`admin-select-trigger ${createErrors.endHour ? 'is-invalid' : ''}`} type="button" onClick={() => setOpenCreateSelect(openCreateSelect === 'endHour' ? '' : 'endHour')}>
                              <span className="admin-select-value">{createForm.endHour || 'Seleccioná hora de fin'}</span>
                              <span className="admin-select-chevron"><i className="bi bi-chevron-down" /></span>
                            </button>
                            {openCreateSelect === 'endHour' && (
                              <div className="admin-select-menu admin-time-select-menu">
                                {timeOptions.map((time) => (
                                  <button className="admin-select-option" key={time.value} type="button" onClick={() => handleCreateSelect('endHour', time.value)}>
                                    <span className="admin-option-main">{time.label}</span>
                                    <span className="admin-option-detail">{time.value === createForm.endHour ? 'Hora seleccionada' : 'Usar como fin'}</span>
                                  </button>
                                ))}
                              </div>
                            )}
                          </div>
                          {createErrors.endHour && <span className="admin-field-error">{createErrors.endHour}</span>}
                        </label>
                      </div>
                      <button className="btn btn-outline-secondary admin-agenda-add-button" type="button" onClick={handleAddAgenda}>
                        <i className="bi bi-plus-lg" /> Agregar horario
                      </button>
                      {createErrors.agendas && <span className="admin-field-error">{createErrors.agendas}</span>}
                      <div className="admin-agenda-list">
                        {createForm.agendas.length === 0 ? (
                          <div className="admin-agenda-empty">Todavía no agregaste horarios de atención.</div>
                        ) : (
                          createForm.agendas.map((agenda, index) => {
                            const agendaDay = weekDayOptions.find((day) => day.value === agenda.weekDay);

                            return (
                              <div className="admin-agenda-item" key={`${agenda.weekDay}-${agenda.startHour}-${agenda.endHour}`}>
                                <div>
                                  <strong>{agendaDay?.label ?? agenda.weekDay}</strong>
                                  <span>{agenda.startHour} a {agenda.endHour}</span>
                                </div>
                                <button className="btn btn-outline-danger admin-user-icon-button" type="button" onClick={() => handleRemoveAgenda(index)} aria-label="Quitar horario">
                                  <i className="bi bi-trash" />
                                </button>
                              </div>
                            );
                          })
                        )}
                      </div>
                    </>
                  )}
                </>
              )}

              {createStatus && <span className="admin-field-error">{createStatus}</span>}
              <button className="btn btn-salud w-100 fw-bold" type="submit" disabled={isCreatingUser}>
                {isCreatingUser ? 'Creando...' : 'Crear usuario'}
              </button>
            </form>
          </section>
        </div>
      )}

      {deletingUser && (
        <div className="admin-user-modal-backdrop" role="presentation">
          <section className="admin-user-modal admin-user-delete-modal" role="dialog" aria-modal="true" aria-labelledby="admin-user-delete-title">
            <button className="btn-close admin-user-modal-close" type="button" onClick={() => {
              setDeleteStatus('');
              setDeletingUser(null);
            }} aria-label="Cerrar" />
            <h2 id="admin-user-delete-title">Borrar usuario</h2>
            <p>¿Seguro que querés borrar a <strong>{`${deletingUser.name} ${deletingUser.surname}`.trim() || deletingUser.email}</strong>?</p>
            {deleteStatus && <div className="alert alert-danger py-2">{deleteStatus}</div>}
            <div className="d-flex gap-2">
              <button className="btn btn-outline-secondary flex-fill" type="button" onClick={() => {
                setDeleteStatus('');
                setDeletingUser(null);
              }}>Cancelar</button>
              <button className="btn btn-danger flex-fill" type="button" onClick={handleDeleteUser} disabled={isDeletingUser}>
                {isDeletingUser ? 'Borrando...' : 'Borrar'}
              </button>
            </div>
          </section>
        </div>
      )}
    </section>
  );
}
