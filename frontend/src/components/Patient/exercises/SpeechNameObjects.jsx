import { useState } from 'react';

function resolveObjects(configuration) {
  const items = Array.isArray(configuration?.items) ? configuration.items : [];
  const itemsPerSession = Number(configuration?.itemsPerSession) || 5;
  return items
    .map((item) => ({
      name: item?.expectedAnswer ?? item?.name,
      icon: item?.icon || 'bi-question-circle',
      hint: item?.hint || item?.prompt || 'Nombrá el objeto indicado',
    }))
    .filter((item) => item.name)
    .sort(() => Math.random() - 0.5)
    .slice(0, itemsPerSession);
}

function onlyLetters(value) {
  return value.replace(/[^a-zA-ZáéíóúÁÉÍÓÚñÑüÜ\s]/g, '');
}

export default function SpeechNameObjects({ onComplete, onCancel, configuration }) {
  const [objects] = useState(() => resolveObjects(configuration));
  const [currentIndex, setCurrentIndex] = useState(0);
  const [answer, setAnswer] = useState('');
  const [results, setResults] = useState([]);

  const isFinished = results.length === objects.length;
  const currentObject = objects[currentIndex];
  const score = results.filter((result) => result.correct).length;

  if (!objects.length) {
    return (
      <div className="alert alert-warning mb-0">
        Este ejercicio no tiene objetos configurados.
      </div>
    );
  }

  const handleNext = () => {
    const cleanAnswer = answer.trim().toLowerCase();
    if (!cleanAnswer || isFinished) return;
    const correct = cleanAnswer === currentObject.name.toLowerCase();
    setResults((current) => [...current, { name: currentObject.name, correct }]);
    setAnswer('');
    setCurrentIndex((current) => Math.min(current + 1, objects.length - 1));
  };

  const handleSubmit = () => {
    if (!isFinished) return;
    onComplete(JSON.stringify({
      assignedContent: objects,
      objects: results,
      score,
    }));
  };

  return (
    <div className="d-flex flex-column gap-3">
      <div className="d-flex justify-content-between align-items-center">
        <p className="text-muted mb-0">Nombrá cada objeto presentado.</p>
        <span className="badge bg-success-subtle text-success border border-success-subtle">{results.length}/{objects.length}</span>
      </div>
      {!isFinished ? (
        <>
          <div className="text-center bg-light border rounded-4 p-4">
            <span className="text-secondary small fw-semibold text-uppercase">Objeto {currentIndex + 1}</span>
            <i className={`bi ${currentObject.icon} d-block display-4 text-success my-2`} />
            <p className="text-muted fw-semibold mb-0">{currentObject.hint}</p>
          </div>
          <input
            type="text"
            className="form-control bg-light"
            value={answer}
            onChange={(event) => setAnswer(onlyLetters(event.target.value))}
            placeholder="Nombre del objeto"
          />
          <button className="btn btn-outline-success align-self-end" type="button" onClick={handleNext} disabled={!answer.trim()}>
            Siguiente
          </button>
        </>
      ) : (
        <div className="alert alert-success mb-0">Puntaje final: {score}/{objects.length}.</div>
      )}
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="button" disabled={!isFinished} onClick={handleSubmit}>Completar</button>
      </div>
    </div>
  );
}
