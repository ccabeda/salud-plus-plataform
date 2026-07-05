import { useState } from 'react';
import DatePicker from 'react-datepicker';
import { es } from 'date-fns/locale';
import './AdminForms.css';

function getMedicineUnitLabel(unit) {
  return Number(unit) === 1 ? 'g' : 'mg';
}

function parseDateInput(value) {
  if (!value) return null;
  const [year, month, day] = String(value).split('-').map(Number);
  const date = new Date(year, month - 1, day);
  return Number.isNaN(date.getTime()) ? null : date;
}

function toDateInput(date) {
  if (!(date instanceof Date) || Number.isNaN(date.getTime())) return '';
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
}

export default function CreateInventoryForm({
  inventoryForm,
  formErrors,
  inventoryStatus,
  clinicOptions,
  medicineOptions,
  openInventorySelect,
  onChange,
  onSelect,
  onToggleSelect,
  onSubmit,
}) {
  const [isExpirationCalendarOpen, setIsExpirationCalendarOpen] = useState(false);
  const selectedClinic = clinicOptions.find((clinic) => String(clinic.id) === inventoryForm.clinicId);
  const selectedMedicine = medicineOptions.find((medicine) => String(medicine.id) === inventoryForm.medicineId);
  const selectedMedicineLabel = selectedMedicine
    ? `${selectedMedicine.name}${selectedMedicine.concentration ? ` · ${selectedMedicine.concentration} ${getMedicineUnitLabel(selectedMedicine.unit)}` : ''}`
    : (medicineOptions.length ? 'Seleccioná un medicamento' : 'No hay medicamentos cargados');
  const selectedExpirationDate = parseDateInput(inventoryForm.expirationDate);
  const selectedExpirationLabel = selectedExpirationDate
    ? new Intl.DateTimeFormat('es-AR', { day: '2-digit', month: '2-digit', year: 'numeric' }).format(selectedExpirationDate)
    : 'Seleccionar vencimiento';

  return (
    <form className="admin-form-card" onSubmit={onSubmit} noValidate>
      <div className="admin-card-heading">
        <i className="bi bi-box-seam" />
        <h2>Crear Inventario</h2>
      </div>
      <p>Confirmá la clínica, el medicamento y el lote para el inventario.</p>

      <label>Clínica
        <div className="admin-custom-select">
          <button className={`admin-select-trigger ${formErrors.clinicId ? 'is-invalid' : ''}`} type="button" onClick={() => onToggleSelect(openInventorySelect === 'clinic' ? '' : 'clinic')}>
            <span className="admin-select-value">
              {selectedClinic?.name ?? (clinicOptions.length ? 'Seleccioná una clínica' : 'No hay clínicas cargadas')}
            </span>
            <span className="admin-select-chevron"><i className="bi bi-chevron-down" /></span>
          </button>
          {openInventorySelect === 'clinic' && (
            <div className="admin-select-menu">
              {clinicOptions.map((clinic) => (
                <button className="admin-select-option" key={clinic.id} type="button" onClick={() => onSelect('clinicId', clinic.id)}>
                  <span className="admin-option-main">{clinic.name}</span>
                  {clinic.venue && <span className="admin-option-detail">{clinic.venue}</span>}
                </button>
              ))}
            </div>
          )}
        </div>
        <span className="admin-select-hint">Se listan las clínicas registradas en el sistema.</span>
        {formErrors.clinicId && <span className="admin-field-error">{formErrors.clinicId}</span>}
      </label>

      <label>Medicamento
        <div className="admin-custom-select">
          <button className={`admin-select-trigger ${formErrors.medicineId ? 'is-invalid' : ''}`} type="button" onClick={() => onToggleSelect(openInventorySelect === 'medicine' ? '' : 'medicine')}>
            <span className="admin-select-value">
              {selectedMedicineLabel}
            </span>
            <span className="admin-select-chevron"><i className="bi bi-chevron-down" /></span>
          </button>
          {openInventorySelect === 'medicine' && (
            <div className="admin-select-menu">
              {medicineOptions.map((medicine) => (
                <button className="admin-select-option" key={medicine.id} type="button" onClick={() => onSelect('medicineId', medicine.id)}>
                  <span className="admin-option-main">{medicine.name}</span>
                  <span className="admin-option-detail">
                    {[
                      medicine.concentration ? `${medicine.concentration} ${getMedicineUnitLabel(medicine.unit)}` : '',
                      medicine.description,
                    ].filter(Boolean).join(' · ')}
                  </span>
                </button>
              ))}
            </div>
          )}
        </div>
        <span className="admin-select-hint">Se listan los medicamentos disponibles para inventario.</span>
        {formErrors.medicineId && <span className="admin-field-error">{formErrors.medicineId}</span>}
      </label>

      <label>Precio
        <input className="form-control" name="price" type="number" min="0" step="0.01" value={inventoryForm.price} onChange={onChange} placeholder="Precio del medicamento" aria-invalid={Boolean(formErrors.price)} />
        {formErrors.price && <span className="admin-field-error">{formErrors.price}</span>}
      </label>

      <label>Stock Actual
        <input className="form-control" name="stock" type="number" min="0" step="1" value={inventoryForm.stock} onChange={onChange} placeholder="Cantidad en stock actual" aria-invalid={Boolean(formErrors.stock)} />
        {formErrors.stock && <span className="admin-field-error">{formErrors.stock}</span>}
      </label>

      <label>Stock Mínimo
        <input className="form-control" name="minStock" type="number" min="0" step="1" value={inventoryForm.minStock} onChange={onChange} placeholder="Cantidad mínima en stock" aria-invalid={Boolean(formErrors.minStock)} />
        {formErrors.minStock && <span className="admin-field-error">{formErrors.minStock}</span>}
      </label>

      <label>Vencimiento del Lote
        <div className="admin-inventory-date-picker">
          <button
            type="button"
            className={`admin-select-trigger ${formErrors.expirationDate ? 'is-invalid' : ''}`}
            onClick={() => setIsExpirationCalendarOpen((current) => !current)}
          >
            <span className="admin-select-value">{selectedExpirationLabel}</span>
            <span className="admin-select-chevron"><i className="bi bi-calendar3" /></span>
          </button>
          {isExpirationCalendarOpen && (
            <div className={`admin-inventory-calendar ${formErrors.expirationDate ? 'is-invalid' : ''}`}>
              <DatePicker
                inline
                selected={selectedExpirationDate}
                onChange={(date) => {
                  onChange({ target: { name: 'expirationDate', value: toDateInput(date) } });
                  setIsExpirationCalendarOpen(false);
                }}
                minDate={new Date()}
                locale={es}
                dateFormat="dd/MM/yyyy"
                calendarClassName="appointment-inline-calendar"
                showPopperArrow={false}
              />
            </div>
          )}
        </div>
        {formErrors.expirationDate && <span className="admin-field-error">{formErrors.expirationDate}</span>}
      </label>

      {inventoryStatus && (
        <div className={`alert alert-${inventoryStatus.type} mt-3`} role="alert">
          {inventoryStatus.message}
        </div>
      )}

      <button className="btn btn-salud dashboard-submit-button" type="submit">Crear Inventario</button>
    </form>
  );
}
