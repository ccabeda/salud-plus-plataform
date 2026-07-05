import { useState } from 'react';

export default function PsychologyAnswerSleepQuestions({ onComplete, onCancel, configuration }) {
  const [questions] = useState(() => (Array.isArray(configuration?.questions) ? configuration.questions : []));
  const [answers, setAnswers] = useState(() => Object.fromEntries(questions.map((question) => [question.key, ''])));
  const [touched, setTouched] = useState(() => Object.fromEntries(questions.map((question) => [question.key, false])));

  if (!questions.length) {
    return (
      <div className="alert alert-warning mb-0">
        Este ejercicio no tiene preguntas configuradas.
      </div>
    );
  }

  const getFieldError = (field, value) => {
    if (value === '') return null;

    const parsedValue = Number(value);
    const question = questions.find((item) => item.key === field);
    const min = Number(question?.min);
    const max = Number(question?.max);

    if (!Number.isFinite(parsedValue)) return 'Ingresá un número válido';
    if (parsedValue < min || parsedValue > max) return `Ingresá un valor entre ${min} y ${max}`;
    return null;
  };

  const isValidNumber = (value, min, max) => {
    const parsed = Number(value);
    return Number.isFinite(parsed) && parsed >= min && parsed <= max;
  };

  const canSubmit = questions.every((question) => (
    isValidNumber(answers[question.key], Number(question.min), Number(question.max))
  ));

  const handleChange = (field, value) => {
    setTouched((currentTouched) => ({
      ...currentTouched,
      [field]: true,
    }));
    setAnswers((currentAnswers) => ({
      ...currentAnswers,
      [field]: value,
    }));
  };

  const handleBlur = (field) => {
    setTouched((currentTouched) => ({
      ...currentTouched,
      [field]: true,
    }));
  };

  const handleSubmit = (event) => {
    event.preventDefault();
    if (!canSubmit) return;

    onComplete(JSON.stringify({
      assignedContent: questions,
      answers: Object.fromEntries(questions.map((question) => [question.key, Number(answers[question.key])])),
    }));
  };

  return (
    <form className="d-flex flex-column gap-3" onSubmit={handleSubmit}>
      {questions.map((question) => {
        const error = touched[question.key] && getFieldError(question.key, answers[question.key]);

        return (
          <div key={question.key}>
            <label className="form-label fw-semibold text-secondary small">{question.label}</label>
            <input
              className={`form-control bg-light ${error ? 'is-invalid' : ''}`}
              type="number"
              min={question.min}
              max={question.max}
              value={answers[question.key] ?? ''}
              onChange={(event) => handleChange(question.key, event.target.value)}
              onBlur={() => handleBlur(question.key)}
              aria-invalid={Boolean(error)}
            />
            {error && <div className="field-error small">{error}</div>}
          </div>
        );
      })}
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="submit" disabled={!canSubmit}>Guardar respuestas</button>
      </div>
    </form>
  );
}
