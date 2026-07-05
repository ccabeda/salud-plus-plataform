import { useState } from 'react';

function onlyDigits(value) {
  return value.replace(/\D/g, '');
}

export default function KinesiologyTipToeHeelWalk({ onComplete, onCancel }) {
  const [walkType, setWalkType] = useState('');
  const [steps, setSteps] = useState('');
  const stepsValue = Number(steps);
  const canSubmit = walkType && stepsValue > 0;

  const handleSubmit = (event) => {
    event.preventDefault();
    if (!canSubmit) return;
    const tipToe = walkType === 'tipToe';
    const heel = walkType === 'heel';
    onComplete(JSON.stringify({ tipToe, heel, steps: stepsValue }));
  };

  return (
    <form className="d-flex flex-column gap-3" onSubmit={handleSubmit}>
      <p className="text-muted mb-0">Marcá qué caminata realizaste y registrá los pasos aproximados.</p>
      <div>
        <span className="form-label fw-semibold text-secondary small d-block">Tipo de caminata</span>
        <div className="d-flex gap-2 flex-wrap">
          <button
            className={`btn rounded-pill px-3 ${walkType === 'tipToe' ? 'btn-salud' : 'btn-outline-secondary'}`}
            type="button"
            onClick={() => setWalkType('tipToe')}
          >
            Caminata en punta
          </button>
          <button
            className={`btn rounded-pill px-3 ${walkType === 'heel' ? 'btn-salud' : 'btn-outline-secondary'}`}
            type="button"
            onClick={() => setWalkType('heel')}
          >
            Caminata en talón
          </button>
        </div>
      </div>
      <div>
        <label className="form-label fw-semibold text-secondary small">Pasos aproximados</label>
        <input
          type="text"
          className="form-control bg-light"
          inputMode="numeric"
          value={steps}
          onChange={(event) => setSteps(onlyDigits(event.target.value))}
          placeholder="Cantidad de pasos"
        />
      </div>
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="submit" disabled={!canSubmit}>Completar</button>
      </div>
    </form>
  );
}
