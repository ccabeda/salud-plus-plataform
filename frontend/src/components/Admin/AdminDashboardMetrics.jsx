import useAdminDashboardMetrics from '../../hooks/useAdminDashboardMetrics';

const today = new Date();

export default function AdminDashboardMetrics() {
  const { metrics, loading, error } = useAdminDashboardMetrics(
    today.getFullYear(),
    today.getMonth() + 1,
  );

  if (loading) {
    return (
      <section className="admin-page-section">
        <h1>KPIs del mes</h1>
        <p className="text-muted mt-2 mb-3">Cargando indicadores...</p>
      </section>
    );
  }

  const { abandonments, appointments } = metrics;

  return (
    <section className="admin-page-section">
      <h1>KPIs del mes</h1>
      <p className="text-muted mt-2 mb-3">
        Indicadores de {today.toLocaleString('es-AR', { month: 'long', year: 'numeric' })}
      </p>

      {error && (
        <div className="admin-kpi-error">
          <i className="bi bi-exclamation-triangle-fill" />
          <span>{error}</span>
        </div>
      )}

      <div className="admin-kpi-grid">
        <div className="admin-kpi-card">
          <span className="admin-kpi-icon"><i className="bi bi-person-x-fill" /></span>
          <div>
            <small>Abandonos</small>
            <strong>{abandonments?.abandonmentCount ?? 0}</strong>
          </div>
        </div>

        <div className="admin-kpi-card">
          <span className="admin-kpi-icon"><i className="bi bi-calendar-check-fill" /></span>
          <div>
            <small>Turnos / Asistencias</small>
            <strong>
              {appointments?.appointmentCount ?? 0}
              <span className="text-muted" style={{ fontSize: '1rem', fontWeight: 700 }}>
                {' / '}{appointments?.assistanceCount ?? 0}
              </span>
            </strong>
          </div>
        </div>
      </div>
    </section>
  );
}
