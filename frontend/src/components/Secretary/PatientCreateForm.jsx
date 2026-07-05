import { useState } from 'react';
import BaseForm from '../ui/BaseForm';
import DniScanner from './DniScanner';
import { mapDniToPatientForm, parseDniPdf417 } from '../../utils/dniParser';
import '../ui/fields.css';

export default function PatientCreateForm({
  newPatientData,
  newPatientErrors,
  isCreatingPatient = false,
  onFieldChange,
  onSubmit,
  onCancel,
}) {
  const [showScanner, setShowScanner] = useState(false);
  const [showPassword, setShowPassword] = useState(false);
  const [scanStatus, setScanStatus] = useState('');

  const handleScan = (rawText) => {
    const parsed = parseDniPdf417(rawText);

    if (!parsed) {
      setScanStatus('No se pudieron leer los datos del DNI. Intentá de nuevo.');
      return;
    }

    const formData = mapDniToPatientForm(parsed);
    onFieldChange('name', formData.name);
    onFieldChange('surname', formData.surname);
    onFieldChange('dni', formData.dni);
    setScanStatus('');
    window.setTimeout(() => setShowScanner(false), 700);
  };

  return (
    <>
      <BaseForm
        title="Nuevo Paciente"
        onSubmit={onSubmit}
        onCancel={onCancel}
        isSubmitting={isCreatingPatient}
        submitLabel="Registrar Paciente"
      >
        <div className="mb-3">
          <button
            type="button"
            className="btn dni-scan-button w-100 py-2 rounded-3 fw-bold mb-3"
            onClick={() => {
              setShowScanner(true);
              setScanStatus('');
            }}
          >
            <i className="bi bi-upc-scan me-2" />
            Escanear DNI
          </button>
          {scanStatus && <div className="dni-scan-status">{scanStatus}</div>}
        </div>

        <div className="mb-3">
          <label className="form-label fw-semibold text-secondary small">Nombre Completo</label>
          <input type="text" className="form-control bg-light" placeholder="Nombre del paciente" value={newPatientData.name} onChange={(event) => onFieldChange('name', event.target.value)} aria-invalid={Boolean(newPatientErrors.name)} />
          {newPatientErrors.name && <span className="field-error">{newPatientErrors.name}</span>}
        </div>

        <div className="mb-3">
          <label className="form-label fw-semibold text-secondary small">Apellido</label>
          <input type="text" className="form-control bg-light" placeholder="Apellido del paciente" value={newPatientData.surname} onChange={(event) => onFieldChange('surname', event.target.value)} aria-invalid={Boolean(newPatientErrors.surname)} />
          {newPatientErrors.surname && <span className="field-error">{newPatientErrors.surname}</span>}
        </div>

        <div className="mb-3">
          <label className="form-label fw-semibold text-secondary small">DNI</label>
          <input type="text" className="form-control bg-light" placeholder="Número de DNI" value={newPatientData.dni} onChange={(event) => onFieldChange('dni', event.target.value)} inputMode="numeric" />
        </div>

        <div className="mb-3">
          <label className="form-label fw-semibold text-secondary small">Email</label>
          <input type="email" className="form-control bg-light" placeholder="ejemplo@email.com" value={newPatientData.email} onChange={(event) => onFieldChange('email', event.target.value)} aria-invalid={Boolean(newPatientErrors.email)} />
          {newPatientErrors.email && <span className="field-error">{newPatientErrors.email}</span>}
        </div>

        <div className="mb-3">
          <label className="form-label fw-semibold text-secondary small">Contraseña</label>
          <div className="input-group">
            <input type={showPassword ? 'text' : 'password'} className="form-control bg-light" placeholder="Contraseña del paciente" value={newPatientData.password} onChange={(event) => onFieldChange('password', event.target.value)} aria-invalid={Boolean(newPatientErrors.password)} />
            <button
              type="button"
              className="btn patient-password-toggle"
              onClick={() => setShowPassword((current) => !current)}
              aria-label={showPassword ? 'Ocultar contraseña' : 'Mostrar contraseña'}
              title={showPassword ? 'Ocultar contraseña' : 'Mostrar contraseña'}
            >
              <i className={`bi ${showPassword ? 'bi-eye-slash' : 'bi-eye'}`} />
            </button>
          </div>
          {newPatientErrors.password && <span className="field-error">{newPatientErrors.password}</span>}
        </div>
        <div className="mb-4">
          <label className="form-label fw-semibold text-secondary small">Teléfono</label>
          <input type="tel" className="form-control bg-light" placeholder="Número telefónico" value={newPatientData.phone} onChange={(event) => onFieldChange('phone', event.target.value)} inputMode="numeric" aria-invalid={Boolean(newPatientErrors.phone)} />
          {newPatientErrors.phone && <span className="field-error">{newPatientErrors.phone}</span>}
        </div>
      </BaseForm>

      {showScanner && (
        <DniScanner
          onScan={handleScan}
          onClose={() => {
            setShowScanner(false);
            setScanStatus('');
          }}
        />
      )}
    </>
  );
}
