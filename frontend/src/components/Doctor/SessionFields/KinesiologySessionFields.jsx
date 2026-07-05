import DoctorSelect from './DoctorSelect';

export default function KinesiologySessionFields({ formData, options, onFieldChange, onLimitedNumberChange }) {
  return (
    <>
      <div className="row">
        <div className="col-md-6 mb-3">
          <label className="form-label fw-semibold text-secondary small">Escala de Dolor (1-10)</label>
          <input type="number" min="1" max="10" className="form-control bg-light" value={formData.painScale ?? ''} onChange={e => onLimitedNumberChange('painScale', e.target.value, 1, 10, parseInt)} />
        </div>
        <div className="col-md-6 mb-3">
          <label className="form-label fw-semibold text-secondary small">Rango de Movimiento (0-100°)</label>
          <input type="number" step="any" min="0" max="100" className="form-control bg-light" value={formData.rangeOfMotion ?? ''} onChange={e => onLimitedNumberChange('rangeOfMotion', e.target.value, 0, 100, parseFloat)} />
        </div>
      </div>
      <div className="row">
        <div className="col-md-6 mb-3">
          <label className="form-label fw-semibold text-secondary small">Fuerza Muscular (1-5)</label>
          <input type="number" min="1" max="5" className="form-control bg-light" value={formData.muscleStrength ?? ''} onChange={e => onLimitedNumberChange('muscleStrength', e.target.value, 1, 5, parseInt)} />
        </div>
        <div className="col-md-6 mb-3">
          <label className="form-label fw-semibold text-secondary small">Marcha</label>
          <DoctorSelect value={formData.gait || 'Independent'} options={options.gait} onChange={value => onFieldChange('gait', value)} />
        </div>
      </div>
      <div className="row">
        <div className="col-md-6 mb-3">
          <label className="form-label fw-semibold text-secondary small">Edema</label>
          <DoctorSelect value={formData.edema || 'None'} options={options.edema} onChange={value => onFieldChange('edema', value)} />
        </div>
        <div className="col-md-6 mb-3">
          <label className="form-label fw-semibold text-secondary small">Test Funcional</label>
          <DoctorSelect value={formData.functionalTest || 'TimedUpAndGo'} options={options.functionalTest} onChange={value => onFieldChange('functionalTest', value)} />
        </div>
      </div>
      <div className="mb-3">
        <label className="form-label fw-semibold text-secondary small">Resultado del Test Funcional</label>
        <textarea className="form-control bg-light doctor-fixed-textarea" rows="2" maxLength="500" value={formData.functionalTestResult || ''} onChange={e => onFieldChange('functionalTestResult', e.target.value)} placeholder="Notas y resultados cuantitativos (máx. 500 caracteres)" />
      </div>
    </>
  );
}
