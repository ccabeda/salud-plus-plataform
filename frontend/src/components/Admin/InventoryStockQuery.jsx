import { formatPrice } from '../../services/clinicService';
import './AdminInventory.css';

export default function InventoryStockQuery({
  clinicOptions,
  medicineOptions,
  stockQuery,
  formErrors,
  stockResult,
  stockStatus,
  openInventorySelect,
  onToggleSelect,
  onSelect,
  onSubmit,
  onCloseStatus,
  deleteExpiredStatus,
  handleDeleteExpired,
  closeDeleteExpiredStatus,
}) {
  const selectedClinic = clinicOptions.find((clinic) => String(clinic.id) === stockQuery.clinicId);
  const selectedMedicine = medicineOptions.find((medicine) => String(medicine.id) === stockQuery.medicineId);

  return (
    <>
      <div className="admin-inventory-grid">
        <form className="admin-option-card active" onSubmit={onSubmit} noValidate>
          <span className="admin-option-icon search"><i className="bi bi-search" /></span>
          <div>
            <h3>Consultar stock específico por clínica</h3>
            <p>Consultá el stock, precio y disponibilidad de un medicamento en una clínica específica.</p>
            <div className="admin-stock-fields">
              <div className="admin-stock-field">
                <div className="admin-custom-select">
                  <button
                    className={`admin-select-trigger ${formErrors.clinicId ? 'is-invalid' : ''}`}
                    type="button"
                    onClick={() => onToggleSelect(openInventorySelect === 'stockClinic' ? '' : 'stockClinic')}
                  >
                    <span className="admin-select-value">
                      {selectedClinic?.name ?? (clinicOptions.length ? 'Seleccioná una clínica' : 'No hay clínicas cargadas')}
                    </span>
                    <span className="admin-select-chevron"><i className="bi bi-chevron-down" /></span>
                  </button>
                  {openInventorySelect === 'stockClinic' && (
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
                {formErrors.clinicId && <span className="admin-field-error">{formErrors.clinicId}</span>}
              </div>
              <div className="admin-stock-field">
                <div className="admin-custom-select">
                  <button
                    className={`admin-select-trigger ${formErrors.medicineId ? 'is-invalid' : ''}`}
                    type="button"
                    onClick={() => onToggleSelect(openInventorySelect === 'stockMedicine' ? '' : 'stockMedicine')}
                  >
                    <span className="admin-select-value">
                      {selectedMedicine?.name ?? (medicineOptions.length ? 'Seleccioná un medicamento' : 'No hay medicamentos cargados')}
                    </span>
                    <span className="admin-select-chevron"><i className="bi bi-chevron-down" /></span>
                  </button>
                  {openInventorySelect === 'stockMedicine' && (
                    <div className="admin-select-menu">
                      {medicineOptions.map((medicine) => (
                        <button className="admin-select-option" key={medicine.id} type="button" onClick={() => onSelect('medicineId', medicine.id)}>
                          <span className="admin-option-main">{medicine.name}</span>
                          {medicine.description && <span className="admin-option-detail">{medicine.description}</span>}
                        </button>
                      ))}
                    </div>
                  )}
                </div>
                {formErrors.medicineId && <span className="admin-field-error">{formErrors.medicineId}</span>}
              </div>
              <button className="btn btn-salud" type="submit">Consultar</button>
            </div>
          </div>
          <i className="bi bi-chevron-right admin-option-arrow" />
        </form>

        <form className="admin-option-card admin-option-card-secondary" onSubmit={handleDeleteExpired} noValidate>
          <span className="admin-option-icon warning"><i className="bi bi-trash3" /></span>
          <div>
            <h3>Eliminar medicamentos vencidos</h3>
            <p>Esta acción usa la misma clínica elegida arriba en la consulta de inventario.</p>
            <div className="admin-delete-expired-fields">
              <div className="admin-stock-field">
                <label className="admin-delete-expired-label" htmlFor="delete-expired-clinic">
                  Clínica seleccionada
                </label>
                <textarea
                  id="delete-expired-clinic"
                  className="form-control admin-delete-expired-textarea"
                  rows="2"
                  value={
                    selectedClinic
                      ? `${selectedClinic.name}${selectedClinic.venue ? ` - ${selectedClinic.venue}` : ''}`
                      : 'Primero seleccioná una clínica en consultar stock.'
                  }
                  readOnly
                />
                <div className="btn btn-salud">
                <button className="btn btn-salud" type="submit">Eliminar vencidos</button>
              </div>
              </div>
              
            </div>
          </div>
        </form>
      </div>

      {stockResult && (
        <div className="admin-result-panel">
          <div className="admin-result-heading">
            <div>
              <span>Resultado de inventario</span>
              <strong>{stockResult.medicineName}</strong>
            </div>
          </div>

          <div className="admin-result-grid">
            <div>
              <span>Clínica</span>
              <strong>{stockResult.clinicName}</strong>
            </div>
            <div>
              <span>Stock disponible</span>
              <strong>{stockResult.stock} {Number(stockResult.stock) === 1 ? 'unidad' : 'unidades'}</strong>
            </div>
            <div>
              <span>Precio unitario</span>
              <strong>{formatPrice(stockResult.price)}</strong>
            </div>
          </div>
        </div>
      )}

      {stockStatus.message && (
        <div className={`admin-stock-status admin-stock-status-${stockStatus.type}`} role="alert">
          <span>{stockStatus.message}</span>
          <button type="button" onClick={onCloseStatus} aria-label="Cerrar mensaje">
            <i className="bi bi-x-lg" />
          </button>
        </div>
      )}

      {deleteExpiredStatus.message && (
        <div className={`admin-stock-status admin-stock-status-${deleteExpiredStatus.type}`} role="alert">
          <span>{deleteExpiredStatus.message}</span>
          <button type="button" onClick={closeDeleteExpiredStatus} aria-label="Cerrar mensaje">
            <i className="bi bi-x-lg" />
          </button>
        </div>
      )}
    </>
  );
}
