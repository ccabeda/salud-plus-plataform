import DoctorSelect from './DoctorSelect';

export default function SpeechTherapySessionFields({ formData, options, onFieldChange, onLimitedNumberChange }) {
  return (
    <>
      <div className="row">
        <div className="col-md-6 mb-3">
          <label className="form-label fw-semibold text-secondary small">Inteligibilidad del Habla (0-100%)</label>
          <input type="number" step="any" min="0" max="100" className="form-control bg-light" value={formData.speechIntelligibility ?? ''} onChange={e => onLimitedNumberChange('speechIntelligibility', e.target.value, 0, 100, parseFloat)} />
        </div>
        <div className="col-md-6 mb-3">
          <label className="form-label fw-semibold text-secondary small">Fluidez del Habla</label>
          <DoctorSelect value={formData.fluency || 'Normal'} options={options.fluency} onChange={value => onFieldChange('fluency', value)} />
        </div>
      </div>
      <div className="row">
        <div className="col-md-6 mb-3">
          <label className="form-label fw-semibold text-secondary small">Tono Vocal</label>
          <DoctorSelect value={formData.vocalPitch || 'Normal'} options={options.vocalPitch} onChange={value => onFieldChange('vocalPitch', value)} />
        </div>
        <div className="col-md-6 mb-3">
          <label className="form-label fw-semibold text-secondary small">Velocidad del Habla</label>
          <DoctorSelect value={formData.speechRate || 'Normal'} options={options.speechRate} onChange={value => onFieldChange('speechRate', value)} />
        </div>
      </div>
      <div className="mb-3">
        <label className="form-label fw-semibold text-secondary small">Comprensión Auditiva</label>
        <DoctorSelect value={formData.auditoryComprehencion || 'Preserved'} options={options.auditoryComprehencion} onChange={value => onFieldChange('auditoryComprehencion', value)} />
      </div>
    </>
  );
}
