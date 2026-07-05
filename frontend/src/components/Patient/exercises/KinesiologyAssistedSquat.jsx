import { useState } from 'react';

function onlyDigits(value) {
  return value.replace(/\D/g, '');
}

export default function KinesiologyAssistedSquat({ onComplete, onCancel }) {
  const [repetitions, setRepetitions] = useState('');
  const [sets, setSets] = useState('');
  const repetitionsValue = Number(repetitions);
  const setsValue = Number(sets);
  const canSubmit = repetitionsValue > 0 && setsValue > 0;

  const handleSubmit = (event) => {
    event.preventDefault();
    if (!canSubmit) return;
    onComplete(JSON.stringify({ repetitions: repetitionsValue, sets: setsValue }));
  };

  return (
    <form className="d-flex flex-column gap-3" onSubmit={handleSubmit}>
      <p className="text-muted mb-0">Contá cuántas sentadillas asistidas con silla realizaste.</p>
      <div>
        <label className="form-label fw-semibold text-secondary small">Repeticiones</label>
        <input
          type="text"
          className="form-control bg-light"
          inputMode="numeric"
          value={repetitions}
          onChange={(event) => setRepetitions(onlyDigits(event.target.value))}
          placeholder="Repeticiones por serie"
        />
      </div>
      <div>
        <label className="form-label fw-semibold text-secondary small">Series</label>
        <input
          type="text"
          className="form-control bg-light"
          inputMode="numeric"
          value={sets}
          onChange={(event) => setSets(onlyDigits(event.target.value))}
          placeholder="Cantidad de series"
        />
      </div>
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="submit" disabled={!canSubmit}>Completar</button>
      </div>
    </form>
  );
}
