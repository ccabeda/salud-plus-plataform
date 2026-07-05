import DoctorSelect from './SessionFields/DoctorSelect';
import KinesiologySessionFields from './SessionFields/KinesiologySessionFields';
import OccupationalSessionFields from './SessionFields/OccupationalSessionFields';
import SpeechTherapySessionFields from './SessionFields/SpeechTherapySessionFields';
import PsychologySessionFields from './SessionFields/PsychologySessionFields';
import BaseForm from '../ui/BaseForm';
import './SessionForm.css';

function DisciplineFields({ discipline, formData, options, onFieldChange, onLimitedNumberChange }) {
  const props = { formData, options, onFieldChange, onLimitedNumberChange };

  if (discipline === 'Kinesiology') {
    return <KinesiologySessionFields {...props} />;
  }

  if (discipline === 'SpeechTherapy') {
    return <SpeechTherapySessionFields {...props} />;
  }

  if (discipline === 'Occupational') {
    return <OccupationalSessionFields {...props} />;
  }

  if (discipline === 'Psychology') {
    return <PsychologySessionFields {...props} />;
  }

  return null;
}

export default function SessionForm({
  discipline,
  formData,
  options,
  onSubmit,
  onCancel,
  onFieldChange,
  onLimitedNumberChange,
  onFilesChange,
  onRemoveFile,
  isSubmitting = false,
  submitLabel = 'Guardar Sesion',
}) {
  const files = Array.isArray(formData.files) ? formData.files : [];
  const filesLabel = files.length === 0
    ? 'Seleccionar archivos'
    : files.length === 1
      ? files[0].name
      : `${files.length} archivos seleccionados`;

  return (
    <BaseForm
      onSubmit={onSubmit}
      onCancel={onCancel}
      isSubmitting={isSubmitting}
      submitLabel={submitLabel}
    >
      <div className="row">
        <div className="col-md-6 mb-3">
          <label className="form-label fw-semibold text-secondary small">Resultado</label>
          <DoctorSelect value={formData.result || 'Continue'} options={options.result} onChange={(value) => onFieldChange('result', value)} />
        </div>
        <div className="col-md-6 mb-3">
          <label className="form-label fw-semibold text-secondary small">Evolucion General</label>
          <DoctorSelect value={formData.generalEvolution || 'Stable'} options={options.generalEvolution} onChange={(value) => onFieldChange('generalEvolution', value)} />
        </div>
      </div>
      <hr className="my-3 text-secondary opacity-25" />
      <DisciplineFields
        discipline={discipline}
        formData={formData}
        options={options}
        onFieldChange={onFieldChange}
        onLimitedNumberChange={onLimitedNumberChange}
      />
      <hr className="my-3 text-secondary opacity-25" />
      <div className="mb-4">
        <label className="form-label fw-semibold text-secondary small">Observaciones Generales</label>
        <textarea
          className="form-control bg-light doctor-fixed-textarea"
          rows="3"
          maxLength="500"
          value={formData.observations || ''}
          onChange={(e) => onFieldChange('observations', e.target.value)}
          placeholder="Anadir notas clinicas adicionales (max. 500 caracteres)"
        />
      </div>
      <div className="doctor-attachments mb-4">
        <label className="form-label fw-semibold text-secondary small">Archivos adjuntos</label>
        <div className="input-group doctor-file-input-group">
          <span className="input-group-text">Adjuntos</span>
          <label className="form-control doctor-file-control" htmlFor="doctor-session-files">
            <span>{filesLabel}</span>
            <input
              id="doctor-session-files"
              type="file"
              multiple
              accept=".pdf,.png,.jpg,.jpeg,.txt,.doc,.docx,.mp3,.wav,.ogg,.m4a,.mp4,.webm,.mov,.avi,audio/*,video/*"
              disabled={isSubmitting}
              onChange={(event) => {
                onFilesChange?.(Array.from(event.target.files ?? []));
                event.target.value = '';
              }}
            />
          </label>
        </div>
        <div className="form-text">Podes adjuntar documentos, imagenes, audio o video.</div>
        {files.length > 0 && (
          <div className="doctor-file-chip-list">
            {files.map((file) => (
              <button
                className="doctor-file-chip"
                key={`${file.name}-${file.size}-${file.lastModified}`}
                type="button"
                disabled={isSubmitting}
                onClick={() => onRemoveFile?.(file)}
              >
                <span>{file.name}</span>
                <i className="bi bi-x-lg" />
              </button>
            ))}
          </div>
        )}
      </div>
    </BaseForm>
  );
}
