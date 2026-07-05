import { useMemo, useState } from 'react';

function resolveWords(configuration) {
  const items = Array.isArray(configuration?.items) ? configuration.items : [];
  const itemsPerSession = Number(configuration?.itemsPerSession) || 5;

  return items
    .map((item) => item?.text ?? item)
    .filter(Boolean)
    .sort(() => Math.random() - 0.5)
    .slice(0, itemsPerSession);
}

function onlyLetters(value) {
  return value.replace(/[^a-zA-ZáéíóúÁÉÍÓÚñÑüÜ\s]/g, '');
}

export default function SpeechRepeatWords({ onComplete, onCancel, configuration }) {
  const [sessionWords] = useState(() => resolveWords(configuration));
  const [currentIndex, setCurrentIndex] = useState(0);
  const [answer, setAnswer] = useState('');
  const [attempts, setAttempts] = useState([]);
  const [feedback, setFeedback] = useState('');

  const currentWord = sessionWords[currentIndex];
  const isFinished = attempts.length === sessionWords.length;
  const correct = useMemo(() => attempts.filter((attempt) => attempt.isCorrect).map((attempt) => attempt.word), [attempts]);
  const accuracy = attempts.length ? Math.round((correct.length / attempts.length) * 100) : 0;

  if (!sessionWords.length) {
    return (
      <div className="alert alert-warning mb-0">
        Este ejercicio no tiene palabras configuradas.
      </div>
    );
  }

  const handleVerify = () => {
    const normalizedAnswer = answer.trim().toLowerCase();
    if (!normalizedAnswer || isFinished) return;
    const isCorrect = normalizedAnswer === currentWord.toLowerCase();
    setAttempts((current) => [...current, { word: currentWord, answer: normalizedAnswer, isCorrect }]);
    setFeedback(isCorrect ? 'Correcto' : `Incorrecto. La palabra era "${currentWord}".`);
    setAnswer('');
    setCurrentIndex((current) => Math.min(current + 1, sessionWords.length - 1));
  };

  const handleSubmit = () => {
    if (!isFinished) return;
    onComplete(JSON.stringify({
      assignedContent: sessionWords,
      attempted: attempts.map((attempt) => attempt.answer),
      correct,
      accuracy,
    }));
  };

  return (
    <div className="d-flex flex-column gap-3">
      <div className="d-flex justify-content-between align-items-center">
        <p className="text-muted mb-0">Escribí la palabra indicada.</p>
        <span className="badge bg-success-subtle text-success border border-success-subtle">{attempts.length}/{sessionWords.length}</span>
      </div>
      {!isFinished ? (
        <>
          <div className="text-center bg-light border rounded-4 p-4">
            <span className="text-secondary small fw-semibold text-uppercase">Palabra</span>
            <h3 className="fw-bold mb-0">{currentWord}</h3>
          </div>
          <input
            type="text"
            className="form-control bg-light"
            value={answer}
            onChange={(event) => setAnswer(onlyLetters(event.target.value))}
            placeholder="Escribí la palabra"
          />
          <button className="btn btn-outline-success align-self-end" type="button" onClick={handleVerify} disabled={!answer.trim()}>
            Verificar
          </button>
        </>
      ) : (
        <div className="alert alert-success mb-0">Intentos completos. Precisión: {accuracy}%.</div>
      )}
      {feedback && <div className={`alert py-2 mb-0 ${feedback === 'Correcto' ? 'alert-success' : 'alert-warning'}`}>{feedback}</div>}
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="button" disabled={!isFinished} onClick={handleSubmit}>Completar</button>
      </div>
    </div>
  );
}
