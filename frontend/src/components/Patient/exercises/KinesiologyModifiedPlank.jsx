import { useEffect, useState } from 'react';

export default function KinesiologyModifiedPlank({ onComplete, onCancel }) {
  const [seconds, setSeconds] = useState(0);
  const [isRunning, setIsRunning] = useState(false);
  const progress = Math.min((seconds / 60) * 100, 100);

  useEffect(() => {
    if (!isRunning) return undefined;
    const timerId = window.setInterval(() => {
      setSeconds((current) => current + 1);
    }, 1000);
    return () => window.clearInterval(timerId);
  }, [isRunning]);

  const handleSubmit = () => {
    if (seconds <= 0) return;
    onComplete(JSON.stringify({ seconds }));
  };

  return (
    <div className="d-flex flex-column gap-3">
      <p className="text-muted mb-0">Cronometrá cuánto mantenés la plancha frontal modificada con rodillas apoyadas.</p>
      <div className="text-center bg-light border rounded-4 p-4">
        <span className="text-secondary small fw-semibold text-uppercase">Tiempo</span>
        <h3 className="fw-bold mb-3">{seconds}s</h3>
        <div className="progress">
          <div
            className="progress-bar bg-success"
            role="progressbar"
            style={{ width: `${progress}%` }}
            aria-valuenow={progress}
            aria-valuemin="0"
            aria-valuemax="100"
          />
        </div>
      </div>
      <div className="d-flex gap-2 justify-content-center flex-wrap">
        <button className="btn btn-outline-success" type="button" onClick={() => setIsRunning(true)} disabled={isRunning}>Iniciar</button>
        <button className="btn btn-outline-warning" type="button" onClick={() => setIsRunning(false)} disabled={!isRunning}>Detener</button>
        <button className="btn btn-outline-secondary" type="button" onClick={() => { setSeconds(0); setIsRunning(false); }}>Reiniciar</button>
      </div>
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="button" disabled={seconds <= 0} onClick={handleSubmit}>Completar</button>
      </div>
    </div>
  );
}
