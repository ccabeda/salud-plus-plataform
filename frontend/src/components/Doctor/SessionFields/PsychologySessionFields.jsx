import DoctorSelect from './DoctorSelect';

export default function PsychologySessionFields({ formData, options, onFieldChange, onLimitedNumberChange }) {
  return (
    <>
      <div className="row">
        <div className="col-md-6 mb-3">
          <label className="form-label fw-semibold text-secondary small">Estado de Ánimo (1-10)</label>
          <input type="number" min="1" max="10" className="form-control bg-light" value={formData.moodScale ?? ''} onChange={e => onLimitedNumberChange('moodScale', e.target.value, 1, 10, parseInt)} />
        </div>
        <div className="col-md-6 mb-3">
          <label className="form-label fw-semibold text-secondary small">Nivel de Ansiedad (1-10)</label>
          <input type="number" min="1" max="10" className="form-control bg-light" value={formData.anxietyLevel ?? ''} onChange={e => onLimitedNumberChange('anxietyLevel', e.target.value, 1, 10, parseInt)} />
        </div>
      </div>
      <div className="mb-3">
        <label className="form-label fw-semibold text-secondary small">Cumplimiento de Tareas</label>
        <DoctorSelect value={formData.taskCompletion || 'Some'} options={options.taskCompletion} onChange={value => onFieldChange('taskCompletion', value)} />
      </div>
    </>
  );
}
