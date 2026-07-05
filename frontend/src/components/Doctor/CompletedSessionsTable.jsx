export default function CompletedSessionsTable({ sessionLogs, disciplineLabels, sessionResultLabels, evolutionLabels, onViewDetails }) {
  if (sessionLogs.length === 0) {
    return null;
  }

  return (
    <div className="w-100 text-start">
      <h6 className="mb-3">
        <span className="badge rounded-pill bg-success-subtle text-success text-uppercase small fw-bold">
          Sesiones completadas hoy
        </span>
      </h6>
      <div className="table-responsive">
        <table className="table table-sm align-middle table-hover small">
          <thead className="table-light">
            <tr>
              <th>Paciente</th>
              <th>Disciplina</th>
              <th>Resultado</th>
              <th>Evolución</th>
              <th>Hora</th>
              <th className="text-center">Acción</th>
            </tr>
          </thead>
          <tbody>
            {sessionLogs.map(log => (
              <tr key={log.id}>
                <td><strong>{log.patientName}</strong></td>
                <td><span className="badge bg-light text-secondary border">{disciplineLabels[log.discipline] ?? log.discipline}</span></td>
                <td>{sessionResultLabels[log.result] ?? log.result}</td>
                <td>{evolutionLabels[log.evolution] ?? log.evolution}</td>
                <td className="text-muted font-monospace">{log.timestamp}</td>
                <td className="text-center">
                  <button
                    type="button"
                    className="btn btn-sm btn-outline-success rounded-pill px-3"
                    onClick={() => onViewDetails?.(log)}
                  >
                    Ver detalle
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}
