import { useState } from 'react';

const feelings = ['fácil', 'medio', 'difícil'];

export default function SpeechDiaphragmaticBreathing({ onComplete, onCancel }) {
  const [repetitions, setRepetitions] = useState('');
  const [feeling, setFeeling] = useState('');

  const canSubmit = Number(repetitions) > 0 && feeling;
  const onlyInteger = (value) => value.replace(/\D/g, '');

  const handleSubmit = (event) => {
    event.preventDefault();
    if (!canSubmit) return;
    onComplete(JSON.stringify({
      repetitions: Number(repetitions),
      feeling,
    }));
  };

  return (
    <form className="d-flex flex-column gap-3" onSubmit={handleSubmit}>
      <p className="text-muted mb-0">Practicá respiración diafragmática y registrá cómo te resultó.</p>
      <div>
        <label className="form-label fw-semibold text-secondary small">Cantidad de respiraciones</label>
        <input
          type="number"
          min="1"
          step="1"
          inputMode="numeric"
          className="form-control bg-light"
          value={repetitions}
          onChange={(event) => setRepetitions(onlyInteger(event.target.value))}
          placeholder="Repeticiones"
        />
      </div>
      <div>
        <label className="form-label fw-semibold text-secondary small">Cómo se sintió</label>
        <div className="d-flex gap-2 flex-wrap">
          {feelings.map((option) => (
            <button
              key={option}
              type="button"
              className={`btn rounded-pill px-3 ${feeling === option ? 'btn-salud' : 'btn-outline-secondary'}`}
              onClick={() => setFeeling(option)}
            >
              {option}
            </button>
          ))}
        </div>
      </div>
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="submit" disabled={!canSubmit}>Completar</button>
      </div>
    </form>
  );
}
