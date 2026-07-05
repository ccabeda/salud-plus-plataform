export default function ExerciseCompleteAnimation({ points = 0, onClose }) {
  return (
    <div className="card shadow-sm border-0 rounded-4 bg-white">
      <div className="card-body p-4 text-center">
        <div className="mx-auto mb-3 d-inline-flex align-items-center justify-content-center rounded-circle bg-success-subtle text-success" style={{ width: '64px', height: '64px' }}>
          <i className="bi bi-check-lg fs-2" />
        </div>
        <h3 className="fw-bold text-dark mb-2">Completaste el ejercicio</h3>
        <p className="text-muted mb-4">
          Ganaste <strong>{points ?? 0} puntos</strong> por completar la actividad.
        </p>
        <button className="btn btn-salud px-4" type="button" onClick={onClose}>
          Volver al panel
        </button>
      </div>
    </div>
  );
}
