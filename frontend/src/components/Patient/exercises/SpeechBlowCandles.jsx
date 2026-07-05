import { useState } from 'react';

export default function SpeechBlowCandles({ onComplete, onCancel }) {
  const [candles, setCandles] = useState('');
  const [durationSeconds, setDurationSeconds] = useState('');

  const canSubmit = Number(candles) > 0 && Number(durationSeconds) > 0;

  const onlyInteger = (value) => value.replace(/\D/g, '');

  const handleSubmit = (event) => {
    event.preventDefault();
    if (!canSubmit) return;
    onComplete(JSON.stringify({
      candles: Number(candles),
      durationSeconds: Number(durationSeconds),
    }));
  };

  return (
    <form className="d-flex flex-column gap-3" onSubmit={handleSubmit}>
      <p className="text-muted mb-0">Registrá cuántos soplidos controlados lograste hacer y cuánto duró cada intento.</p>
      <div>
        <label className="form-label fw-semibold text-secondary small">Velitas sopladas</label>
        <input
          type="number"
          min="1"
          step="1"
          inputMode="numeric"
          className="form-control bg-light"
          value={candles}
          onChange={(event) => setCandles(onlyInteger(event.target.value))}
          placeholder="Cantidad de velitas"
        />
      </div>
      <div>
        <label className="form-label fw-semibold text-secondary small">Duración del soplido</label>
        <input
          type="number"
          min="1"
          step="1"
          inputMode="numeric"
          className="form-control bg-light"
          value={durationSeconds}
          onChange={(event) => setDurationSeconds(onlyInteger(event.target.value))}
          placeholder="Segundos"
        />
      </div>
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="submit" disabled={!canSubmit}>Completar</button>
      </div>
    </form>
  );
}
