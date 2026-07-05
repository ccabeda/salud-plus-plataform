export default function HomeHero() {
  return (
    <section className="home-hero">
      <div className="home-hero-content">
        <span className="home-eyebrow">Afiliación a clínica</span>
        <h1 className="home-title">Salud+</h1>
        <p className="home-subtitle">
          Para cuidar tus datos y mantener tu historia clínica ordenada, el alta de pacientes la realiza una secretaria en la clínica.
        </p>
        <div className="home-actions">
          <a className="btn home-login-action" href="/login">
            <i className="bi bi-box-arrow-in-right" />
            Iniciar sesión
          </a>
          <a className="btn btn-light home-primary-action" href="#pasos">
            <i className="bi bi-arrow-down-circle" />
            Ver pasos
          </a>
          <a className="btn home-secondary-action" href="#documentacion">
            Documentación
          </a>
          <a className="btn home-secondary-action" href="#virtual">
            Afiliación virtual
          </a>
        </div>
      </div>
    </section>
  );
}
