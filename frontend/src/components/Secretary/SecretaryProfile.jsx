export default function SecretaryProfile({ storedUser, onConfigureProfile, onLogout }) {
  return (
    <section className="dashboard-center-panel dashboard-profile-panel">
      <div className="dashboard-logo-mark">
        <i className="bi bi-person-circle" />
      </div>
      <h1>Datos de la secretaria</h1>
      <div className="dashboard-divider" />
      <dl className="dashboard-profile-list">
        <div>
          <dt>Nombre</dt>
          <dd>{`${storedUser?.name ?? ''} ${storedUser?.surname ?? ''}`.trim() || 'Secretaria'}</dd>
        </div>
        <div>
          <dt>Email</dt>
          <dd>{storedUser?.email ?? 'Sin email registrado'}</dd>
        </div>
        <div>
          <dt>Rol</dt>
          <dd>Secretaria</dd>
        </div>
      </dl>
      <button className="btn btn-salud dashboard-submit-button" type="button" onClick={onConfigureProfile}>Configurar perfil</button>
      <button className="btn btn-outline-secondary dashboard-submit-button" type="button" onClick={onLogout}>Cerrar sesión</button>
    </section>
  );
}
