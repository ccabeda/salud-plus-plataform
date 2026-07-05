import { useState } from 'react';

function resolveAnimals(configuration) {
  const items = Array.isArray(configuration?.items) ? configuration.items : [];
  const itemsPerSession = Number(configuration?.itemsPerSession) || 6;

  return items
    .map((item) => item?.text ?? item)
    .filter(Boolean)
    .sort(() => Math.random() - 0.5)
    .slice(0, itemsPerSession);
}

export default function SpeechAnimalSounds({ onComplete, onCancel, configuration }) {
  const [availableAnimals] = useState(() => resolveAnimals(configuration));
  const [selectedAnimals, setSelectedAnimals] = useState([]);

  if (!availableAnimals.length) {
    return (
      <div className="alert alert-warning mb-0">
        Este ejercicio no tiene sonidos configurados.
      </div>
    );
  }

  const toggleAnimal = (animal) => {
    setSelectedAnimals((current) => (
      current.includes(animal)
        ? current.filter((item) => item !== animal)
        : [...current, animal]
    ));
  };

  const handleSubmit = (event) => {
    event.preventDefault();
    if (!selectedAnimals.length) return;
    onComplete(JSON.stringify({
      assignedContent: availableAnimals,
      animals: selectedAnimals,
    }));
  };

  return (
    <form className="d-flex flex-column gap-3" onSubmit={handleSubmit}>
      <p className="text-muted mb-0">Seleccioná los sonidos que lograste imitar.</p>
      <div className="row g-2">
        {availableAnimals.map((animal) => (
          <div className="col-6 col-md-4" key={animal}>
            <button
              type="button"
              className={`btn w-100 rounded-3 text-capitalize ${selectedAnimals.includes(animal) ? 'btn-salud' : 'btn-outline-secondary'}`}
              onClick={() => toggleAnimal(animal)}
            >
              {animal}
            </button>
          </div>
        ))}
      </div>
      <div className="d-flex gap-2 justify-content-end">
        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>Volver</button>
        <button className="btn btn-salud" type="submit" disabled={!selectedAnimals.length}>Completar</button>
      </div>
    </form>
  );
}
