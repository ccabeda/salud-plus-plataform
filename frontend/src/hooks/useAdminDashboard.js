import { useEffect, useMemo, useState } from 'react';
import * as XLSX from 'xlsx';
import { apiConfig, getAppointmentUrl, getHistoryUrl } from '../config/apiConfig';
import { fetchClinicApi, normalizeClinic, normalizeMedicine } from '../services/clinicService';
import { decodeToken, getAuthToken } from '../utils/auth';
import { clearAuthSession, getAuthHeaders, getStoredAuthUser } from '../services/authStorageService';
import { deleteCurrentUserAccount } from '../services/accountService';

export const adminMenuItems = [
  { id: 'dashboard', icon: 'bi-grid-fill', label: 'Panel Principal' },
  { id: 'admin-metrics', icon: 'bi-bar-chart-line-fill', label: 'Dashboard mensual' },
  { id: 'audit-logs', icon: 'bi-journal-text', label: 'Audit log' },
  { id: 'user-search', icon: 'bi-search', label: 'Buscar usuarios' },
  { id: 'inventory', icon: 'bi-clipboard2-pulse', label: 'Inventario' },
  { id: 'profile', icon: 'bi-person-circle', label: 'Usuario' },
];

const emptyClinic = { name: '', venue: '', phoneNumber: '', };

const emptyMedicine = { name: '', concentration: '', unit: '0', description: '', };

const emptyInventory = { clinicId: '', medicineId: '', stock: '', minStock: '', price: '', expirationDate: '', };

const emptyStockQuery = { clinicId: '', medicineId: '', };


function getStoredUser() {
  return getStoredAuthUser();
}

function getAdminId() {
  const decodedToken = decodeToken(getAuthToken());
  const idClaim = 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier';
  const rawId = decodedToken?.[idClaim] ?? decodedToken?.nameid ?? decodedToken?.sub ?? decodedToken?.id;
  const parsedId = Number(rawId);

  return Number.isFinite(parsedId) && parsedId > 0 ? parsedId : 1;
}

function getStoredAdminId(storedUser) {
  const parsedId = Number(
    storedUser?.id
    ?? storedUser?.Id
    ?? storedUser?.userId
    ?? storedUser?.UserId
  );

  return Number.isFinite(parsedId) && parsedId > 0 ? parsedId : getAdminId();
}

const getCurrentMonthParams = () => {
  const today = new Date();
  return {
    year: today.getFullYear(),
    month: today.getMonth() + 1,
  };
};

const readApiError = async (response, fallbackMessage) => {
  const contentType = response.headers.get('content-type');

  if (contentType?.includes('application/json')) {
    const data = await response.json().catch(() => null);
    return data?.message ?? data?.Message ?? data?.title ?? data?.Title ?? fallbackMessage;
  }

  const text = await response.text().catch(() => '');
  return text || fallbackMessage;
};

const formatReportDate = (date = new Date()) => new Intl.DateTimeFormat('es-AR', {
  day: '2-digit',
  month: '2-digit',
  year: 'numeric',
  hour: '2-digit',
  minute: '2-digit',
}).format(date);

const levelLabels = {
  Bronze: 'Bronce',
  Silver: 'Plata',
  Gold: 'Oro',
  Platinum: 'Platino',
  bronze: 'Bronce',
  silver: 'Plata',
  gold: 'Oro',
  platinum: 'Platino',
};

const formatPatientLevel = (level) => levelLabels[level] ?? level ?? '';

async function fetchMonthlyIncome(adminId, month, year, headers) {
  const response = await fetch(`${apiConfig.clinicApiUrl}/payments/monthly-income?adminId=${adminId}&month=${month}&year=${year}`, { headers });

  if (!response.ok) {
    throw new Error(await readApiError(response, 'No se pudieron cargar los ingresos del mes.'));
  }

  return response.json();
}

const normalizePatientForExcel = (patient) => ({
  Nombre: `${patient.name ?? patient.Name ?? ''} ${patient.surname ?? patient.Surname ?? ''}`.trim() || 'Sin nombre',
  Email: patient.email ?? patient.Email ?? '',
  Teléfono: patient.phoneNumber ?? patient.PhoneNumber ?? patient.phone ?? patient.Phone ?? '',
  DNI: patient.dni ?? patient.Dni ?? patient.dniNumber ?? patient.DniNumber ?? '',
  'Seguro de salud': patient.healthInsurance ?? patient.HealthInsurance ?? '',
  Puntos: patient.points ?? patient.Points ?? '',
  Nivel: formatPatientLevel(patient.level ?? patient.Level),
});

export default function useAdminDashboard() {
  const [clinicStatus, setClinicStatus] = useState(null);
  const [medicineStatus, setMedicineStatus] = useState(null);
  const [inventoryStatus, setInventoryStatus] = useState(null);
  const [storedUser, setStoredUser] = useState(getStoredUser);
  const [currentView, setCurrentView] = useState('dashboard');
  const [clinicForm, setClinicForm] = useState(emptyClinic);
  const [medicineForm, setMedicineForm] = useState(emptyMedicine);
  const [inventoryForm, setInventoryForm] = useState(emptyInventory);
  const [stockQuery, setStockQuery] = useState(emptyStockQuery);
  const [formErrors, setFormErrors] = useState({ clinic: {}, medicine: {}, inventory: {}, stock: {}, });
  const [clinicOptions, setClinicOptions] = useState([]);
  const [medicineOptions, setMedicineOptions] = useState([]);
  const [openInventorySelect, setOpenInventorySelect] = useState('');
  const [stockResult, setStockResult] = useState(null);
  const [stockStatus, setStockStatus] = useState({ type: '', message: '' });
  const [status, setStatus] = useState({ type: '', message: '' });
  const [isDeletingOwnAccount, setIsDeletingOwnAccount] = useState(false);
  const [isExportingDashboard, setIsExportingDashboard] = useState(false);
  const [deleteExpiredStatus, setDeleteExpiredStatus] = useState({ type: '', message: '' });
  const [adminKpis, setAdminKpis] = useState({
    loading: true,
    error: '',
    activePatients: null,
    monthlyAffiliations: null,
    monthlyAbandonments: null,
    monthlyAppointments: null,
    monthlyAssists: null,
    monthlyIncome: null,
  });
  

  const userName = storedUser?.name ?? 'Administrador';
  const profile = useMemo(() => ({
    email: storedUser?.email ?? 'admin@salud.local',
    name: storedUser?.name ?? 'Administrador',
    surname: storedUser?.surname ?? '',
  }), [storedUser]);

  const showStatus = (type, message) => {
    setStatus({ type, message });
  };

  const showStockStatus = (type, message) => {
    setStockStatus({ type, message });
  };

  const fetchInventoryOptions = async () => {
    const [clinics, medicines] = await Promise.all([
      fetchClinicApi('/Clinic'),
      fetchClinicApi('/Medicine'),
    ]);

    return {
      clinics: (Array.isArray(clinics) ? clinics : []).map(normalizeClinic),
      medicines: (Array.isArray(medicines) ? medicines : []).map(normalizeMedicine),
    };
  };

  const loadInventoryOptions = async () => {
    const options = await fetchInventoryOptions();
    setClinicOptions(options.clinics);
    setMedicineOptions(options.medicines);
  };

  useEffect(() => {
    let isMounted = true;

    const loadOptions = async () => {
      try {
        const options = await fetchInventoryOptions();
        if (isMounted) {
          setClinicOptions(options.clinics);
          setMedicineOptions(options.medicines);
        }
      } catch {
        if (isMounted) {
          showStatus('danger', 'No se pudieron cargar las clínicas o medicamentos existentes.');
        }
      }
    };

    loadOptions();

    return () => {
      isMounted = false;
    };
  }, []);

  useEffect(() => {
    if (!stockStatus.message) {
      return undefined;
    }

    const timerId = window.setTimeout(() => {
      setStockStatus({ type: '', message: '' });
    }, 5000);

    return () => window.clearTimeout(timerId);
  }, [stockStatus.message]);

  useEffect(() => {
    let isMounted = true;

    const loadAdminKpis = async () => {
      try {
        setAdminKpis((current) => ({ ...current, loading: true, error: '' }));

        const headers = getAuthHeaders();
        const tokenAdminId = getAdminId();
        const adminId = getStoredAdminId(storedUser);
        const { year, month } = getCurrentMonthParams();
        const [
          activePatientsResult,
          affiliationsResult,
          abandonmentsResult,
          appointmentsResult,
          incomeResult,
        ] = await Promise.allSettled([
          fetch(`${apiConfig.userApiUrl}/users/admins/${adminId}/GetPatients`, { headers }),
          fetch(getHistoryUrl(`/audit-logs/affiliations?year=${year}&month=${month}`), { headers }),
          fetch(getHistoryUrl(`/medical-histories/abandonment-count?year=${year}&month=${month}`), { headers }),
          fetch(getAppointmentUrl(`/appointments/monthly-count?year=${year}&month=${month}`), { headers }),
          fetchMonthlyIncome(adminId, month, year, headers).catch((error) => {
            if (adminId !== tokenAdminId) {
              return fetchMonthlyIncome(tokenAdminId, month, year, headers);
            }

            throw error;
          }),
        ]);

        const errors = [];
        let activePatients = null;
        let monthlyAffiliations = null;
        let monthlyAbandonments = null;
        let monthlyAppointments = null;
        let monthlyAssists = null;
        let monthlyIncome = null;

        if (activePatientsResult.status === 'fulfilled' && activePatientsResult.value.ok) {
          const data = await activePatientsResult.value.json();
          activePatients = Number(
            data?.totalCount
            ?? data?.TotalCount
            ?? data?.data?.length
            ?? data?.Data?.length
            ?? 0
          );
        } else {
          errors.push('pacientes activos');
        }

        if (affiliationsResult.status === 'fulfilled' && affiliationsResult.value.ok) {
          const text = await affiliationsResult.value.text();
          monthlyAffiliations = Number(text || 0);
        } else {
          errors.push('afiliaciones');
        }

        if (abandonmentsResult.status === 'fulfilled' && abandonmentsResult.value.ok) {
          const data = await abandonmentsResult.value.json();
          monthlyAbandonments = Number(data?.abandonmentCount ?? data?.AbandonmentCount ?? 0);
        } else {
          errors.push('abandonos');
        }

        if (appointmentsResult.status === 'fulfilled' && appointmentsResult.value.ok) {
          const data = await appointmentsResult.value.json();
          monthlyAppointments = Number(data?.appointmentCount ?? data?.AppointmentCount ?? 0);
          monthlyAssists = Number(data?.assistanceCount ?? data?.AssistanceCount ?? 0);
        } else {
          errors.push('turnos/asistencias');
        }

        if (incomeResult.status === 'fulfilled') {
          const data = incomeResult.value;
          monthlyIncome = Number(data?.totalIncome ?? data?.TotalIncome ?? 0);
        } else {
          errors.push('ingresos');
        }

        if (isMounted) {
          setAdminKpis({
            loading: false,
            error: errors.length > 0 ? `No se pudieron cargar: ${errors.join(', ')}.` : '',
            activePatients: Number.isFinite(activePatients) ? activePatients : 0,
            monthlyAffiliations: Number.isFinite(monthlyAffiliations) ? monthlyAffiliations : null,
            monthlyAbandonments: Number.isFinite(monthlyAbandonments) ? monthlyAbandonments : null,
            monthlyAppointments: Number.isFinite(monthlyAppointments) ? monthlyAppointments : null,
            monthlyAssists: Number.isFinite(monthlyAssists) ? monthlyAssists : null,
            monthlyIncome: Number.isFinite(monthlyIncome) ? monthlyIncome : null,
          });
        }
      } catch (error) {
        if (isMounted) {
          setAdminKpis({
            loading: false,
            error: error.message || 'No se pudieron cargar los indicadores del mes.',
            activePatients: null,
            monthlyAffiliations: null,
            monthlyAbandonments: null,
            monthlyAppointments: null,
            monthlyAssists: null,
            monthlyIncome: null,
          });
        }
      }
    };

    loadAdminKpis();

    return () => {
      isMounted = false;
    };
  }, [storedUser]);

  const updateForm = (setter, errorGroup) => (event) => {
    const { name, value } = event.target;
    const nextValue = name === 'phoneNumber'
      ? value.replace(/\D/g, '')
      : errorGroup === 'inventory' && ['price', 'stock', 'minStock'].includes(name)
        ? String(value).replace(/-/g, '')
        : value;

    setter((currentValue) => ({
      ...currentValue,
      [name]: nextValue,
    }));

    if (errorGroup) {
      setFormErrors((currentErrors) => ({
        ...currentErrors,
        [errorGroup]: {
          ...currentErrors[errorGroup],
          [name]: '',
        },
      }));
    }
  };

  const validateRequiredFields = (group, form, messages) => {
    const nextErrors = {};

    Object.entries(messages).forEach(([fieldName, message]) => {
      if (!String(form[fieldName] ?? '').trim()) {
        nextErrors[fieldName] = message;
      }
    });

    setFormErrors((currentErrors) => ({
      ...currentErrors,
      [group]: nextErrors,
    }));

    return Object.keys(nextErrors).length === 0;
  };

  const handleInventorySelect = (fieldName, value) => {
    setInventoryForm((currentValue) => ({
      ...currentValue,
      [fieldName]: String(value),
    }));
    setFormErrors((currentErrors) => ({
      ...currentErrors,
      inventory: {
        ...currentErrors.inventory,
        [fieldName]: '',
      },
    }));
    setOpenInventorySelect('');
  };

  const handleStockSelect = (fieldName, value) => {
    setStockQuery((currentValue) => ({
      ...currentValue,
      [fieldName]: String(value),
    }));
    setFormErrors((currentErrors) => ({
      ...currentErrors,
      stock: {
        ...currentErrors.stock,
        [fieldName]: '',
      },
    }));
    setOpenInventorySelect('');
  };

  const handleLogout = () => {
    clearAuthSession();
    window.location.href = '/login';
  };

  const navigateToView = (view) => {
    showStatus('', '');
    showStockStatus('', '');
    setClinicStatus(null);
    setMedicineStatus(null);
    setInventoryStatus(null);
    setOpenInventorySelect('');
    if (view !== 'inventory') {
      setStockResult(null);
    }
    if (view === 'create-clinic' || view === 'inventory') {
      loadInventoryOptions().catch(() => {
        showStatus('danger', 'No se pudieron cargar las clínicas o medicamentos existentes.');
      });
    }
    setCurrentView(view);
  };

  const handleCreateClinic = async (event) => {
    event.preventDefault();
    setClinicStatus(null);

    if (!validateRequiredFields('clinic', clinicForm, {
      name: 'Ingresá el nombre de la clínica.',
      venue: 'Ingresá la dirección de la sede.',
      phoneNumber: 'Ingresá el teléfono de contacto.',
    })) {
      return;
    }

    try {
      const createdClinic = await fetchClinicApi('/Clinic', {
        method: 'POST',
        body: JSON.stringify({
          ...clinicForm,
          adminId: getAdminId(),
        }),
      });
      const createdId = createdClinic?.id ?? createdClinic?.Id;

      setInventoryForm((currentValue) => ({
        ...currentValue,
        clinicId: createdId ? String(createdId) : currentValue.clinicId,
      }));
      setClinicForm(emptyClinic);
      loadInventoryOptions().catch(() => undefined);
      setClinicStatus({ type: 'success', message: 'Clínica guardada correctamente.' });
    } catch (error) {
      setClinicStatus({ type: 'danger', message: error.message });
    }
  };

  const handleCreateMedicine = async (event) => {
    event.preventDefault();
    setMedicineStatus(null);

    if (!validateRequiredFields('medicine', medicineForm, {
      name: 'Ingresá el nombre del medicamento.',
      concentration: 'Ingresá la concentración.',
      unit: 'Seleccioná la unidad.',
      description: 'Ingresá una descripción del medicamento.',
    })) {
      return;
    }

    try {
      const createdMedicine = await fetchClinicApi('/Medicine', {
        method: 'POST',
        body: JSON.stringify({
          ...medicineForm,
          concentration: Number(medicineForm.concentration),
          unit: Number(medicineForm.unit),
        }),
      });
      const createdId = createdMedicine?.id ?? createdMedicine?.Id;

      setInventoryForm((currentValue) => ({
        ...currentValue,
        medicineId: createdId ? String(createdId) : currentValue.medicineId,
      }));
      setMedicineForm(emptyMedicine);
      loadInventoryOptions().catch(() => undefined);
      setMedicineStatus({ type: 'success', message: 'Medicamento agregado correctamente.' });
    } catch (error) {
      setMedicineStatus({ type: 'danger', message: error.message });
    }
  };

  const handleCreateInventory = async (event) => {
    event.preventDefault();
    setInventoryStatus(null);

    if (!validateRequiredFields('inventory', inventoryForm, {
      clinicId: 'Seleccioná una clínica.',
      medicineId: 'Seleccioná un medicamento.',
      price: 'Ingresá el precio.',
      stock: 'Ingresá el stock actual.',
      minStock: 'Ingresá el stock mínimo.',
      expirationDate: 'Ingresá la fecha de vencimiento del lote.',
    })) {
      return;
    }

    const numericErrors = {};
    const numericValidations = {
      price: 'El precio no puede ser negativo.',
      stock: 'El stock actual no puede ser negativo.',
      minStock: 'El stock mínimo no puede ser negativo.',
    };

    Object.entries(numericValidations).forEach(([fieldName, message]) => {
      const value = Number(inventoryForm[fieldName]);
      if (!Number.isFinite(value) || value < 0) {
        numericErrors[fieldName] = message;
      }
    });

    if (Object.keys(numericErrors).length > 0) {
      setFormErrors((currentErrors) => ({
        ...currentErrors,
        inventory: {
          ...currentErrors.inventory,
          ...numericErrors,
        },
      }));
      return;
    }

    try {
      await fetchClinicApi('/ClinicMedicine', {
        method: 'POST',
        body: JSON.stringify({
          clinicId: Number(inventoryForm.clinicId),
          medicineId: Number(inventoryForm.medicineId),
          stock: Number(inventoryForm.stock),
          minStock: Number(inventoryForm.minStock),
          price: Number(inventoryForm.price),
          expirationDate: inventoryForm.expirationDate,
        }),
      });

      setInventoryForm(emptyInventory);
      setInventoryStatus({ type: 'success', message: 'Inventario creado correctamente.' });
    } catch (error) {
      setInventoryStatus({ type: 'danger', message: error.message });
    }
  };

  const handleConsultStock = async (event) => {
    event.preventDefault();
    showStatus('', '');
    showStockStatus('', '');

    if (!validateRequiredFields('stock', stockQuery, {
      clinicId: 'Seleccioná una clínica.',
      medicineId: 'Seleccioná un medicamento.',
    })) {
      return;
    }

    try {
      const result = await fetchClinicApi(`/ClinicMedicine/${stockQuery.clinicId}/medicines/${stockQuery.medicineId}/stock`);
      setStockResult(result);
    } catch (error) {
      setStockResult(null);
      showStockStatus('danger', error.message);
    }
  };

  const handleDeleteOwnAccount = async () => {
    try {
      setIsDeletingOwnAccount(true);
      showStatus('', '');

      await deleteCurrentUserAccount();
    } catch (error) {
      showStatus('danger', error.message);
      setIsDeletingOwnAccount(false);
    }
  };

  const handleExportDashboardExcel = async () => {
    try {
      setIsExportingDashboard(true);
      showStatus('', '');

      const headers = getAuthHeaders();
      const adminId = getAdminId();
      const { year, month } = getCurrentMonthParams();
      const response = await fetch(`${apiConfig.userApiUrl}/users/admins/${adminId}/GetPatients?pageSize=1000`, { headers });

      if (!response.ok) {
        throw new Error(await readApiError(response, 'No se pudieron cargar los pacientes activos para exportar.'));
      }

      const patientsData = await response.json();
      const patients = patientsData?.data ?? patientsData?.Data ?? patientsData?.items ?? patientsData?.Items ?? [];
      const generatedAt = formatReportDate();
      const summaryRows = [
        { Indicador: 'Pacientes activos', Valor: adminKpis.activePatients ?? patients.length },
        { Indicador: 'Afiliaciones del mes', Valor: adminKpis.monthlyAffiliations ?? 0 },
        { Indicador: 'Abandonos del mes', Valor: adminKpis.monthlyAbandonments ?? 0 },
        { Indicador: 'Turnos del mes', Valor: adminKpis.monthlyAppointments ?? 0 },
        { Indicador: 'Asistencias del mes', Valor: adminKpis.monthlyAssists ?? 0 },
        { Indicador: 'Ingresos del mes', Valor: adminKpis.monthlyIncome ?? 0 },
        { Indicador: 'Mes', Valor: month },
        { Indicador: 'Año', Valor: year },
        { Indicador: 'Generado el', Valor: generatedAt },
      ];
      const workbook = XLSX.utils.book_new();
      const summarySheet = XLSX.utils.json_to_sheet(summaryRows);
      const patientsSheet = XLSX.utils.json_to_sheet(patients.map(normalizePatientForExcel));

      XLSX.utils.book_append_sheet(workbook, summarySheet, 'Resumen');
      XLSX.utils.book_append_sheet(workbook, patientsSheet, 'Pacientes activos');
      XLSX.writeFile(workbook, `dashboard-admin-${year}-${String(month).padStart(2, '0')}.xlsx`);
    } catch (error) {
      showStatus('danger', error.message || 'No se pudo exportar el dashboard.');
    } finally {
      setIsExportingDashboard(false);
    }
  };

  const handleDeleteExpired = async (event) => {
    event.preventDefault();
    setDeleteExpiredStatus({ type: '', message: '' });
    if (!stockQuery.clinicId) {
      setDeleteExpiredStatus({ type: 'danger', message: 'Seleccioná una clínica.' });
      return;
    }
    try {
      await fetchClinicApi(`/ClinicMedicine/expired/${stockQuery.clinicId}`, {
        method: 'DELETE',
      });
      setDeleteExpiredStatus({
        type: 'success',
        message: 'Medicamentos vencidos eliminados correctamente.',
      });
    } catch (error) {
      setDeleteExpiredStatus({ type: 'danger', message: error.message });
    }
  };
  const closeDeleteExpiredStatus = () => {
    setDeleteExpiredStatus({ type: '', message: '' });
  };

  return {
    userName,
    storedUser,
    setStoredUser,
    currentView,
    clinicForm,
    medicineForm,
    inventoryForm,
    stockQuery,
    formErrors,
    clinicOptions,
    medicineOptions,
    openInventorySelect,
    setOpenInventorySelect,
    stockResult,
    stockStatus,
    status,
    clinicStatus,
    medicineStatus,
    inventoryStatus,
    adminKpis,
    isDeletingOwnAccount,
    isExportingDashboard,
    profile,
    navigateToView,
    handleSidebarNavigate: navigateToView,
    handleLogout,
    updateClinicForm: updateForm(setClinicForm, 'clinic'),
    updateMedicineForm: updateForm(setMedicineForm, 'medicine'),
    updateInventoryForm: updateForm(setInventoryForm, 'inventory'),
    handleInventorySelect,
    handleStockSelect,
    handleCreateClinic,
    handleCreateMedicine,
    handleCreateInventory,
    handleConsultStock,
    handleDeleteOwnAccount,
    handleExportDashboardExcel,
    closeStatus: () => showStatus('', ''),
    closeStockStatus: () => showStockStatus('', ''),
    deleteExpiredStatus,
    handleDeleteExpired,
    closeDeleteExpiredStatus
  };
}
