export default function DoctorProfile({ userName, user, onConfigureProfile, onLogout }) {
  return (
    <section className="dashboard-center-panel dashboard-profile-panel">
      <div className="dashboard-logo-mark">
        <i className="bi bi-person-circle" />
      </div>
      <h1>Datos del profesional</h1>
      <div className="dashboard-divider" />
      <dl className="dashboard-profile-list">
        <div>
          <dt>Nombre</dt>
          <dd>{userName}</dd>
        </div>
        <div>
          <dt>Email</dt>
          <dd>{user?.email || 'Sin email registrado'}</dd>
        </div>
        <div>
          <dt>Rol</dt>
          <dd>Profesional</dd>
        </div>
      </dl>
      <button className="btn btn-salud dashboard-submit-button" type="button" onClick={onConfigureProfile}>Configurar perfil</button>
      <button className="btn btn-outline-secondary dashboard-submit-button" type="button" onClick={onLogout}>Cerrar sesión</button>
    </section>
  );
}
