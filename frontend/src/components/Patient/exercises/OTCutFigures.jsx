import { useState } from 'react';

const shapeOptions = ['Círculo', 'Cuadrado', 'Triángulo', 'Estrella'];

export default function OTCutFigures({ onComplete, onCancel }) {
  const [figures, setFigures] = useState(() => shapeOptions.map((shape) => ({ shape, cut: false })));
  const [photo, setPhoto] = useState(null);
  const [isPreviewOpen, setIsPreviewOpen] = useState(false);
  const canSubmit = figures.some((figure) => figure.cut);

  const toggleFigure = (index, checked) => {
    setFigures((currentFigures) => currentFigures.map((figure, figureIndex) => (
      figureIndex === index ? { ...figure, cut: checked } : figure
    )));
  };

  const handleFileChange = (event) => {
    const file = event.target.files?.[0];
    if (!file) {
      setPhoto(null);
      setIsPreviewOpen(false);
      return;
    }

    const reader = new FileReader();
    reader.onload = () => setPhoto(typeof reader.result === 'string' ? reader.result : null);
    reader.readAsDataURL(file);
  };

  const handleSubmit = () => {
    if (!canSubmit) return;
    onComplete(JSON.stringify({ figures, photo }));
  };

  return (
    <div className="d-flex flex-column gap-3">
      <p className="text-muted mb-0">Marcá qué figuras recortaste y, si querés, subí una foto del resultado.</p>
      <div className="d-flex flex-column gap-2">
        {figures.map((figure, index) => (
          <label className="form-check" key={figure.shape}>
            <input className="form-check-input" type="checkbox" checked={figure.cut} onChange={(event) => toggleFigure(index, event.target.checked)} />
            <span className="form-check-label">{figure.shape}</span>
          </label>
        ))}
      </div>
      <div>
        <label className="form-label fw-semibold text-secondary small">Foto del resultado</label>
        <input className="form-control bg-light" type="file" accept="image/*" onChange={handleFileChange} />
      </div>
      {photo && (
        <button className="btn btn-outline-success align-self-start" type="button" onClick={() => setIsPreviewOpen(true)}>
          Ver archivo
        </button>
      )}
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="button" disabled={!canSubmit} onClick={handleSubmit}>Completar</button>
      </div>
      {isPreviewOpen && photo && (
        <div className="modal d-block" tabIndex="-1" style={{ background: 'rgba(0, 0, 0, 0.6)' }}>
          <div className="modal-dialog modal-dialog-centered modal-lg">
            <div className="modal-content border-0 rounded-4">
              <div className="modal-header">
                <h5 className="modal-title">Archivo adjunto</h5>
                <button type="button" className="btn-close" aria-label="Cerrar" onClick={() => setIsPreviewOpen(false)} />
              </div>
              <div className="modal-body text-center">
                <img className="img-fluid rounded-4 border" src={photo} alt="Archivo adjunto del recorte" />
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
