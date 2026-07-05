import { useState } from 'react';

function onlyDigits(value) {
  return value.replace(/\D/g, '');
}

const sideOptions = [
  { value: 'left', label: 'Izquierdo' },
  { value: 'right', label: 'Derecho' },
  { value: 'both', label: 'Ambos' },
];

export default function KinesiologyShoulderExternalRotation({ onComplete, onCancel }) {
  const [repetitions, setRepetitions] = useState('');
  const [side, setSide] = useState('both');
  const [resistance, setResistance] = useState('');
  const repetitionsValue = Number(repetitions);
  const canSubmit = repetitionsValue > 0 && side;

  const handleSubmit = (event) => {
    event.preventDefault();
    if (!canSubmit) return;
    onComplete(JSON.stringify({ repetitions: repetitionsValue, side, resistance: resistance.trim() }));
  };

  return (
    <form className="d-flex flex-column gap-3" onSubmit={handleSubmit}>
      <p className="text-muted mb-0">Registrá las repeticiones de rotación externa de hombro con banda elástica.</p>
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
      <div>
        <span className="form-label fw-semibold text-secondary small d-block">Lado</span>
        <div className="d-flex gap-2 flex-wrap">
          {sideOptions.map((option) => (
            <button
              key={option.value}
              className={`btn rounded-pill px-3 ${side === option.value ? 'btn-salud' : 'btn-outline-secondary'}`}
              type="button"
              onClick={() => setSide(option.value)}
            >
              {option.label}
            </button>
          ))}
        </div>
      </div>
      <div>
        <label className="form-label fw-semibold text-secondary small">Nivel de resistencia</label>
        <input
          type="text"
          className="form-control bg-light"
          value={resistance}
          onChange={(event) => setResistance(event.target.value)}
          placeholder="Opcional"
        />
      </div>
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="submit" disabled={!canSubmit}>Completar</button>
      </div>
    </form>
  );
}
