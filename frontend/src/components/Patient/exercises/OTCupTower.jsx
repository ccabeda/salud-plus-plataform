import { useEffect, useState } from 'react';

function onlyDigits(value) {
  return value.replace(/\D/g, '');
}

export default function OTCupTower({ onComplete, onCancel }) {
  const [seconds, setSeconds] = useState(0);
  const [cups, setCups] = useState('');
  const [fell, setFell] = useState(false);
  const [isRunning, setIsRunning] = useState(false);
  const cupsValue = Number(cups);
  const canSubmit = seconds > 0 && cupsValue > 0;

  useEffect(() => {
    if (!isRunning) return undefined;
    const timerId = window.setInterval(() => setSeconds((current) => current + 1), 1000);
    return () => window.clearInterval(timerId);
  }, [isRunning]);

  const handleSubmit = (event) => {
    event.preventDefault();
    if (!canSubmit) return;
    onComplete(JSON.stringify({ seconds, cups: cupsValue, fell }));
  };

  return (
    <form className="d-flex flex-column gap-3" onSubmit={handleSubmit}>
      <p className="text-muted mb-0">Apilá vasos en torre y registrá el tiempo y cantidad usada.</p>
      <div className="text-center bg-light border rounded-4 p-4">
        <span className="text-secondary small fw-semibold text-uppercase">Tiempo</span>
        <h3 className="fw-bold mb-0">{seconds}s</h3>
      </div>
      <div className="d-flex gap-2 justify-content-center flex-wrap">
        <button className="btn btn-outline-success" type="button" onClick={() => setIsRunning(true)} disabled={isRunning}>Iniciar</button>
        <button className="btn btn-outline-warning" type="button" onClick={() => setIsRunning(false)} disabled={!isRunning}>Detener</button>
        <button className="btn btn-outline-secondary" type="button" onClick={() => { setSeconds(0); setIsRunning(false); }}>Reiniciar</button>
      </div>
      <div>
        <label className="form-label fw-semibold text-secondary small">Cantidad de vasos</label>
        <input className="form-control bg-light" type="text" inputMode="numeric" value={cups} onChange={(event) => setCups(onlyDigits(event.target.value))} />
      </div>
      <label className="form-check">
        <input className="form-check-input" type="checkbox" checked={fell} onChange={(event) => setFell(event.target.checked)} />
        <span className="form-check-label">Se cayó la torre</span>
      </label>
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="submit" disabled={!canSubmit}>Completar</button>
      </div>
    </form>
  );
}
