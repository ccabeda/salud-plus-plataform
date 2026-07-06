import { useCallback, useMemo, useRef, useState } from 'react';
import ExerciseTimer from './ExerciseTimer';

export default function PsychologyWriteFiveKeywords({ onComplete, onCancel, configuration }) {
  const requiredCount = Number(configuration?.requiredCount) || 0;
  const minCharacters = Number(configuration?.minCharacters) || 3;
  const seconds = Number(configuration?.seconds) || 30;
  const prompt = configuration?.prompt;
  const [keywords, setKeywords] = useState(() => Array.from({ length: requiredCount }, () => ''));
  const [isFinished, setIsFinished] = useState(false);
  const hasSubmittedRef = useRef(false);
  const isValidKeyword = useCallback((keyword) => keyword.trim().length >= minCharacters, [minCharacters]);
  const completedCount = useMemo(() => keywords.filter(isValidKeyword).length, [isValidKeyword, keywords]);
  const wordErrors = useMemo(() => keywords.map((keyword) => {
    const trimmedKeyword = keyword.trim();
    if (trimmedKeyword.length === 0) return null;
    return trimmedKeyword.length < minCharacters ? `Mínimo ${minCharacters} caracteres` : null;
  }), [keywords, minCharacters]);
  const canSubmit = completedCount === requiredCount && !isFinished;
  const buildPayload = (timedOut) => JSON.stringify({
    assignedContent: { prompt, requiredCount, minCharacters, seconds },
    keywords: keywords.filter(isValidKeyword).map((keyword) => keyword.trim()),
    timedOut,
  });

  if (!requiredCount || !prompt) {
    return (
      <div className="alert alert-warning mb-0">
        Este ejercicio no tiene palabras configuradas.
      </div>
    );
  }

  const submitOnce = (details) => {
    if (hasSubmittedRef.current) return;
    hasSubmittedRef.current = true;
    setIsFinished(true);
    onComplete(details);
  };

  const handleChange = (index, value) => {
    if (isFinished) return;
    setKeywords((currentKeywords) => currentKeywords.map((keyword, keywordIndex) => (
      keywordIndex === index ? value : keyword
    )));
  };

  const handleSubmit = (event) => {
    event.preventDefault();
    if (!canSubmit) return;
    submitOnce(buildPayload(false));
  };

  return (
    <form className="d-flex flex-column gap-3" onSubmit={handleSubmit}>
      <ExerciseTimer seconds={seconds} onTimeout={() => submitOnce(buildPayload(true))} />
      <div className="d-flex justify-content-between align-items-center">
        <p className="text-muted mb-0">{prompt}</p>
        <span className="badge bg-success-subtle text-success border border-success-subtle">{completedCount}/{requiredCount}</span>
      </div>
      {keywords.map((keyword, index) => {
        const error = wordErrors[index];

        return (
          <div key={`keyword-${index}`}>
            <input
              type="text"
              className={`form-control bg-light ${error ? 'is-invalid' : ''}`}
              placeholder={`Palabra ${index + 1}`}
              value={keyword}
              onChange={(event) => handleChange(index, event.target.value)}
              disabled={isFinished}
              aria-invalid={Boolean(error)}
            />
            {error && <div className="field-error small">{error}</div>}
          </div>
        );
      })}
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="submit" disabled={!canSubmit}>Completar</button>
      </div>
    </form>
  );
}
