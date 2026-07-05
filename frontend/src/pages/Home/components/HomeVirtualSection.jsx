export default function HomeVirtualSection({ virtualOptions, onVirtualAction }) {
  return (
    <section className="home-virtual-band" id="virtual">
      <div className="home-section-heading">
        <span className="home-section-kicker">Opción virtual</span>
        <h2>También podés iniciar el trámite a distancia</h2>
        <p>
          Si no podés acercarte en el momento, una secretaria puede orientarte por videollamada o por un canal de contacto.
        </p>
      </div>

      <div className="home-virtual-options">
        {virtualOptions.map((option) => (
          <article className="home-virtual-card" key={option.title}>
            <div className="home-step-icon">
              <i className={`bi ${option.icon}`} />
            </div>
            <h3>{option.title}</h3>
            <p>{option.description}</p>
            <button className="btn home-virtual-action" type="button" onClick={() => onVirtualAction(option)}>
              {option.action}
            </button>
          </article>
        ))}
      </div>

      <div className="home-contact-strip">
        <div>
          <span>Atención de secretaría</span>
          <strong>Lunes a viernes de 8:00 a 18:00</strong>
        </div>
        <div>
          <span>Respuesta estimada</span>
          <strong>Dentro del día hábil</strong>
        </div>
        <div>
          <span>Modalidad</span>
          <strong>Virtual o presencial</strong>
        </div>
      </div>
    </section>
  );
}
