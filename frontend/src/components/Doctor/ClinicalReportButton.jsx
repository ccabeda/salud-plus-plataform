import { useState } from 'react';
import { getAuthToken } from '../../services/authStorageService';
import { fetchMedicalHistoriesByPatient } from '../../services/historyService';
import { generateClinicalReport } from '../../utils/pdfReport';

export default function ClinicalReportButton({
  patient,
  professional,
  discipline,
  metricsHistory,
  chartData,
  chartRef,
  className,
}) {
  const [loading, setLoading] = useState(false);
  const patientId = Number(patient?.id);

  const handleDownload = async () => {
    if (!Number.isFinite(patientId) || patientId <= 0 || loading) {
      return;
    }

    setLoading(true);

    try {
      const token = getAuthToken();
      let medicalHistories = [];

      try {
        medicalHistories = await fetchMedicalHistoriesByPatient(patientId, token);
      } catch {
        medicalHistories = [];
      }

      await generateClinicalReport({
        patient,
        professional: professional || { name: 'Profesional' },
        discipline,
        metricsHistory: metricsHistory || [],
        medicalHistories: Array.isArray(medicalHistories) ? medicalHistories : [],
        chartData: chartData || [],
        chartElement: chartRef?.current ?? null,
      });
    } finally {
      setLoading(false);
    }
  };

  return (
    <button
      type="button"
      className={`btn ${className || 'btn-outline-secondary btn-sm rounded-3 px-3'}`}
      onClick={handleDownload}
      disabled={loading || !Number.isFinite(patientId) || patientId <= 0}
    >
      <i className={`bi ${loading ? 'bi-arrow-repeat' : 'bi-file-pdf'} me-1`} />
      {loading ? 'Generando...' : 'Descargar reporte clinico'}
    </button>
  );
}
