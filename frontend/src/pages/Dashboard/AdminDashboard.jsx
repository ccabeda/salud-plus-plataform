import Header from '../../components/Header/Header';
import Sidebar from '../../components/Sidebar/Sidebar';
import UserSettingsForm from '../../components/UserSettingsForm/UserSettingsForm';
import AdminProfile from '../../components/Admin/AdminProfile';
import CreateClinicForm from '../../components/Admin/CreateClinicForm';
import CreateMedicineForm from '../../components/Admin/CreateMedicineForm';
import CreateInventoryForm from '../../components/Admin/CreateInventoryForm';
import InventoryStockQuery from '../../components/Admin/InventoryStockQuery';
import AdminUserSearch from '../../components/Admin/AdminUserSearch';
import AdminAuditLogView from '../../components/Admin/AdminAuditLogView';
import { formatPrice } from '../../services/clinicService';
import useAdminDashboard, { adminMenuItems } from '../../hooks/useAdminDashboard';
import './SharedDashboard.css';
import './AdminDashboard.css';

const formatMetric = (value) => (value === null || value === undefined ? 0 : value);

export default function AdminDashboard() {
  const dashboard = useAdminDashboard();
  const {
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
    handleSidebarNavigate,
    handleLogout,
    updateClinicForm,
    updateMedicineForm,
    updateInventoryForm,
    handleInventorySelect,
    handleStockSelect,
    handleCreateClinic,
    handleCreateMedicine,
    handleCreateInventory,
    handleConsultStock,
    handleDeleteOwnAccount,
    handleExportDashboardExcel,
    deleteExpiredStatus,
    handleDeleteExpired,
    closeDeleteExpiredStatus,
    closeStatus,
    closeStockStatus,
  } = dashboard;

  const renderDashboard = () => (
    <section className="dashboard-center-panel">
      <div className="dashboard-logo-mark">
        <img src="/Salud_Icono.png" alt="Salud+" />
      </div>
      <h1>Bienvenido administrador</h1>
      <div className="dashboard-divider" />

      <div className="d-grid gap-3">
        <button className="admin-action-row" type="button" onClick={() => navigateToView('admin-metrics')}>
          <span className="admin-action-icon"><i className="bi bi-bar-chart-line-fill" /></span>
          <span>Dashboard mensual</span>
          <i className="bi bi-chevron-right" />
        </button>
        <button className="admin-action-row" type="button" onClick={() => navigateToView('audit-logs')}>
          <span className="admin-action-icon"><i className="bi bi-journal-text" /></span>
          <span>Audit log</span>
          <i className="bi bi-chevron-right" />
        </button>
        <button className="admin-action-row" type="button" onClick={() => navigateToView('create-clinic')}>
          <span className="admin-action-icon"><i className="bi bi-hospital" /></span>
          <span>Crear Clínica</span>
          <i className="bi bi-chevron-right" />
        </button>
        <button className="admin-action-row" type="button" onClick={() => navigateToView('inventory')}>
          <span className="admin-action-icon"><i className="bi bi-clipboard2-pulse" /></span>
          <span>Consultar Inventario</span>
          <i className="bi bi-chevron-right" />
        </button>
        <button className="admin-action-row" type="button" onClick={() => navigateToView('profile')}>
          <span className="admin-action-icon"><i className="bi bi-person-circle" /></span>
          <span>Usuario</span>
          <i className="bi bi-chevron-right" />
        </button>
      </div>
    </section>
  );

  const renderAdminMetrics = () => (
    <section className="admin-page-section admin-metrics-section">
      <button className="admin-back-button" type="button" onClick={() => navigateToView('dashboard')}>
        <i className="bi bi-arrow-left" /> Volver al inicio
      </button>
      <div className="admin-metrics-header">
        <div>
          <h1>Información del mes</h1>
          <p>Resumen mensual de pacientes, afiliaciones, abandonos, turnos e ingresos de la clínica.</p>
        </div>
        <button
          className="admin-export-dashboard-button"
          type="button"
          onClick={handleExportDashboardExcel}
          disabled={isExportingDashboard}
        >
          <i className={`bi ${isExportingDashboard ? 'bi-arrow-repeat' : 'bi-file-earmark-excel-fill'}`} />
          {isExportingDashboard ? 'Generando Excel...' : 'Descargar Excel'}
        </button>
      </div>

      {adminKpis.error && (
        <div className="admin-kpi-error">
          <i className="bi bi-exclamation-triangle-fill" />
          <span>{adminKpis.error}</span>
        </div>
      )}

      <div className="admin-kpi-grid admin-kpi-grid-large">
        <article className="admin-kpi-card">
          <span className="admin-kpi-icon"><i className="bi bi-people-fill" /></span>
          <div>
            <small>Pacientes activos</small>
            <strong>{adminKpis.loading ? '...' : formatMetric(adminKpis.activePatients)}</strong>
          </div>
        </article>
        <article className="admin-kpi-card">
          <span className="admin-kpi-icon"><i className="bi bi-person-plus-fill" /></span>
          <div>
            <small>Afiliaciones del mes</small>
            <strong>{adminKpis.loading ? '...' : formatMetric(adminKpis.monthlyAffiliations)}</strong>
          </div>
        </article>
        <article className="admin-kpi-card">
          <span className="admin-kpi-icon"><i className="bi bi-person-dash-fill" /></span>
          <div>
            <small>Abandonos del mes</small>
            <strong>{adminKpis.loading ? '...' : formatMetric(adminKpis.monthlyAbandonments)}</strong>
          </div>
        </article>
        <article className="admin-kpi-card">
          <span className="admin-kpi-icon"><i className="bi bi-calendar2-check-fill" /></span>
          <div>
            <small>Turnos vs asistencias</small>
            <strong>
              {adminKpis.loading
                ? '...'
                : `${formatMetric(adminKpis.monthlyAppointments)} / ${formatMetric(adminKpis.monthlyAssists)}`}
            </strong>
          </div>
        </article>
        <article className="admin-kpi-card admin-kpi-card-wide">
          <span className="admin-kpi-icon"><i className="bi bi-cash-coin" /></span>
          <div>
            <small>Ingresos monetarios del mes</small>
            <strong>{adminKpis.loading ? '...' : formatPrice(adminKpis.monthlyIncome ?? 0)}</strong>
          </div>
        </article>
      </div>
    </section>
  );

  const renderCreateClinic = () => (
    <section className="admin-page-section">
      <button className="admin-back-button" type="button" onClick={() => navigateToView('dashboard')}>
        <i className="bi bi-arrow-left" /> Volver al inicio
      </button>
      <h1>Crear Clínica</h1>
      <p>Completá los datos de la clínica, cargá medicamentos y configurá el inventario.</p>

      <div className="admin-form-grid">
        <CreateClinicForm
          clinicForm={clinicForm}
          formErrors={formErrors.clinic}
          clinicStatus={clinicStatus}
          onChange={updateClinicForm}
          onSubmit={handleCreateClinic}
        />
        <CreateMedicineForm
          medicineForm={medicineForm}
          formErrors={formErrors.medicine}
          medicineStatus={medicineStatus}
          onChange={updateMedicineForm}
          onSubmit={handleCreateMedicine}
        />
        <CreateInventoryForm
          inventoryForm={inventoryForm}
          formErrors={formErrors.inventory}
          inventoryStatus={inventoryStatus}
          clinicOptions={clinicOptions}
          medicineOptions={medicineOptions}
          openInventorySelect={openInventorySelect}
          onChange={updateInventoryForm}
          onSelect={handleInventorySelect}
          onToggleSelect={setOpenInventorySelect}
          onSubmit={handleCreateInventory}
        />
      </div>
    </section>
  );

  const renderInventory = () => (
    <section className="admin-page-section">
      <button className="admin-back-button" type="button" onClick={() => navigateToView('dashboard')}>
        <i className="bi bi-arrow-left" /> Volver al inicio
      </button>
      <h1>Consultar Inventario</h1>
      <p>Seleccioná la opción que deseás utilizar para consultar la información del inventario.</p>

      <InventoryStockQuery
        clinicOptions={clinicOptions}
        medicineOptions={medicineOptions}
        stockQuery={stockQuery}
        formErrors={formErrors.stock}
        stockResult={stockResult}
        stockStatus={stockStatus}
        openInventorySelect={openInventorySelect}
        onToggleSelect={setOpenInventorySelect}
        onSelect={handleStockSelect}
        onSubmit={handleConsultStock}
        onCloseStatus={closeStockStatus}
        deleteExpiredStatus={deleteExpiredStatus}
        handleDeleteExpired={handleDeleteExpired}
        closeDeleteExpiredStatus={closeDeleteExpiredStatus}
      />

      <div className="admin-info-strip">
        <i className="bi bi-info-circle-fill" />
        <span>Seleccioná una opción para continuar con la consulta deseada.</span>
      </div>
    </section>
  );

  const renderProfile = () => (
    <AdminProfile
      profile={profile}
      onConfigureProfile={() => navigateToView('settings')}
      onDeleteAccount={handleDeleteOwnAccount}
      isDeleting={isDeletingOwnAccount}
      onLogout={handleLogout}
    />
  );

  const renderUserSearch = () => <AdminUserSearch />;

  const renderAuditLogs = () => <AdminAuditLogView onBack={() => navigateToView('dashboard')} />;

  const renderSettings = () => (
    <section className="admin-page-section settings-page-section">
      <button className="admin-back-button" type="button" onClick={() => navigateToView('dashboard')}>
        <i className="bi bi-arrow-left" /> Volver al inicio
      </button>
      <div className="settings-form-shell">
        <UserSettingsForm user={storedUser} accountLabel="administrador" onUserUpdated={setStoredUser} />
      </div>
    </section>
  );

  const renderContent = () => {
    if (currentView === 'create-clinic') {
      return renderCreateClinic();
    }

    if (currentView === 'inventory') {
      return renderInventory();
    }

    if (currentView === 'user-search') {
      return renderUserSearch();
    }

    if (currentView === 'admin-metrics') {
      return renderAdminMetrics();
    }

    if (currentView === 'audit-logs') {
      return renderAuditLogs();
    }

    if (currentView === 'profile') {
      return renderProfile();
    }

    if (currentView === 'settings') {
      return renderSettings();
    }

    return renderDashboard();
  };

  return (
    <div className="d-flex admin-shell dashboard-shell">
      <Sidebar
        onNavigate={handleSidebarNavigate}
        activeItem={currentView === 'create-clinic' ? 'dashboard' : (currentView === 'settings' ? 'profile' : currentView)}
        menuItems={adminMenuItems}
      />
      <div className="admin-main dashboard-main">
        <Header userName={userName} onLogout={handleLogout} onHomeClick={() => navigateToView('dashboard')} />
        <main className="admin-content dashboard-content">
          {status.message && (
            <div className={`alert alert-${status.type} alert-dismissible fade show admin-status`} role="alert">
              {status.message}
              <button className="btn-close" type="button" onClick={closeStatus} aria-label="Cerrar" />
            </div>
          )}
          {renderContent()}
        </main>
      </div>
    </div>
  );
}
