import SessionDetailsContent from './SessionDetailsContent';

export default function CompletedSessionDetailsModal({
  session,
  loading,
  onClose,
  renderReadOnlyMetrics,
  disciplineLabels,
  sessionResultLabels,
  evolutionLabels,
}) {
  if (!session && !loading) {
    return null;
  }

  return (
    <div className="dashboard-modal-backdrop">
      <div className="dashboard-modal-card completed-session-modal">
        <div className="d-flex justify-content-end mb-2">
          <button type="button" className="btn-close" onClick={onClose} aria-label="Cerrar"></button>
        </div>
        <SessionDetailsContent
          session={session}
          loading={loading}
          renderReadOnlyMetrics={renderReadOnlyMetrics}
          disciplineLabels={disciplineLabels}
          sessionResultLabels={sessionResultLabels}
          evolutionLabels={evolutionLabels}
        />
      </div>
    </div>
  );
}
