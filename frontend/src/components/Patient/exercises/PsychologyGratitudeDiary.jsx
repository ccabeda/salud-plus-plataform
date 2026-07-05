import { useMemo, useState } from 'react';

export default function PsychologyGratitudeDiary({ onComplete, onCancel, configuration }) {
  const requiredCount = Number(configuration?.requiredCount) || 0;
  const prompt = configuration?.prompt;
  const placeholder = configuration?.placeholder || 'Algo positivo...';
  const [entries, setEntries] = useState(() => Array.from({ length: requiredCount }, () => ''));

  const completedCount = useMemo(() => entries.filter((entry) => entry.trim()).length, [entries]);
  const canSubmit = requiredCount > 0 && completedCount === requiredCount;

  if (!requiredCount || !prompt) {
    return (
      <div className="alert alert-warning mb-0">
        Este ejercicio no tiene consigna configurada.
      </div>
    );
  }

  const handleChange = (index, value) => {
    setEntries((currentEntries) => currentEntries.map((entry, entryIndex) => (
      entryIndex === index ? value : entry
    )));
  };

  const handleSubmit = (event) => {
    event.preventDefault();
    if (!canSubmit) return;

    onComplete(JSON.stringify({
      assignedContent: { prompt, requiredCount },
      entries: entries.map((entry) => entry.trim()),
    }));
  };

  return (
    <form className="d-flex flex-column gap-3" onSubmit={handleSubmit}>
      <div className="d-flex justify-content-between align-items-center gap-3">
        <p className="text-muted mb-0">{prompt}</p>
        <span className="badge bg-success-subtle text-success border border-success-subtle">
          {completedCount}/{requiredCount}
        </span>
      </div>

      {entries.map((entry, index) => (
        <input
          key={`gratitude-${index}`}
          type="text"
          className="form-control bg-light"
          placeholder={`${placeholder} ${index + 1}`}
          value={entry}
          onChange={(event) => handleChange(index, event.target.value)}
        />
      ))}

      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="submit" disabled={!canSubmit}>Completar</button>
      </div>
    </form>
  );
}
