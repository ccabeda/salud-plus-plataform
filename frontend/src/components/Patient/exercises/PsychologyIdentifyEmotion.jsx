import { useMemo, useState } from 'react';

function resolveEmotions(configuration) {
  const items = Array.isArray(configuration?.items) ? configuration.items : [];
  return items
    .map((item) => ({
      value: item?.value,
      emoji: item?.emoji,
      label: item?.label,
    }))
    .filter((item) => item.value && item.emoji && item.label);
}

export default function PsychologyIdentifyEmotion({ onComplete, onCancel, configuration }) {
  const emotions = useMemo(() => resolveEmotions(configuration), [configuration]);
  const [selectedEmotion, setSelectedEmotion] = useState(null);
  const [reason, setReason] = useState('');
  const canSubmit = Boolean(selectedEmotion) && reason.trim().length > 0;

  if (!emotions.length) {
    return (
      <div className="alert alert-warning mb-0">
        Este ejercicio no tiene emociones configuradas.
      </div>
    );
  }

  const handleSubmit = (event) => {
    event.preventDefault();
    if (!canSubmit) return;

    onComplete(JSON.stringify({
      assignedContent: emotions,
      emotion: selectedEmotion,
      reason: reason.trim(),
    }));
  };

  return (
    <form className="d-flex flex-column gap-4" onSubmit={handleSubmit}>
      <p className="text-muted mb-0">Elegí la emoción que más represente cómo te sentís y escribí el motivo.</p>

      <div className="d-flex justify-content-center gap-3 flex-wrap">
        {emotions.map((emotion) => {
          const isSelected = selectedEmotion?.value === emotion.value;

          return (
            <button
              key={emotion.value}
              type="button"
              className={`btn border rounded-4 px-3 py-3 ${isSelected ? 'btn-salud text-white' : 'btn-light'}`}
              onClick={() => setSelectedEmotion(emotion)}
              aria-label={emotion.label}
              title={emotion.label}
            >
              <span className="fs-2 d-block">{emotion.emoji}</span>
              <span className="small fw-semibold">{emotion.label}</span>
            </button>
          );
        })}
      </div>

      <div>
        <label className="form-label fw-semibold text-secondary small">Motivo</label>
        <textarea
          className="form-control bg-light"
          rows={4}
          value={reason}
          onChange={(event) => setReason(event.target.value)}
          placeholder="Contá brevemente por qué elegiste esa emoción"
        />
      </div>

      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="submit" disabled={!canSubmit}>Completar</button>
      </div>
    </form>
  );
}
