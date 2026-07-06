import { useEffect, useMemo, useRef, useState } from 'react';
import SessionDetailsContent from './SessionDetailsContent';
import {
  disciplineLabels,
  evolutionLabels,
  renderReadOnlyMetrics,
  sessionResultLabels,
} from '../../services/doctorDashboardService.jsx';
import {
  buildDoctorHistoryRows,
  buildHistoricalLog,
  buildMonthlyPeriods,
} from '../../utils/doctorMetrics';
import './PatientMetricsView.css';

export default function PatientSessionHistoryView({
  patient,
  discipline,
  history = [],
  historicalSessionDetails,
  loadingHistoricalSessionDetails = false,
  onSelectHistoricalSession,
  onBack,
}) {
  const [activeMonthKey, setActiveMonthKey] = useState('');
  const [selectedSessionId, setSelectedSessionId] = useState('');
  const historyListRef = useRef(null);
  const lastRequestedSessionKeyRef = useRef('');
  const rows = useMemo(
    () => buildDoctorHistoryRows(history, discipline, patient),
    [history, discipline, patient],
  );
  const monthlyPeriods = useMemo(() => buildMonthlyPeriods(rows), [rows]);
  const fallbackMonthKey = monthlyPeriods[monthlyPeriods.length - 1]?.key ?? '';
  const resolvedActiveMonthKey = useMemo(() => {
    if (monthlyPeriods.length === 0) {
      return '';
    }

    return monthlyPeriods.some((period) => period.key === activeMonthKey)
      ? activeMonthKey
      : fallbackMonthKey;
  }, [monthlyPeriods, activeMonthKey, fallbackMonthKey]);

  useEffect(() => {
    if (activeMonthKey !== resolvedActiveMonthKey) {
      setActiveMonthKey(resolvedActiveMonthKey);
    }
  }, [activeMonthKey, resolvedActiveMonthKey]);

  const activeMonthIndex = useMemo(() => (
    monthlyPeriods.findIndex((period) => period.key === resolvedActiveMonthKey)
  ), [monthlyPeriods, resolvedActiveMonthKey]);
  const activeMonth = useMemo(() => (
    activeMonthIndex >= 0
      ? monthlyPeriods[activeMonthIndex]
      : monthlyPeriods[monthlyPeriods.length - 1] ?? null
  ), [activeMonthIndex, monthlyPeriods]);
  const visibleRows = useMemo(() => activeMonth?.sessions ?? [], [activeMonth]);

  useEffect(() => {
    if (visibleRows.length === 0) {
      setSelectedSessionId('');
      lastRequestedSessionKeyRef.current = '';
      return;
    }

    const hasSelectedSession = visibleRows.some((row) => String(row.id) === String(selectedSessionId));
    if (!hasSelectedSession) {
      setSelectedSessionId('');
      lastRequestedSessionKeyRef.current = '';
    }
  }, [visibleRows, selectedSessionId]);

  useEffect(() => {
    if (!selectedSessionId || !onSelectHistoricalSession) {
      return;
    }

    const selectedSessionRow = visibleRows.find((row) => String(row.id) === String(selectedSessionId));
    if (!selectedSessionRow) {
      return;
    }

    const requestKey = `${discipline}-${selectedSessionRow.id}-${selectedSessionRow.rawDate ?? ''}`;
    if (lastRequestedSessionKeyRef.current === requestKey) {
      return;
    }

    lastRequestedSessionKeyRef.current = requestKey;
    onSelectHistoricalSession(buildHistoricalLog(selectedSessionRow, discipline, selectedSessionRow));
  }, [selectedSessionId, visibleRows, onSelectHistoricalSession, discipline]);

  useEffect(() => {
    if (!selectedSessionId || !historyListRef.current) {
      return;
    }

    const selectedItem = historyListRef.current.querySelector(
      `[data-history-session-id="${String(selectedSessionId)}"]`,
    );

    if (!selectedItem) {
      return;
    }

    requestAnimationFrame(() => {
      selectedItem.scrollIntoView({
        block: 'start',
        behavior: 'smooth',
      });
    });
  }, [selectedSessionId, visibleRows]);

  const handleSessionSelect = (row) => {
    const nextId = String(row.id);
    setSelectedSessionId((currentId) => {
      const nextValue = currentId === nextId ? '' : nextId;

      if (!nextValue) {
        lastRequestedSessionKeyRef.current = '';
      }

      return nextValue;
    });
  };

  return (
    <div className="card shadow-sm border-0 rounded-4 p-4 bg-white">
      <div className="d-flex justify-content-between align-items-center mb-4 border-bottom pb-3">
        <div>
          <span className="dashboard-section-eyebrow">Historial clinico</span>
          <h4 className="fw-bold text-teal-custom m-0">Historial de sesiones</h4>
          <span className="text-muted small">Paciente: <strong>{patient?.name || 'Seleccionado'}</strong></span>
        </div>
        <button className="btn btn-outline-secondary btn-sm rounded-3 px-3" onClick={onBack}>
          <i className="bi bi-arrow-left me-1"></i> Volver a metricas
        </button>
      </div>

      <div className="patient-metrics-history-period-nav">
        <button
          type="button"
          className="btn btn-link text-decoration-none text-teal-custom fw-bold p-0"
          disabled={activeMonthIndex <= 0}
          onClick={() => setActiveMonthKey(monthlyPeriods[activeMonthIndex - 1]?.key ?? resolvedActiveMonthKey)}
        >
          &lt; Anterior
        </button>
        <span className="patient-metrics-period-label">
          {activeMonth?.label ?? 'Sin periodo'}
        </span>
        <button
          type="button"
          className="btn btn-link text-decoration-none text-teal-custom fw-bold p-0"
          disabled={activeMonthIndex < 0 || activeMonthIndex >= monthlyPeriods.length - 1}
          onClick={() => setActiveMonthKey(monthlyPeriods[activeMonthIndex + 1]?.key ?? resolvedActiveMonthKey)}
        >
          Siguiente &gt;
        </button>
      </div>

      {visibleRows.length === 0 ? (
        <div className="patient-metrics-empty-detail">
          No hay sesiones disponibles en este periodo.
        </div>
      ) : (
        <div ref={historyListRef} className="patient-metrics-history-list">
          {visibleRows.map((row) => {
            const isExpanded = String(row.id) === String(selectedSessionId);

            return (
              <div
                key={row.id}
                data-history-session-id={String(row.id)}
                className={`patient-metrics-history-item ${isExpanded ? 'is-expanded' : ''}`}
              >
                <button
                  type="button"
                  className="patient-metrics-history-summary"
                  onClick={() => handleSessionSelect(row)}
                >
                  <div className="patient-metrics-history-summary-main">
                    <strong>{row.fecha}</strong>
                    <span>{row.timestamp}</span>
                  </div>
                  <div className="patient-metrics-history-summary-badges">
                    <span className="badge rounded-pill bg-light text-secondary border">
                      {sessionResultLabels[row.result] ?? row.result ?? 'Sin resultado'}
                    </span>
                    <span className="badge rounded-pill bg-warning-subtle text-warning border border-warning-subtle">
                      {evolutionLabels[row.generalEvolution] ?? row.generalEvolutionLabel ?? row.generalEvolution}
                    </span>
                  </div>
                </button>

                {isExpanded && (
                  <div className="patient-metrics-history-detail">
                    <SessionDetailsContent
                      session={historicalSessionDetails}
                      loading={loadingHistoricalSessionDetails}
                      renderReadOnlyMetrics={renderReadOnlyMetrics}
                      disciplineLabels={disciplineLabels}
                      sessionResultLabels={sessionResultLabels}
                      evolutionLabels={evolutionLabels}
                      title="Detalle de la sesion"
                      eyebrow={`Periodo ${activeMonth?.label ?? ''}`}
                    />
                  </div>
                )}
              </div>
            );
          })}
        </div>
      )}
    </div>
  );
}
