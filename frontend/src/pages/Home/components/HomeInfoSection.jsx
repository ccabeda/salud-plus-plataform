export default function HomeInfoSection({ requiredDocuments }) {
  return (
    <section className="home-info-layout" id="documentacion">
      <div className="home-info-panel">
        <span className="home-section-kicker">Antes de ir</span>
        <h2>Prepará la documentación</h2>
        <p>
          Llevar estos datos acelera el alta y evita errores al crear tu usuario dentro del sistema.
        </p>
        <ul className="home-doc-list">
          {requiredDocuments.map((document) => (
            <li key={document}>
              <i className="bi bi-check2-circle" />
              {document}
            </li>
          ))}
        </ul>
      </div>

      <aside className="home-note-panel">
        <i className="bi bi-info-circle" />
        <h3>Importante</h3>
        <p>
          Los pacientes no se registran solos desde el portal. Una secretaria crea tu cuenta para asociarte correctamente con la clínica.
        </p>
      </aside>
    </section>
  );
}
