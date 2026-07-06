import { useEffect, useMemo, useRef, useState } from 'react';
import {
  ComposedChart,
  Line,
  Bar,
  Cell,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  Legend,
  ResponsiveContainer,
  ReferenceLine,
} from 'recharts';
import SessionForm from '../../components/Doctor/SessionForm';
import {
  sessionSelectOptions,
  disciplineLabels,
  evolutionLabels,
} from '../../services/doctorDashboardService.jsx';
import { buildDoctorHistoryRows, buildMonthlyPeriods } from '../../utils/doctorMetrics';
import ClinicalReportButton from './ClinicalReportButton';
import './PatientMetricsView.css';

const getBalanceFill = (score) => {
  if (score > 0) return '#22c55e';
  if (score < 0) return '#ea580c';
  return '#f59e0b';
};

const getHistorySource = (history, patientHistory) => {
  if (Array.isArray(history) && history.length > 0) {
    return history;
  }

  if (Array.isArray(patientHistory) && patientHistory.length > 0) {
    return patientHistory;
  }

  return [];
};

const buildSummaryChartData = (chartRows) => {
  let cumulativeEvolution = 0;

  return chartRows.map((row) => {
    cumulativeEvolution += row.generalEvolutionScore;

    return {
      ...row,
      cumulativeEvolution,
    };
  });
};

const getDetailedLegendPayload = (discipline) => {
  if (discipline === 'Kinesiology') {
    return [
      { value: 'Rango de Movimiento', type: 'line', color: '#0f766e' },
      { value: 'Escala de Dolor', type: 'line', color: '#be123c' },
      { value: 'Fuerza Muscular', type: 'line', color: '#1d4ed8' },
    ];
  }

  if (discipline === 'SpeechTherapy') {
    return [
      { value: 'Inteligibilidad del Habla (%)', type: 'line', color: '#0f766e' },
    ];
  }

  if (discipline === 'Occupational') {
    return [
      { value: 'Escala de Independencia', type: 'line', color: '#1d4ed8' },
    ];
  }

  if (discipline === 'Psychology') {
    return [
      { value: 'Estado de Animo', type: 'line', color: '#0f766e' },
      { value: 'Nivel de Ansiedad', type: 'line', color: '#be123c' },
    ];
  }

  return [];
};

export default function PatientMetricsView({
  patient,
  professional,
  discipline,
  history = [],
  loadingHistory = false,
  formData,
  onSubmit,
  onCancel,
  onFieldChange,
  onFilesChange,
  onRemoveFile,
  onLimitedNumberChange,
  onOpenSessionHistory,
  onOpenMedicalHistory,
  hasWorseningAlert = false,
  isSubmitting = false,
  submitLabel = 'Guardar Sesion',
}) {
  const resolvedDiscipline = discipline || 'Kinesiology';
  const chartContainerRef = useRef(null);
  const [showDetailedView, setShowDetailedView] = useState(false);
  const [activeMonthKey, setActiveMonthKey] = useState('');
  const historySource = getHistorySource(history, patient?.history);
  const chartRows = useMemo(
    () => buildDoctorHistoryRows(historySource, resolvedDiscipline, patient),
    [historySource, resolvedDiscipline, patient],
  );
  const monthlyPeriods = useMemo(() => buildMonthlyPeriods(chartRows), [chartRows]);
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
  const summaryChartData = useMemo(() => buildSummaryChartData(visibleRows), [visibleRows]);
  const detailChartData = useMemo(() => visibleRows.map((row) => Object.fromEntries(
    Object.entries(row).filter(([key]) => key !== 'generalEvolutionScore')
  )), [visibleRows]);
  const chartData = showDetailedView ? detailChartData : summaryChartData;
  const hasLocalWorseningAlert = useMemo(() => (
    chartRows
      .slice(-3)
      .filter((row) => row.generalEvolutionScore < 0)
      .length >= 3
  ), [chartRows]);
  const shouldShowWorseningAlert = hasWorseningAlert || hasLocalWorseningAlert;
  const detailedLegendPayload = useMemo(
    () => getDetailedLegendPayload(resolvedDiscipline),
    [resolvedDiscipline],
  );
  const hasHistory = chartRows.length > 0;
  const hasVisibleHistory = visibleRows.length > 0;
  const patientId = Number(patient?.id);

  const renderSummaryChart = () => (
    <Bar dataKey="cumulativeEvolution" barSize={30} name="Evolucion acumulada">
      {summaryChartData.map((entry) => (
        <Cell key={`${entry.fecha}-${entry.cumulativeEvolution}`} fill={getBalanceFill(entry.cumulativeEvolution)} />
      ))}
    </Bar>
  );

  const renderDetailedChart = () => {
    if (resolvedDiscipline === 'Kinesiology') {
      return (
        <>
          <Bar dataKey="Rango Movimiento" barSize={15} fill="#0d9488" yAxisId="right" />
          <Bar dataKey="Escala Dolor" barSize={15} fill="#f43f5e" yAxisId="left" />
          <Bar dataKey="Fuerza Muscular" barSize={15} fill="#3b82f6" yAxisId="left" />
          <Line type="monotone" dataKey="Rango Movimiento" stroke="#0f766e" strokeWidth={2} dot={{ r: 4 }} yAxisId="right" />
          <Line type="monotone" dataKey="Escala Dolor" stroke="#be123c" strokeWidth={2} dot={{ r: 4 }} yAxisId="left" />
          <Line type="monotone" dataKey="Fuerza Muscular" stroke="#1d4ed8" strokeWidth={2} dot={{ r: 4 }} yAxisId="left" />
        </>
      );
    }

    if (resolvedDiscipline === 'SpeechTherapy') {
      return (
        <>
          <Bar dataKey="Inteligibilidad" barSize={25} fill="#0d9488" />
          <Line type="monotone" dataKey="Inteligibilidad" stroke="#0f766e" strokeWidth={2} dot={{ r: 4 }} />
        </>
      );
    }

    if (resolvedDiscipline === 'Occupational') {
      return (
        <>
          <Bar dataKey="Independencia" barSize={25} fill="#3b82f6" />
          <Line type="monotone" dataKey="Independencia" stroke="#1d4ed8" strokeWidth={2} dot={{ r: 4 }} />
        </>
      );
    }

    if (resolvedDiscipline === 'Psychology') {
      return (
        <>
          <Bar dataKey="Estado Animo" barSize={20} fill="#0d9488" />
          <Bar dataKey="Nivel Ansiedad" barSize={20} fill="#f43f5e" />
          <Line type="monotone" dataKey="Estado Animo" stroke="#0f766e" strokeWidth={2} dot={{ r: 4 }} />
          <Line type="monotone" dataKey="Nivel Ansiedad" stroke="#be123c" strokeWidth={2} dot={{ r: 4 }} />
        </>
      );
    }

    return null;
  };

  const chartTitle = showDetailedView ? 'Evolucion Detallada' : 'Evolucion General';
  const chartDescription = showDetailedView
    ? 'Muestra las metricas clinicas completas por sesion.'
    : 'Resume la evolucion general de cada sesion.';

  return (
    <div className="patient-metrics-view">
      {shouldShowWorseningAlert && (
        <div className="patient-metrics-worsening-alert mb-3" role="alert">
          <i className="bi bi-exclamation-triangle-fill"></i>
          <div>
            <h6>Alerta de empeoramiento</h6>
            <p>Este paciente presenta alerta de empeoramiento.</p>
          </div>
        </div>
      )}

      <div className="card shadow-sm border-0 rounded-4 p-4 bg-white">
        <div className="d-flex justify-content-between align-items-center mb-4 border-bottom pb-3">
          <div>
            <h4 className="fw-bold text-teal-custom m-0">Evolucion y Registro de Sesion</h4>
            <span className="text-muted small">Paciente: <strong>{patient?.name || 'Seleccionado'}</strong></span>
          </div>
          <div className="d-flex align-items-center gap-2 flex-wrap justify-content-end">
            <button className="btn btn-outline-secondary btn-sm rounded-3 px-3" onClick={onCancel}>
              <i className="bi bi-arrow-left me-1"></i> Volver a la Agenda
            </button>
            <ClinicalReportButton
              patient={patient}
              professional={professional}
              discipline={resolvedDiscipline}
              metricsHistory={historySource}
              chartData={chartData}
              chartRef={chartContainerRef}
              className="btn-salud btn-sm rounded-3 px-3"
            />
          </div>
        </div>

        <div className="row g-4">
          <div className="col-12 col-lg-7">
            <div className="bg-light p-3 rounded-4 border border-light-subtle h-100">
            <div className="d-flex justify-content-between align-items-start gap-3 mb-4 flex-wrap">
              <div>
                <h5 className="fw-bold text-dark mb-1 d-flex align-items-center">
                  <i className="bi bi-graph-up text-teal-custom me-2"></i> {chartTitle} ({disciplineLabels[resolvedDiscipline] || resolvedDiscipline})
                </h5>
                <p className="text-muted small mb-0">{chartDescription}</p>
              </div>
              <div className="btn-group btn-group-sm" role="group" aria-label="Selector de vista del grafico">
                <button
                  type="button"
                  className={`btn ${!showDetailedView ? 'btn-salud text-white' : 'btn-outline-secondary'}`}
                  onClick={() => setShowDetailedView(false)}
                >
                  Vista normal
                </button>
                <button
                  type="button"
                  className={`btn ${showDetailedView ? 'btn-salud text-white' : 'btn-outline-secondary'}`}
                  onClick={() => setShowDetailedView(true)}
                >
                  Vista detallada
                </button>
              </div>
            </div>

            <div className="patient-metrics-chart-container" ref={chartContainerRef}>
              {loadingHistory ? (
                <div className="d-flex align-items-center justify-content-center h-100 min-vh-25 text-muted">
                  Cargando metricas del paciente...
                </div>
              ) : !hasHistory ? (
                <div className="d-flex align-items-center justify-content-center h-100 min-vh-25 text-center text-muted px-3">
                  <div>
                    <i className="bi bi-graph-down fs-1 d-block mb-2 text-secondary" />
                    <p className="mb-0">No hay metricas registradas para este paciente.</p>
                  </div>
                </div>
              ) : !hasVisibleHistory ? (
                <div className="d-flex align-items-center justify-content-center h-100 min-vh-25 text-center text-muted px-3">
                  <div>
                    <i className="bi bi-calendar-x fs-1 d-block mb-2 text-secondary" />
                    <p className="mb-0">No hay sesiones para el periodo seleccionado.</p>
                  </div>
                </div>
              ) : (
                <ResponsiveContainer width="100%" height="100%" minWidth={0} minHeight={300}>
                  <ComposedChart data={chartData} margin={{ top: 10, right: 10, left: -10, bottom: 0 }}>
                    <CartesianGrid strokeDasharray="3 3" stroke="#e5e7eb" />
                    <XAxis dataKey="fecha" tick={{ fill: '#6b7280', fontSize: 12 }} />
                    {showDetailedView ? (
                      <>
                        <YAxis yAxisId="left" tick={{ fill: '#6b7280', fontSize: 12 }} />
                        {resolvedDiscipline === 'Kinesiology' && (
                          <YAxis yAxisId="right" orientation="right" tick={{ fill: '#6b7280', fontSize: 12 }} />
                        )}
                      </>
                    ) : (
                      <YAxis
                        domain={([min, max]) => {
                          const lower = Math.min(min, 0);
                          const upper = Math.max(max, 0);
                          return [lower, upper];
                        }}
                        allowDecimals={false}
                        tickCount={5}
                        tick={{ fill: '#6b7280', fontSize: 12 }}
                      />
                    )}
                    <Tooltip
                      formatter={(value, name, props) => {
                        if (showDetailedView) {
                          return [value, name];
                        }

                        return [
                          `${evolutionLabels[props?.payload?.generalEvolution] ?? props?.payload?.generalEvolutionLabel ?? value} (${value})`,
                          'Evolucion acumulada',
                        ];
                      }}
                    />
                    {!showDetailedView ? (
                      <Legend verticalAlign="bottom" height={36} />
                    ) : (
                      <Legend verticalAlign="bottom" height={36} payload={detailedLegendPayload} />
                    )}
                    {!showDetailedView && (
                      <ReferenceLine y={0} stroke="#94a3b8" strokeDasharray="4 4" />
                    )}
                    {showDetailedView ? renderDetailedChart() : renderSummaryChart()}
                  </ComposedChart>
                </ResponsiveContainer>
              )}
            </div>

            <div className="patient-metrics-period-nav">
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

            <div className="patient-metrics-history-trigger">
              <button
                type="button"
                className="btn btn-salud flex-fill py-2 rounded-3"
                onClick={onOpenSessionHistory}
              >
                <i className="bi bi-clock-history me-2"></i>
                Ver historial de sesiones
              </button>
              <button
                type="button"
                className="btn btn-outline-secondary flex-fill py-2 rounded-3 fw-semibold"
                onClick={onOpenMedicalHistory}
                disabled={!Number.isFinite(patientId) || patientId <= 0}
              >
                <i className="bi bi-journal-medical me-2"></i>
                Ver Historia Médica del paciente
              </button>
            </div>
          </div>
        </div>

        <div className="col-12 col-lg-5">
          <div className="p-3 rounded-4 border border-light-subtle">
            <h5 className="fw-bold text-dark mb-4 d-flex align-items-center">
              <i className="bi bi-pencil-square text-teal-custom me-2"></i> Registrar Nueva Sesion
            </h5>
            <SessionForm
              discipline={resolvedDiscipline}
              formData={formData}
              options={sessionSelectOptions}
              onSubmit={onSubmit}
              onFieldChange={onFieldChange}
              onFilesChange={onFilesChange}
              onRemoveFile={onRemoveFile}
              onLimitedNumberChange={onLimitedNumberChange}
              isSubmitting={isSubmitting}
              submitLabel={submitLabel}
              onCancel={onCancel}
            />
          </div>
        </div>
      </div>
    </div>
    </div>
  );
}
