import { useEffect, useState } from 'react';

export default function ExerciseTimer({ seconds = 30, onTimeout }) {
  const [remainingSeconds, setRemainingSeconds] = useState(seconds);
  const progress = Math.max((remainingSeconds / seconds) * 100, 0);

  useEffect(() => {
    setRemainingSeconds(seconds);
  }, [seconds]);

  useEffect(() => {
    if (remainingSeconds <= 0) {
      onTimeout?.();
      return undefined;
    }

    const timerId = window.setTimeout(() => {
      setRemainingSeconds((current) => Math.max(current - 1, 0));
    }, 1000);

    return () => window.clearTimeout(timerId);
  }, [remainingSeconds, onTimeout]);

  return (
    <div className="mb-3">
      <div className="d-flex justify-content-between align-items-center mb-1">
        <span className="fw-semibold text-secondary small">Tiempo restante</span>
        <span className="badge bg-warning text-dark">{remainingSeconds}s</span>
      </div>
      <div className="progress" style={{ height: '8px' }}>
        <div
          className="progress-bar bg-warning"
          role="progressbar"
          style={{ width: `${progress}%` }}
          aria-valuenow={progress}
          aria-valuemin="0"
          aria-valuemax="100"
        />
      </div>
    </div>
  );
}
