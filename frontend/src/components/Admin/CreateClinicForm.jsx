import './AdminForms.css';

export default function CreateClinicForm({ clinicForm, formErrors, clinicStatus, onChange, onSubmit }) {
  return (
    <form className="admin-form-card" onSubmit={onSubmit} noValidate>
      <div className="admin-card-heading">
        <i className="bi bi-hospital" />
        <h2>Datos de la Clínica</h2>
      </div>
      <p>Ingresá la información básica de la clínica.</p>

      <label>Nombre de la Clínica
        <input className="form-control" name="name" value={clinicForm.name} onChange={onChange} placeholder="Nombre de la clínica" aria-invalid={Boolean(formErrors.name)} />
        {formErrors.name && <span className="admin-field-error">{formErrors.name}</span>}
      </label>
      <label>Dirección (Sede)
        <input className="form-control" name="venue" value={clinicForm.venue} onChange={onChange} placeholder="Dirección de la clínica" aria-invalid={Boolean(formErrors.venue)} />
        {formErrors.venue && <span className="admin-field-error">{formErrors.venue}</span>}
      </label>
      <label>Teléfono de Contacto
        <input className="form-control" name="phoneNumber" value={clinicForm.phoneNumber} onChange={onChange} placeholder="Número telefónico" inputMode="numeric" aria-invalid={Boolean(formErrors.phoneNumber)} />
        {formErrors.phoneNumber && <span className="admin-field-error">{formErrors.phoneNumber}</span>}
      </label>

      {clinicStatus && (
        <div className={`alert alert-${clinicStatus.type} mt-3`} role="alert">
          {clinicStatus.message}
        </div>
      )}

      <button className="btn btn-salud dashboard-submit-button" type="submit">Guardar Clínica</button>
    </form>
  );
}
