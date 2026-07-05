import { useState } from 'react';

export default function PsychologyFreeTextResponse({ onComplete, onCancel, configuration }) {
  const [details, setDetails] = useState('');
  const prompt = configuration?.prompt;
  const placeholder = configuration?.placeholder || 'Tu respuesta...';
  const minLength = Number(configuration?.minLength) || 1;
  const canSubmit = details.trim().length >= minLength;

  if (!prompt) {
    return (
      <div className="alert alert-warning mb-0">
        Este ejercicio no tiene consigna configurada.
      </div>
    );
  }

  const handleSubmit = (event) => {
    event.preventDefault();
    if (!canSubmit) return;
    onComplete(JSON.stringify({
      assignedContent: { prompt },
      text: details.trim(),
    }));
  };

  return (
    <form className="d-flex flex-column gap-3" onSubmit={handleSubmit}>
      <label className="form-label fw-semibold text-secondary mb-0">{prompt}</label>
      <textarea
        className="form-control bg-light"
        rows={8}
        value={details}
        onChange={(event) => setDetails(event.target.value)}
        placeholder={placeholder}
      />
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="submit" disabled={!canSubmit}>Guardar en mi diario</button>
      </div>
    </form>
  );
}
