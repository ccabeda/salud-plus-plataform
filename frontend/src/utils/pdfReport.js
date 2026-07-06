const disciplineNames = {
  Kinesiology: 'Kinesiologia',
  SpeechTherapy: 'Fonoaudiologia',
  Occupational: 'Terapia ocupacional',
  OccupationalTherapy: 'Terapia ocupacional',
  Psychology: 'Psicologia',
};

const metricLabels = {
  fecha: 'Fecha',
  timestamp: 'Hora',
  result: 'Resultado',
  generalEvolution: 'Evolucion',
  observations: 'Observaciones',
  'Escala Dolor': 'Escala dolor',
  'Rango Movimiento': 'Rango movimiento',
  'Fuerza Muscular': 'Fuerza muscular',
  Inteligibilidad: 'Inteligibilidad',
  Independencia: 'Independencia',
  'Estado Animo': 'Estado de animo',
  'Nivel Ansiedad': 'Nivel de ansiedad',
};

const getValue = (source, key) => (
  source?.[key] ?? source?.[`${key.charAt(0).toUpperCase()}${key.slice(1)}`]
);

const getPersonName = (person, fallback) => {
  const fullName = [person?.name ?? person?.Name, person?.surname ?? person?.Surname]
    .filter(Boolean)
    .join(' ')
    .trim();

  return fullName || person?.fullName || person?.FullName || person?.email || fallback;
};

const formatDateTime = (value) => {
  if (!value) return 'Sin fecha';

  const date = new Date(value);

  if (Number.isNaN(date.getTime())) return String(value);

  return date.toLocaleString('es-AR', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  });
};

const getReportFilename = (patient) => {
  const patientName = getPersonName(patient, 'paciente')
    .toLowerCase()
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .replace(/[^a-z0-9]+/g, '-')
    .replace(/^-|-$/g, '');
  const date = new Date().toISOString().slice(0, 10);

  return `reporte-clinico-${patientName || 'paciente'}-${date}.pdf`;
};

const addHeader = (doc, patient, professional, discipline) => {
  doc.setFillColor(11, 124, 124);
  doc.rect(0, 0, 210, 28, 'F');
  doc.setTextColor(255, 255, 255);
  doc.setFontSize(18);
  doc.setFont('helvetica', 'bold');
  doc.text('Salud+', 14, 13);
  doc.setFontSize(14);
  doc.text('Reporte Clinico', 14, 22);

  doc.setTextColor(18, 48, 68);
  doc.setFontSize(10);
  doc.setFont('helvetica', 'normal');
  doc.text(`Fecha de emision: ${formatDateTime(new Date().toISOString())}`, 14, 38);
  doc.text(`Paciente: ${getPersonName(patient, 'Paciente')}`, 14, 46);
  doc.text(`Profesional: ${getPersonName(professional, 'Profesional')}`, 14, 54);
  doc.text(`Disciplina: ${disciplineNames[discipline] ?? discipline ?? 'No especificada'}`, 14, 62);
};

const getMetricColumns = (rows) => {
  const preferredKeys = [
    'fecha',
    'timestamp',
    'result',
    'generalEvolution',
    'Escala Dolor',
    'Rango Movimiento',
    'Fuerza Muscular',
    'Inteligibilidad',
    'Independencia',
    'Estado Animo',
    'Nivel Ansiedad',
    'observations',
  ];

  return preferredKeys.filter(key => rows.some(row => row[key] !== undefined && row[key] !== null && row[key] !== ''));
};

const addMetricsTable = (doc, autoTable, metricsHistory, chartData, startY = 78) => {
  const rows = chartData.length > 0 ? chartData : metricsHistory;

  if (!Array.isArray(rows) || rows.length === 0) {
    doc.setFontSize(10);
    doc.setTextColor(100, 116, 139);
    doc.text('No hay metricas registradas para este paciente.', 14, startY);
    return startY + 10;
  }

  const columns = getMetricColumns(rows);

  autoTable(doc, {
    startY,
    head: [columns.map(column => metricLabels[column] ?? column)],
    body: rows.map(row => columns.map(column => String(row[column] ?? ''))),
    styles: { fontSize: 8, cellPadding: 2 },
    headStyles: { fillColor: [11, 124, 124], textColor: 255 },
    alternateRowStyles: { fillColor: [245, 249, 250] },
    margin: { left: 14, right: 14 },
  });

  return doc.lastAutoTable?.finalY ? doc.lastAutoTable.finalY + 8 : startY + 20;
};

const addChartImage = async (doc, chartElement, startY) => {
  if (!chartElement) return false;

  const { default: html2canvas } = await import('html2canvas');
  const canvas = await html2canvas(chartElement, {
    backgroundColor: '#ffffff',
    scale: 2,
    useCORS: true,
  });
  const imageData = canvas.toDataURL('image/png');
  const imageWidth = 182;
  const imageHeight = Math.min((canvas.height * imageWidth) / canvas.width, 95);

  doc.addImage(imageData, 'PNG', 14, startY, imageWidth, imageHeight);
  return true;
};

const addMedicalHistories = (doc, autoTable, medicalHistories) => {
  doc.addPage();
  doc.setTextColor(18, 48, 68);
  doc.setFontSize(14);
  doc.setFont('helvetica', 'bold');
  doc.text('Historia medica', 14, 18);

  const sortedHistories = [...(medicalHistories ?? [])].sort((first, second) => {
    const firstDate = new Date(getValue(first, 'createdAt') ?? 0);
    const secondDate = new Date(getValue(second, 'createdAt') ?? 0);

    return secondDate.getTime() - firstDate.getTime();
  });

  if (sortedHistories.length === 0) {
    doc.setFontSize(10);
    doc.setFont('helvetica', 'normal');
    doc.setTextColor(100, 116, 139);
    doc.text('Sin historia medica registrada para este paciente.', 14, 30);
    return;
  }

  autoTable(doc, {
    startY: 28,
    head: [['Fecha', 'Detalle']],
    body: sortedHistories.map(item => [
      formatDateTime(getValue(item, 'createdAt')),
      getValue(item, 'details') || 'Sin detalle registrado.',
    ]),
    styles: { fontSize: 9, cellPadding: 3, valign: 'top' },
    columnStyles: {
      0: { cellWidth: 38 },
      1: { cellWidth: 140 },
    },
    headStyles: { fillColor: [11, 124, 124], textColor: 255 },
    alternateRowStyles: { fillColor: [245, 249, 250] },
    margin: { left: 14, right: 14 },
  });
};

export async function generateClinicalReport({
  patient,
  professional,
  discipline,
  metricsHistory = [],
  medicalHistories = [],
  chartData = [],
  chartElement = null,
}) {
  const [{ jsPDF }, autoTableModule] = await Promise.all([
    import('jspdf'),
    import('jspdf-autotable'),
  ]);
  const autoTable = autoTableModule.default;
  const doc = new jsPDF({ orientation: 'portrait', unit: 'mm', format: 'a4' });

  addHeader(doc, patient, professional, discipline);

  doc.setFontSize(13);
  doc.setTextColor(18, 48, 68);
  doc.setFont('helvetica', 'bold');
  doc.text('Evolucion clinica', 14, 74);

  let chartAdded = false;

  try {
    chartAdded = await addChartImage(doc, chartElement, 80);
  } catch {
    // Si falla la captura del gráfico, se usa la tabla como respaldo.
  }

  if (!chartAdded) {
    addMetricsTable(doc, autoTable, metricsHistory, chartData, 82);
  }

  addMedicalHistories(doc, autoTable, medicalHistories);
  doc.save(getReportFilename(patient));
}
