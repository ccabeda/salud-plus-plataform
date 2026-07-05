import { useEffect, useState } from 'react';

const toolOptions = [
  { value: 'cuchara', label: 'Cuchara' },
  { value: 'pinza', label: 'Pinza' },
  { value: 'mano', label: 'Mano' },
];

export default function OTTransferGrains({ onComplete, onCancel }) {
  const [seconds, setSeconds] = useState(0);
  const [spilled, setSpilled] = useState(false);
  const [tool, setTool] = useState('cuchara');
  const [isRunning, setIsRunning] = useState(false);

  useEffect(() => {
    if (!isRunning) return undefined;
    const timerId = window.setInterval(() => setSeconds((current) => current + 1), 1000);
    return () => window.clearInterval(timerId);
  }, [isRunning]);

  const handleSubmit = () => {
    if (seconds <= 0) return;
    onComplete(JSON.stringify({ seconds, spilled, tool }));
  };

  return (
    <div className="d-flex flex-column gap-3">
      <p className="text-muted mb-0">Trasvasá arroz o porotos entre recipientes y registrá cómo te fue.</p>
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
        <span className="form-label fw-semibold text-secondary small d-block">Herramienta usada</span>
        <div className="d-flex gap-2 flex-wrap">
          {toolOptions.map((option) => (
            <button key={option.value} className={`btn rounded-pill px-3 ${tool === option.value ? 'btn-salud' : 'btn-outline-secondary'}`} type="button" onClick={() => setTool(option.value)}>
              {option.label}
            </button>
          ))}
        </div>
      </div>
      <label className="form-check">
        <input className="form-check-input" type="checkbox" checked={spilled} onChange={(event) => setSpilled(event.target.checked)} />
        <span className="form-check-label">Se derramó contenido</span>
      </label>
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="button" disabled={seconds <= 0} onClick={handleSubmit}>Completar</button>
      </div>
    </div>
  );
}
