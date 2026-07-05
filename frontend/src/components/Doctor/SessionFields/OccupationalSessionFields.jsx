import DoctorSelect from './DoctorSelect';

export default function OccupationalSessionFields({ formData, options, onFieldChange, onLimitedNumberChange }) {
  return (
    <>
      <div className="row">
        <div className="col-md-6 mb-3">
          <label className="form-label fw-semibold text-secondary small">Escala de Independencia (1-10)</label>
          <input type="number" min="1" max="10" className="form-control bg-light" value={formData.independenceScale ?? ''} onChange={e => onLimitedNumberChange('independenceScale', e.target.value, 1, 10, parseInt)} />
        </div>
        <div className="col-md-6 mb-3">
          <label className="form-label fw-semibold text-secondary small">Orientación Temporal/Espacial</label>
          <DoctorSelect value={formData.orientation || 'Oriented'} options={options.orientation} onChange={value => onFieldChange('orientation', value)} />
        </div>
      </div>
      <div className="row">
        <div className="col-md-6 mb-3">
          <label className="form-label fw-semibold text-secondary small">Motricidad Fina</label>
          <DoctorSelect value={formData.fineMotorSkills || 'Functional'} options={options.motorSkills} onChange={value => onFieldChange('fineMotorSkills', value)} />
        </div>
        <div className="col-md-6 mb-3">
          <label className="form-label fw-semibold text-secondary small">Motricidad Gruesa</label>
          <DoctorSelect value={formData.grossMotorSkills || 'Functional'} options={options.motorSkills} onChange={value => onFieldChange('grossMotorSkills', value)} />
        </div>
      </div>
      <div className="row">
        <div className="col-md-6 mb-3">
          <label className="form-label fw-semibold text-secondary small">Atención</label>
          <DoctorSelect value={formData.attention || 'Preserved'} options={options.preservedAltered} onChange={value => onFieldChange('attention', value)} />
        </div>
        <div className="col-md-6 mb-3">
          <label className="form-label fw-semibold text-secondary small">Memoria</label>
          <DoctorSelect value={formData.memory || 'Preserved'} options={options.preservedAltered} onChange={value => onFieldChange('memory', value)} />
        </div>
      </div>
    </>
  );
}
