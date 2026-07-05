import { useEffect, useState } from 'react';

function onlyDigits(value) {
  return value.replace(/\D/g, '');
}

export default function KinesiologyGluteBridge({ onComplete, onCancel }) {
  const [repetitions, setRepetitions] = useState('');
  const [holdSeconds, setHoldSeconds] = useState(0);
  const [isRunning, setIsRunning] = useState(false);
  const repetitionsValue = Number(repetitions);
  const canSubmit = Number.isInteger(repetitionsValue) && repetitionsValue > 0 && holdSeconds > 0;

  useEffect(() => {
    if (!isRunning) return undefined;
    const timerId = window.setInterval(() => {
      setHoldSeconds((current) => current + 1);
    }, 1000);
    return () => window.clearInterval(timerId);
  }, [isRunning]);

  const handleSubmit = (event) => {
    event.preventDefault();
    if (!canSubmit) return;
    onComplete(JSON.stringify({ repetitions: repetitionsValue, holdSeconds }));
  };

  return (
    <form className="d-flex flex-column gap-3" onSubmit={handleSubmit}>
      <p className="text-muted mb-0">Realizá puente de glúteos, registrando repeticiones y tiempo de mantención.</p>
      <div>
        <label className="form-label fw-semibold text-secondary small">Repeticiones</label>
        <input
          type="text"
          className="form-control bg-light"
          inputMode="numeric"
          value={repetitions}
          onChange={(event) => setRepetitions(onlyDigits(event.target.value))}
          placeholder="Cantidad realizada"
        />
      </div>
      <div className="text-center bg-light border rounded-4 p-4">
        <span className="text-secondary small fw-semibold text-uppercase">Mantención</span>
        <h3 className="fw-bold mb-0">{holdSeconds}s</h3>
      </div>
      <div className="d-flex gap-2 justify-content-center flex-wrap">
        <button className="btn btn-outline-success" type="button" onClick={() => setIsRunning(true)} disabled={isRunning}>Iniciar</button>
        <button className="btn btn-outline-warning" type="button" onClick={() => setIsRunning(false)} disabled={!isRunning}>Detener</button>
        <button className="btn btn-outline-secondary" type="button" onClick={() => { setHoldSeconds(0); setIsRunning(false); }}>Reiniciar</button>
      </div>
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="submit" disabled={!canSubmit}>Completar</button>
      </div>
    </form>
  );
}
