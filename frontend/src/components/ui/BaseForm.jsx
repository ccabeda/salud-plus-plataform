import './BaseForm.css';

export default function BaseForm({
  title,
  subtitle,
  onSubmit,
  onCancel,
  isSubmitting = false,
  submitLabel = 'Guardar',
  cancelLabel = 'Cancelar',
  children,
  className = '',
}) {
  return (
    <div className={`base-form-wrapper ${className}`}>
      {title && (
        <div className="base-form-header">
          <h4 className="fw-bold mb-1 text-teal-custom">{title}</h4>
          {subtitle && <p className="base-form-subtitle mb-0">{subtitle}</p>}
        </div>
      )}

      <form onSubmit={onSubmit} noValidate>
        {children}

        <div className="base-form-actions">
          <button
            type="submit"
            className="btn btn-salud flex-fill py-2 rounded-3 fw-bold"
            disabled={isSubmitting}
          >
            {isSubmitting ? (
              <>
                <span className="spinner-border spinner-border-sm me-2" aria-hidden="true" />
                Guardando...
              </>
            ) : submitLabel}
          </button>
          {onCancel && (
            <button
              type="button"
              className="btn btn-outline-secondary py-2 px-3 rounded-3"
              onClick={onCancel}
              disabled={isSubmitting}
            >
              {cancelLabel}
            </button>
          )}
        </div>
      </form>
    </div>
  );
}
