import { useEffect, useState } from 'react';

const clothes = ['Remera', 'Pantalón', 'Media', 'Toalla', 'Buzo'];

export default function OTFoldClothes({ onComplete, onCancel }) {
  const [selectedItems, setSelectedItems] = useState([]);
  const [totalSeconds, setTotalSeconds] = useState(0);
  const [isRunning, setIsRunning] = useState(false);
  const canSubmit = selectedItems.length > 0 && totalSeconds > 0;

  useEffect(() => {
    if (!isRunning) return undefined;
    const timerId = window.setInterval(() => setTotalSeconds((current) => current + 1), 1000);
    return () => window.clearInterval(timerId);
  }, [isRunning]);

  const toggleItem = (item) => {
    setSelectedItems((currentItems) => (
      currentItems.includes(item)
        ? currentItems.filter((currentItem) => currentItem !== item)
        : [...currentItems, item]
    ));
  };

  const handleSubmit = () => {
    if (!canSubmit) return;
    onComplete(JSON.stringify({ items: selectedItems, totalSeconds }));
  };

  return (
    <div className="d-flex flex-column gap-3">
      <p className="text-muted mb-0">Marcá qué prendas doblaste y registrá el tiempo total.</p>
      <div className="text-center bg-light border rounded-4 p-4">
        <span className="text-secondary small fw-semibold text-uppercase">Tiempo total</span>
        <h3 className="fw-bold mb-0">{totalSeconds}s</h3>
      </div>
      <div className="d-flex gap-2 justify-content-center flex-wrap">
        <button className="btn btn-outline-success" type="button" onClick={() => setIsRunning(true)} disabled={isRunning}>Iniciar</button>
        <button className="btn btn-outline-warning" type="button" onClick={() => setIsRunning(false)} disabled={!isRunning}>Detener</button>
        <button className="btn btn-outline-secondary" type="button" onClick={() => { setTotalSeconds(0); setIsRunning(false); }}>Reiniciar</button>
      </div>
      <div className="d-flex flex-column gap-2">
        {clothes.map((item) => (
          <label className="form-check" key={item}>
            <input className="form-check-input" type="checkbox" checked={selectedItems.includes(item)} onChange={() => toggleItem(item)} />
            <span className="form-check-label">{item}</span>
          </label>
        ))}
      </div>
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="button" disabled={!canSubmit} onClick={handleSubmit}>Completar</button>
      </div>
    </div>
  );
}
