import { useEffect, useState } from 'react';

function onlyDigits(value) {
  return value.replace(/\D/g, '');
}

export default function KinesiologyQuadricepsIsometric({ onComplete, onCancel }) {
  const [seconds, setSeconds] = useState(0);
  const [manualSeconds, setManualSeconds] = useState('');
  const [isRunning, setIsRunning] = useState(false);
  const selectedSeconds = Number(manualSeconds || seconds);
  const canSubmit = Number.isInteger(selectedSeconds) && selectedSeconds > 0;

  useEffect(() => {
    if (!isRunning) return undefined;
    const timerId = window.setInterval(() => {
      setSeconds((current) => current + 1);
    }, 1000);
    return () => window.clearInterval(timerId);
  }, [isRunning]);

  const handleSubmit = () => {
    if (!canSubmit) return;
    onComplete(JSON.stringify({ seconds: selectedSeconds }));
  };

  return (
    <div className="d-flex flex-column gap-3">
      <p className="text-muted mb-0">Mantené la contracción isométrica de cuádriceps y registrá el tiempo logrado.</p>
      <div className="text-center bg-light border rounded-4 p-4">
        <span className="text-secondary small fw-semibold text-uppercase">Tiempo</span>
        <h3 className="fw-bold mb-0">{seconds}s</h3>
      </div>
      <div className="d-flex gap-2 justify-content-center flex-wrap">
        <button className="btn btn-outline-success" type="button" onClick={() => setIsRunning(true)} disabled={isRunning}>Iniciar</button>
        <button className="btn btn-outline-warning" type="button" onClick={() => setIsRunning(false)} disabled={!isRunning}>Detener</button>
        <button className="btn btn-outline-secondary" type="button" onClick={() => { setSeconds(0); setManualSeconds(''); setIsRunning(false); }}>Reiniciar</button>
      </div>
      <div>
        <label className="form-label fw-semibold text-secondary small">Corregir segundos</label>
        <input
          type="text"
          className="form-control bg-light"
          inputMode="numeric"
          value={manualSeconds}
          onChange={(event) => setManualSeconds(onlyDigits(event.target.value))}
          placeholder="Opcional"
        />
      </div>
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="button" disabled={!canSubmit} onClick={handleSubmit}>Completar</button>
      </div>
    </div>
  );
}
