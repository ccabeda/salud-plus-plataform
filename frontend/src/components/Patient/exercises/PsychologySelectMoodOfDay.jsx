import { useState } from 'react';

function resolveMoods(configuration) {
  const items = Array.isArray(configuration?.items) ? configuration.items : [];
  return items
    .map((item) => ({
      value: Number(item?.value),
      emoji: item?.emoji,
      label: item?.label,
    }))
    .filter((item) => Number.isFinite(item.value) && item.emoji && item.label);
}

export default function PsychologySelectMoodOfDay({ onComplete, onCancel, configuration }) {
  const [moods] = useState(() => resolveMoods(configuration));
  const [selectedMood, setSelectedMood] = useState(null);

  if (!moods.length) {
    return (
      <div className="alert alert-warning mb-0">
        Este ejercicio no tiene estados de ánimo configurados.
      </div>
    );
  }

  const handleSubmit = (event) => {
    event.preventDefault();
    if (!selectedMood) return;
    onComplete(JSON.stringify({ mood: selectedMood.value, emoji: selectedMood.emoji }));
  };

  return (
    <form className="d-flex flex-column gap-4" onSubmit={handleSubmit}>
      <p className="text-muted mb-0">Selecciona el animo que mas se acerque a como te sentis hoy.</p>
      <div className="d-flex justify-content-center gap-3 flex-wrap">
        {moods.map((mood) => {
          const isSelected = selectedMood?.value === mood.value;

          return (
            <button
              key={mood.value}
              type="button"
              className={`btn border rounded-4 px-3 py-3 ${isSelected ? 'btn-salud text-white scale-selected' : 'btn-light'}`}
              onClick={() => setSelectedMood(mood)}
              aria-label={mood.label}
              title={mood.label}
            >
              <span className="fs-2 d-block">{mood.emoji}</span>
            </button>
          );
        })}
      </div>
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="submit" disabled={!selectedMood}>Confirmar animo</button>
      </div>
    </form>
  );
}
