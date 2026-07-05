import { useState } from 'react';

function resolveTongueTwisters(configuration) {
  const items = Array.isArray(configuration?.items) ? configuration.items : [];
  const itemsPerSession = Number(configuration?.itemsPerSession) || 5;
  return items
    .map((item) => item?.text ?? item)
    .filter(Boolean)
    .sort(() => Math.random() - 0.5)
    .slice(0, itemsPerSession);
}

export default function SpeechTongueTwisters({ onComplete, onCancel, configuration }) {
  const [tongueTwisters] = useState(() => resolveTongueTwisters(configuration));
  const [currentIndex, setCurrentIndex] = useState(0);
  const [completed, setCompleted] = useState([]);
  const [difficulty, setDifficulty] = useState('');
  const [currentSucceeded, setCurrentSucceeded] = useState(null);

  const isFinished = currentIndex >= tongueTwisters.length;
  const currentTongueTwister = tongueTwisters[currentIndex];
  const canMoveNext = currentSucceeded !== null;
  const canSubmit = isFinished && Number(difficulty) >= 1;

  if (!tongueTwisters.length) {
    return (
      <div className="alert alert-warning mb-0">
        Este ejercicio no tiene trabalenguas configurados.
      </div>
    );
  }

  const handleNext = () => {
    if (!canMoveNext) return;
    if (currentSucceeded) {
      setCompleted((current) => [...current, currentTongueTwister]);
    }
    setCurrentSucceeded(null);
    setCurrentIndex((current) => current + 1);
  };

  const handleSubmit = () => {
    if (!canSubmit) return;
    onComplete(JSON.stringify({
      assignedContent: tongueTwisters,
      completed,
      difficulty: Number(difficulty),
    }));
  };

  return (
    <div className="d-flex flex-column gap-3">
      <div className="d-flex justify-content-between align-items-center">
        <p className="text-muted mb-0">Intentá decir cada trabalenguas y registrá cómo te fue.</p>
        <span className="badge bg-success-subtle text-success border border-success-subtle">
          {Math.min(currentIndex, tongueTwisters.length)}/{tongueTwisters.length}
        </span>
      </div>
      {!isFinished ? (
        <>
          <div className="bg-light border rounded-4 p-4 text-center">
            <h3 className="fw-bold mb-0">{currentTongueTwister}</h3>
          </div>
          <div className="d-flex gap-2 justify-content-center flex-wrap">
            <button
              type="button"
              className={`btn rounded-pill px-3 ${currentSucceeded === true ? 'btn-salud' : 'btn-outline-secondary'}`}
              onClick={() => setCurrentSucceeded(true)}
            >
              Lo logré
            </button>
            <button
              type="button"
              className={`btn rounded-pill px-3 ${currentSucceeded === false ? 'btn-warning' : 'btn-outline-secondary'}`}
              onClick={() => setCurrentSucceeded(false)}
            >
              No lo logré
            </button>
          </div>
          <button className="btn btn-outline-success align-self-end" type="button" onClick={handleNext} disabled={!canMoveNext}>
            Siguiente
          </button>
        </>
      ) : (
        <div>
          <label className="form-label fw-semibold text-secondary small">Dificultad general</label>
          <div className="d-flex gap-2 flex-wrap">
            {[1, 2, 3, 4, 5].map((level) => (
              <button
                key={level}
                type="button"
                className={`btn rounded-pill ${Number(difficulty) === level ? 'btn-salud' : 'btn-outline-secondary'}`}
                onClick={() => setDifficulty(String(level))}
              >
                {level}
              </button>
            ))}
          </div>
        </div>
      )}
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="button" disabled={!canSubmit} onClick={handleSubmit}>Completar</button>
      </div>
    </div>
  );
}
