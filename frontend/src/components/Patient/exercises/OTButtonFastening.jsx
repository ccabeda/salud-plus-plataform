import { useEffect, useState } from 'react';

function useStopwatch() {
  const [seconds, setSeconds] = useState(0);
  const [isRunning, setIsRunning] = useState(false);

  useEffect(() => {
    if (!isRunning) return undefined;
    const timerId = window.setInterval(() => {
      setSeconds((current) => current + 1);
    }, 1000);
    return () => window.clearInterval(timerId);
  }, [isRunning]);

  return { seconds, isRunning, start: () => setIsRunning(true), stop: () => setIsRunning(false), reset: () => { setSeconds(0); setIsRunning(false); } };
}

export default function OTButtonFastening({ onComplete, onCancel }) {
  const buttonTimer = useStopwatch();
  const unbuttonTimer = useStopwatch();
  const canSubmit = buttonTimer.seconds > 0 && unbuttonTimer.seconds > 0;

  const handleSubmit = () => {
    if (!canSubmit) return;
    onComplete(JSON.stringify({ buttonSeconds: buttonTimer.seconds, unbuttonSeconds: unbuttonTimer.seconds }));
  };

  const renderTimer = (label, timer) => (
    <div className="bg-light border rounded-4 p-3">
      <div className="d-flex justify-content-between align-items-center mb-2">
        <span className="fw-semibold text-secondary">{label}</span>
        <span className="badge bg-success-subtle text-success">{timer.seconds}s</span>
      </div>
      <div className="d-flex gap-2 flex-wrap">
        <button className="btn btn-outline-success btn-sm" type="button" onClick={timer.start} disabled={timer.isRunning}>Iniciar</button>
        <button className="btn btn-outline-warning btn-sm" type="button" onClick={timer.stop} disabled={!timer.isRunning}>Detener</button>
        <button className="btn btn-outline-secondary btn-sm" type="button" onClick={timer.reset}>Reiniciar</button>
      </div>
    </div>
  );

  return (
    <div className="d-flex flex-column gap-3">
      <p className="text-muted mb-0">Cronometrá cuánto tardás en abrochar y desabrochar botones.</p>
      {renderTimer('Abrochar', buttonTimer)}
      {renderTimer('Desabrochar', unbuttonTimer)}
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="button" disabled={!canSubmit} onClick={handleSubmit}>Completar</button>
      </div>
    </div>
  );
}
