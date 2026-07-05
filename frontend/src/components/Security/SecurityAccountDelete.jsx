import { useState } from 'react';
import './SecurityAccountDelete.css';

export default function SecurityAccountDelete({ onBack, onDelete, isDeleting }) {
  const [isConfirmingDelete, setIsConfirmingDelete] = useState(false);

  return (
    <section className="admin-page-section security-account-section">
      <button className="admin-back-button" type="button" onClick={onBack}>
        <i className="bi bi-arrow-left" /> Volver al inicio
      </button>
      <div className="security-account-card">
        <div className="security-account-icon">
          <i className="bi bi-lock-fill" />
        </div>
        <div>
          <span className="context-eyebrow">Seguridad</span>
          <h1>Borrar mi usuario</h1>
          <p>Esta acción elimina tu cuenta actual y cierra la sesión. No se puede deshacer desde el sistema.</p>
          {isConfirmingDelete ? (
            <div className="security-account-confirmation">
              <strong>¿Estás seguro?</strong>
              <span>Si continuás, tu usuario se eliminará definitivamente.</span>
              <div className="security-account-actions">
                <button className="btn btn-outline-secondary security-account-cancel-button" type="button" onClick={() => setIsConfirmingDelete(false)} disabled={isDeleting}>
                  Cancelar
                </button>
                <button className="btn btn-danger security-account-delete-button" type="button" onClick={onDelete} disabled={isDeleting}>
                  {isDeleting ? 'Borrando...' : 'Sí, borrar cuenta'}
                </button>
              </div>
            </div>
          ) : (
            <button className="btn btn-danger security-account-delete-button" type="button" onClick={() => setIsConfirmingDelete(true)} disabled={isDeleting}>
              Borrar mi usuario
            </button>
          )}
        </div>
      </div>
    </section>
  );
}
