import { useEffect, useState } from 'react';

const jarOptions = ['Chico', 'Mediano', 'Grande', 'Tapa difícil'];

export default function OTOpenCloseJars({ onComplete, onCancel }) {
  const [jars, setJars] = useState(() => jarOptions.map((size) => ({ size, opened: false, closed: false })));
  const [totalSeconds, setTotalSeconds] = useState(0);
  const [isRunning, setIsRunning] = useState(false);
  const canSubmit = totalSeconds > 0 && jars.some((jar) => jar.opened || jar.closed);

  useEffect(() => {
    if (!isRunning) return undefined;
    const timerId = window.setInterval(() => setTotalSeconds((current) => current + 1), 1000);
    return () => window.clearInterval(timerId);
  }, [isRunning]);

  const updateJar = (index, field, value) => {
    setJars((currentJars) => currentJars.map((jar, jarIndex) => (
      jarIndex === index ? { ...jar, [field]: value } : jar
    )));
  };

  const handleSubmit = () => {
    if (!canSubmit) return;
    onComplete(JSON.stringify({ jars, totalSeconds }));
  };

  return (
    <div className="d-flex flex-column gap-3">
      <p className="text-muted mb-0">Practicá abrir y cerrar frascos de distintas dificultades.</p>
      <div className="text-center bg-light border rounded-4 p-4">
        <span className="text-secondary small fw-semibold text-uppercase">Tiempo total</span>
        <h3 className="fw-bold mb-0">{totalSeconds}s</h3>
      </div>
      <div className="d-flex gap-2 justify-content-center flex-wrap">
        <button className="btn btn-outline-success" type="button" onClick={() => setIsRunning(true)} disabled={isRunning}>Iniciar</button>
        <button className="btn btn-outline-warning" type="button" onClick={() => setIsRunning(false)} disabled={!isRunning}>Detener</button>
        <button className="btn btn-outline-secondary" type="button" onClick={() => { setTotalSeconds(0); setIsRunning(false); }}>Reiniciar</button>
      </div>
      <div className="d-flex flex-column gap-2">
        {jars.map((jar, index) => (
          <div className="bg-light border rounded-4 p-3" key={jar.size}>
            <div className="fw-semibold text-secondary mb-2">{jar.size}</div>
            <div className="d-flex gap-3 flex-wrap">
              <label className="form-check mb-0">
                <input className="form-check-input" type="checkbox" checked={jar.opened} onChange={(event) => updateJar(index, 'opened', event.target.checked)} />
                <span className="form-check-label">Abierto</span>
              </label>
              <label className="form-check mb-0">
                <input className="form-check-input" type="checkbox" checked={jar.closed} onChange={(event) => updateJar(index, 'closed', event.target.checked)} />
                <span className="form-check-label">Cerrado</span>
              </label>
            </div>
          </div>
        ))}
      </div>
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="button" disabled={!canSubmit} onClick={handleSubmit}>Completar</button>
      </div>
    </div>
  );
}
