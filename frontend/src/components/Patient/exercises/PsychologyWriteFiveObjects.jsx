import { useMemo, useState } from 'react';

export default function PsychologyWriteFiveObjects({ onComplete, onCancel, configuration }) {
  const requiredCount = Number(configuration?.requiredCount) || 0;
  const prompt = configuration?.prompt;
  const [items, setItems] = useState(() => Array.from({ length: requiredCount }, () => ''));
  const completedCount = useMemo(() => items.filter((item) => item.trim()).length, [items]);
  const canSubmit = completedCount === requiredCount;

  if (!requiredCount || !prompt) {
    return (
      <div className="alert alert-warning mb-0">
        Este ejercicio no tiene consigna configurada.
      </div>
    );
  }

  const handleChange = (index, value) => {
    setItems((currentItems) => currentItems.map((item, itemIndex) => (
      itemIndex === index ? value : item
    )));
  };

  const handleSubmit = (event) => {
    event.preventDefault();
    if (!canSubmit) return;
    onComplete(JSON.stringify({
      assignedContent: { prompt, requiredCount },
      objects: items.map((item) => item.trim()),
    }));
  };

  return (
    <form className="d-flex flex-column gap-3" onSubmit={handleSubmit}>
      <div className="d-flex justify-content-between align-items-center">
        <p className="text-muted mb-0">{prompt}</p>
        <span className="badge bg-success-subtle text-success border border-success-subtle">{completedCount}/{requiredCount}</span>
      </div>
      {items.map((item, index) => (
        <input
          key={`object-${index}`}
          type="text"
          className="form-control bg-light"
          placeholder={`Objeto ${index + 1}`}
          value={item}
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
