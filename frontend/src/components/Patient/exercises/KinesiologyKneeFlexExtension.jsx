import { useState } from 'react';

function onlyDigits(value) {
  return value.replace(/\D/g, '');
}

export default function KinesiologyKneeFlexExtension({ onComplete, onCancel }) {
  const [repetitions, setRepetitions] = useState('');
  const repetitionsValue = Number(repetitions);
  const canSubmit = Number.isInteger(repetitionsValue) && repetitionsValue > 0;

  const handleSubmit = (event) => {
    event.preventDefault();
    if (!canSubmit) return;
    onComplete(JSON.stringify({ repetitions: repetitionsValue }));
  };

  return (
    <form className="d-flex flex-column gap-3" onSubmit={handleSubmit}>
      <p className="text-muted mb-0">Realizá flexo-extensiones de rodilla sentado y registrá cuántas repeticiones hiciste.</p>
      <div>
        <label className="form-label fw-semibold text-secondary small">Repeticiones</label>
        <input
          type="number"
          className="form-control bg-light"
          min="1"
          step="1"
          inputMode="numeric"
          value={repetitions}
          onChange={(event) => setRepetitions(onlyDigits(event.target.value))}
          placeholder="Cantidad realizada"
        />
      </div>
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="submit" disabled={!canSubmit}>Completar</button>
      </div>
    </form>
  );
}
