export default function HomeStepsSection({ steps }) {
  return (
    <section className="home-content-band" id="pasos">
      <div className="home-section-heading">
        <span className="home-section-kicker">Cómo afiliarte</span>
        <h2>El proceso es guiado por secretaría</h2>
      </div>

      <div className="home-steps">
        {steps.map((step, index) => (
          <article className="home-step-card" key={step.title}>
            <span className="home-step-number">{index + 1}</span>
            <div className="home-step-icon">
              <i className={`bi ${step.icon}`} />
            </div>
            <h3>{step.title}</h3>
            <p>{step.description}</p>
          </article>
        ))}
      </div>
    </section>
  );
}
