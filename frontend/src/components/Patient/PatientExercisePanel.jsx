import { useEffect } from 'react';
import usePatientExercises from '../../hooks/usePatientExercises';
import { getExerciseConfig } from '../../utils/exerciseMapper';
import ExerciseCompleteAnimation from './exercises/ExerciseCompleteAnimation';

const disciplineFromId = {
  1: 'Psicología', 2: 'Psicología', 3: 'Psicología', 4: 'Psicología', 5: 'Psicología',
  15: 'Psicología', 16: 'Psicología',
  6: 'Fonoaudiología', 7: 'Fonoaudiología', 8: 'Fonoaudiología', 9: 'Fonoaudiología',
  10: 'Fonoaudiología', 11: 'Fonoaudiología', 12: 'Fonoaudiología', 13: 'Fonoaudiología',
  14: 'Fonoaudiología',
  17: 'Kinesiología', 18: 'Kinesiología', 19: 'Kinesiología', 20: 'Kinesiología',
  21: 'Kinesiología', 22: 'Kinesiología', 23: 'Kinesiología', 24: 'Kinesiología',
  25: 'Terapia Ocupacional', 26: 'Terapia Ocupacional', 27: 'Terapia Ocupacional',
  28: 'Terapia Ocupacional', 29: 'Terapia Ocupacional', 30: 'Terapia Ocupacional',
  31: 'Terapia Ocupacional',
};

function getDiscipline(exercise) {
  const id = exercise?.exerciseId ?? exercise?.id ?? exercise?.Id;
  return disciplineFromId[Number(id)] ?? exercise?.category ?? 'General';
}

function CompletedSection({ items, page, totalPages, totalCount, onPageChange, loading }) {
  const isEmpty = !items || items.length === 0;
  const hasPrev = page > 1;
  const hasNext = page < totalPages;

  return (
    <section className="card shadow-sm border-0 rounded-4 bg-white w-100 mt-4">
      <div className="card-body p-4">
        <div className="d-flex align-items-center gap-2 mb-3">
          <i className="bi bi-check2-all text-success fs-5" />
          <h3 className="fw-bold text-dark mb-0">Ejercicios completados</h3>
          {totalCount > 0 && <span className="badge bg-success-subtle text-success rounded-pill ms-2">{totalCount}</span>}
        </div>
        {isEmpty ? (
          <div className="text-muted small">Todavía no completaste ningún ejercicio.</div>
        ) : (
          <>
            <div className="list-group list-group-flush">
              {items.map((item, index) => {
                const completedDate = item.completedAt
                  ? new Date(item.completedAt).toLocaleDateString('es-AR', {
                      day: 'numeric',
                      month: 'long',
                      year: 'numeric',
                    })
                  : '';

                return (
                  <div className="list-group-item px-0 py-3 border-0 border-bottom border-light" key={item.medicalHistoryId ?? index}>
                    <div className="d-flex justify-content-between align-items-start gap-2">
                      <div className="d-flex align-items-start gap-3">
                        <div className="bg-success-subtle rounded-circle d-flex align-items-center justify-content-center" style={{ width: 36, height: 36 }}>
                          <i className="bi bi-check-lg text-success" />
                        </div>
                        <div>
                          <strong className="d-block text-dark">{item.name}</strong>
                          <span className="text-muted small">{getDiscipline(item)}</span>
                          {completedDate && <span className="text-muted small d-block">{completedDate}</span>}
                        </div>
                      </div>
                      <span className="badge bg-success-subtle text-success border border-success-subtle rounded-pill px-3 py-2 text-nowrap">
                        {item.score} pts
                      </span>
                    </div>
                  </div>
                );
              })}
            </div>
            {totalPages > 1 && (
              <div className="d-flex justify-content-center align-items-center mt-4 mb-2 gap-3">
                <button
                  className={`btn btn-salud px-4 ${!hasPrev ? 'invisible' : ''}`}
                  type="button"
                  onClick={() => onPageChange(page - 1)}
                  disabled={!hasPrev || loading}
                >
                  <i className="bi bi-chevron-left me-2" /> Anterior
                </button>
                <span className="text-teal-custom fw-bold">Página {page}</span>
                <button
                  className={`btn btn-salud px-4 ${!hasNext ? 'invisible' : ''}`}
                  type="button"
                  onClick={() => onPageChange(page + 1)}
                  disabled={!hasNext || loading}
                >
                  Siguiente <i className="bi bi-chevron-right ms-2" />
                </button>
              </div>
            )}
          </>
        )}
      </div>
    </section>
  );
}

export default function PatientExercisePanel({ onPendingExerciseChange }) {
  const { state, pending, result, errorMsg, completedList, completedPage, completedTotalPages, completedTotalCount, completedLoading, submit, retry, goToCompletedPage } = usePatientExercises();

  useEffect(() => {
    if (!onPendingExerciseChange) {
      return;
    }

    if (state === 'playing') {
      onPendingExerciseChange(true);
      return;
    }

    if (state === 'noExercise' || state === 'completed') {
      onPendingExerciseChange(false);
    }
  }, [onPendingExerciseChange, state]);

  if (state === 'loading') {
    return (
      <section className="card shadow-sm border-0 rounded-4 bg-white w-100">
        <div className="card-body p-5 d-flex justify-content-center align-items-center">
          <div className="spinner-border text-success" role="status" />
          <span className="ms-3 fw-semibold text-muted">Cargando ejercicio pendiente...</span>
        </div>
      </section>
    );
  }

  if (state === 'noExercise') {
    return (
      <>
        <section className="card shadow-sm border-0 rounded-4 bg-white w-100">
          <div className="card-body p-4">
            <h2 className="fw-bold text-dark mb-3">Mis Ejercicios</h2>
            <div className="alert alert-info mb-0" role="alert">
              No tenes ejercicios pendientes. Tu profesional te asignara nuevos pronto.
            </div>
          </div>
        </section>
        <CompletedSection items={completedList} page={completedPage} totalPages={completedTotalPages} totalCount={completedTotalCount} onPageChange={goToCompletedPage} loading={completedLoading} />
      </>
    );
  }

  if (state === 'error') {
    return (
      <>
        <section className="card shadow-sm border-0 rounded-4 bg-white w-100">
          <div className="card-body p-4">
            <h2 className="fw-bold text-dark mb-3">Mis Ejercicios</h2>
            <div className="alert alert-danger d-flex justify-content-between align-items-center gap-3 mb-0">
              <span>{errorMsg}</span>
              <button className="btn btn-sm btn-outline-danger" type="button" onClick={retry}>Reintentar</button>
            </div>
          </div>
        </section>
        <CompletedSection items={completedList} page={completedPage} totalPages={completedTotalPages} totalCount={completedTotalCount} onPageChange={goToCompletedPage} loading={completedLoading} />
      </>
    );
  }

  if (state === 'completed') {
    return (
      <section className="w-100">
        <ExerciseCompleteAnimation points={result?.points ?? result?.Points ?? 0} onClose={retry} />
        <CompletedSection items={completedList} page={completedPage} totalPages={completedTotalPages} totalCount={completedTotalCount} onPageChange={goToCompletedPage} loading={completedLoading} />
      </section>
    );
  }

  if (state === 'submitting') {
    return (
      <section className="card shadow-sm border-0 rounded-4 bg-white w-100">
        <div className="card-body p-5 d-flex justify-content-center align-items-center">
          <div className="spinner-border text-success" role="status" />
          <span className="ms-3 fw-semibold text-muted">Enviando respuesta...</span>
        </div>
      </section>
    );
  }

  const config = getExerciseConfig(pending?.exercise ?? pending);

  if (!config) {
    return (
      <section className="card shadow-sm border-0 rounded-4 bg-white w-100">
        <div className="card-body p-4">
          <div className="alert alert-warning mb-0">Ejercicio no reconocido.</div>
        </div>
      </section>
    );
  }

  const ExerciseComponent = config.component;
  const exerciseTitle = pending?.exercise?.name || config.title;
  const exercisePoints = pending?.exercise?.score ?? config.points;

  return (
    <>
      <section className="card shadow-sm border-0 rounded-4 bg-white w-100">
        <div className="card-body p-4">
          <div className="d-flex justify-content-between align-items-start gap-3 mb-4 flex-wrap">
            <div>
              <span className="text-success fw-bold small text-uppercase">Mis ejercicios</span>
              <h2 className="fw-bold text-dark mb-1">{exerciseTitle}</h2>
              <p className="text-muted mb-0">Completalo para seguir sumando progreso.</p>
            </div>
            <span className="badge bg-success-subtle text-success border border-success-subtle rounded-pill px-3 py-2">
              {exercisePoints} pts
            </span>
          </div>
          <ExerciseComponent
            onComplete={submit}
            onCancel={retry}
            configuration={pending?.exercise?.configuration ?? pending?.configuration}
          />
        </div>
      </section>
      <CompletedSection items={completedList} page={completedPage} totalPages={completedTotalPages} totalCount={completedTotalCount} onPageChange={goToCompletedPage} loading={completedLoading} />
    </>
  );
}
