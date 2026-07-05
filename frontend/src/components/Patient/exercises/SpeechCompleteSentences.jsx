import { useState } from 'react';

function resolvePrompts(configuration) {
  const items = Array.isArray(configuration?.items) ? configuration.items : [];
  const itemsPerSession = Number(configuration?.itemsPerSession) || 5;
  return items
    .map((item) => item?.prompt ?? item?.text ?? item)
    .filter(Boolean)
    .sort(() => Math.random() - 0.5)
    .slice(0, itemsPerSession);
}

export default function SpeechCompleteSentences({ onComplete, onCancel, configuration }) {
  const [prompts] = useState(() => resolvePrompts(configuration));
  const [currentIndex, setCurrentIndex] = useState(0);
  const [answer, setAnswer] = useState('');
  const [sentences, setSentences] = useState([]);

  const isFinished = sentences.length === prompts.length;
  const currentPrompt = prompts[currentIndex];

  if (!prompts.length) {
    return (
      <div className="alert alert-warning mb-0">
        Este ejercicio no tiene frases configuradas.
      </div>
    );
  }

  const handleNext = () => {
    const cleanAnswer = answer.trim();
    if (!cleanAnswer || isFinished) return;
    setSentences((current) => [...current, { prompt: currentPrompt, answer: cleanAnswer }]);
    setAnswer('');
    setCurrentIndex((current) => Math.min(current + 1, prompts.length - 1));
  };

  const handleSubmit = () => {
    if (!isFinished) return;
    onComplete(JSON.stringify({
      assignedContent: prompts,
      sentences,
    }));
  };

  return (
    <div className="d-flex flex-column gap-3">
      <div className="d-flex justify-content-between align-items-center">
        <p className="text-muted mb-0">Completá cada frase con una respuesta breve.</p>
        <span className="badge bg-success-subtle text-success border border-success-subtle">{sentences.length}/{prompts.length}</span>
      </div>
      {!isFinished ? (
        <>
          <div className="bg-light border rounded-4 p-4 text-center">
            <h3 className="fw-bold mb-0">{currentPrompt}</h3>
          </div>
          <input
            type="text"
            className="form-control bg-light"
            value={answer}
            onChange={(event) => setAnswer(event.target.value)}
            placeholder="Tu respuesta"
          />
          <button className="btn btn-outline-success align-self-end" type="button" onClick={handleNext} disabled={!answer.trim()}>
            Siguiente
          </button>
        </>
      ) : (
        <div className="alert alert-success mb-0">Frases completadas.</div>
      )}
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="button" disabled={!isFinished} onClick={handleSubmit}>Completar</button>
      </div>
    </div>
  );
}
