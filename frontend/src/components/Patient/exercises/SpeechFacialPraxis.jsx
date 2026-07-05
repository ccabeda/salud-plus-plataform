import { useState } from 'react';

export default function SpeechFacialPraxis({ onComplete, onCancel }) {
  const [values, setValues] = useState({
    tongue: false,
    lips: false,
    cheeks: false,
    other: '',
  });

  const hasSelection = values.tongue || values.lips || values.cheeks || values.other.trim();

  const handleSubmit = (event) => {
    event.preventDefault();
    if (!hasSelection) return;
    onComplete(JSON.stringify({
      ...values,
      other: values.other.trim(),
    }));
  };

  const toggle = (field) => {
    setValues((current) => ({ ...current, [field]: !current[field] }));
  };

  return (
    <form className="d-flex flex-column gap-3" onSubmit={handleSubmit}>
      <p className="text-muted mb-0">Marcá las praxias faciales que pudiste realizar.</p>
      <div className="d-flex flex-column gap-2">
        <label className="form-check border rounded-3 p-3 bg-light">
          <input className="form-check-input ms-0 me-2" type="checkbox" checked={values.tongue} onChange={() => toggle('tongue')} />
          <span className="form-check-label fw-semibold">Lengua: mover arriba/abajo</span>
        </label>
        <label className="form-check border rounded-3 p-3 bg-light">
          <input className="form-check-input ms-0 me-2" type="checkbox" checked={values.lips} onChange={() => toggle('lips')} />
          <span className="form-check-label fw-semibold">Labios: inflar y desinflar</span>
        </label>
        <label className="form-check border rounded-3 p-3 bg-light">
          <input className="form-check-input ms-0 me-2" type="checkbox" checked={values.cheeks} onChange={() => toggle('cheeks')} />
          <span className="form-check-label fw-semibold">Mejillas: inflar alternadamente</span>
        </label>
      </div>
      <div>
        <label className="form-label fw-semibold text-secondary small">Otras praxias</label>
        <input
          type="text"
          className="form-control bg-light"
          value={values.other}
          onChange={(event) => setValues((current) => ({ ...current, other: event.target.value }))}
          placeholder="Opcional"
        />
      </div>
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="submit" disabled={!hasSelection}>Completar</button>
      </div>
    </form>
  );
}
