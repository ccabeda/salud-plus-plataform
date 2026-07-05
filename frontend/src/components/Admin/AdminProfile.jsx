export default function AdminProfile({ profile, onConfigureProfile, onLogout }) {
  return (
    <section className="dashboard-center-panel dashboard-profile-panel">
      <div className="dashboard-logo-mark">
        <i className="bi bi-person-circle" />
      </div>
      <h1>Usuario administrador</h1>
      <div className="dashboard-divider" />
      <dl className="dashboard-profile-list">
        <div>
          <dt>Nombre</dt>
          <dd>{`${profile.name} ${profile.surname}`.trim()}</dd>
        </div>
        <div>
          <dt>Email</dt>
          <dd>{profile.email}</dd>
        </div>
        <div>
          <dt>Rol</dt>
          <dd>Administrador</dd>
        </div>
      </dl>
      <button className="btn btn-salud dashboard-submit-button" type="button" onClick={onConfigureProfile}>Configurar perfil</button>
      <button className="btn btn-outline-secondary dashboard-submit-button" type="button" onClick={onLogout}>Cerrar sesion</button>
    </section>
  );
}
