import { useEffect, useState } from 'react';
import { fetchClinicApi } from '../../services/clinicService';
import './AdminForms.css';

const unitLabels = {
  0: 'mg',
  1: 'g',
};

function normalizeSuggestion(medicine) {
  return {
    id: medicine.id ?? medicine.Id,
    name: medicine.name ?? medicine.Name ?? '',
    concentration: medicine.concentration ?? medicine.Concentration,
    unit: medicine.unit ?? medicine.Unit,
    matchScore: medicine.matchScore ?? medicine.MatchScore,
  };
}

function normalizeSearchText(value) {
  return value
    .toLowerCase()
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .trim();
}

function filterSuggestions(suggestions, query) {
  const normalizedQuery = normalizeSearchText(query);

  return suggestions
    .filter((suggestion) => {
      const normalizedName = normalizeSearchText(suggestion.name);
      return normalizedName.includes(normalizedQuery) || Number(suggestion.matchScore ?? 0) >= 75;
    })
    .sort((first, second) => {
      const firstName = normalizeSearchText(first.name);
      const secondName = normalizeSearchText(second.name);
      const firstStarts = firstName.startsWith(normalizedQuery) ? 1 : 0;
      const secondStarts = secondName.startsWith(normalizedQuery) ? 1 : 0;

      if (firstStarts !== secondStarts) {
        return secondStarts - firstStarts;
      }

      return Number(second.matchScore ?? 0) - Number(first.matchScore ?? 0);
    });
}

export default function CreateMedicineForm({ medicineForm, formErrors, medicineStatus, onChange, onSubmit }) {
  const [suggestions, setSuggestions] = useState([]);
  const [isSearching, setIsSearching] = useState(false);
  const [showSuggestions, setShowSuggestions] = useState(false);
  const medicineQuery = medicineForm.name.trim();

  useEffect(() => {
    let isMounted = true;

    if (medicineQuery.length < 3) {
      setSuggestions([]);
      setIsSearching(false);
      return () => {
        isMounted = false;
      };
    }

    const timerId = window.setTimeout(async () => {
      try {
        setIsSearching(true);
        const result = await fetchClinicApi(`/Medicine/autocomplete-fuzzy?query=${encodeURIComponent(medicineQuery)}`);
        if (isMounted) {
          const normalizedSuggestions = (Array.isArray(result) ? result : [])
            .map(normalizeSuggestion)
            .filter((medicine) => medicine.name);
          setSuggestions(filterSuggestions(normalizedSuggestions, medicineQuery));
          setShowSuggestions(true);
        }
      } catch {
        if (isMounted) {
          setSuggestions([]);
        }
      } finally {
        if (isMounted) {
          setIsSearching(false);
        }
      }
    }, 280);

    return () => {
      isMounted = false;
      window.clearTimeout(timerId);
    };
  }, [medicineQuery]);

  const handleNameChange = (event) => {
    onChange(event);
    setShowSuggestions(true);
  };

  const handleSelectSuggestion = (suggestion) => {
    onChange({ target: { name: 'name', value: suggestion.name } });
    if (suggestion.concentration) {
      onChange({ target: { name: 'concentration', value: String(suggestion.concentration) } });
    }
    if (suggestion.unit !== undefined && suggestion.unit !== null) {
      onChange({ target: { name: 'unit', value: String(suggestion.unit) } });
    }
    setShowSuggestions(false);
  };

  return (
    <form className="admin-form-card" onSubmit={onSubmit} noValidate>
      <div className="admin-card-heading">
        <i className="bi bi-capsule" />
        <h2>Cargar Medicamento</h2>
      </div>
      <p>Ingrese el medicamento que desea registrar.</p>

      <label>Nombre del Medicamento
        <div
          className="admin-medicine-autocomplete"
          onBlur={(event) => {
            if (!event.currentTarget.contains(event.relatedTarget)) {
              setShowSuggestions(false);
            }
          }}
        >
          <input
            className="form-control"
            name="name"
            value={medicineForm.name}
            onChange={handleNameChange}
            onFocus={() => setShowSuggestions(true)}
            placeholder="Nombre del medicamento"
            aria-invalid={Boolean(formErrors.name)}
            autoComplete="off"
          />
          {showSuggestions && medicineQuery.length >= 3 && (
            <div className="admin-medicine-suggestions">
              {isSearching && <div className="admin-medicine-suggestion-empty">Buscando coincidencias...</div>}
              {!isSearching && suggestions.length === 0 && (
                <div className="admin-medicine-suggestion-empty">No se encontraron sugerencias.</div>
              )}
              {!isSearching && suggestions.map((suggestion) => (
                <button className="admin-medicine-suggestion" key={`${suggestion.id}-${suggestion.name}`} type="button" onClick={() => handleSelectSuggestion(suggestion)}>
                  <span>{suggestion.name}</span>
                  <small>
                    {suggestion.concentration ? `${suggestion.concentration} ${unitLabels[suggestion.unit] ?? ''}`.trim() : 'Medicamento existente'}
                  </small>
                </button>
              ))}
            </div>
          )}
        </div>
        {formErrors.name && <span className="admin-field-error">{formErrors.name}</span>}
      </label>

      <label>Concentración
        <div className="admin-medicine-autocomplete">
          <div className="row g-2">
            <div className="col-7">
              <input
                className="form-control"
                name="concentration"
                type="number"
                min="0"
                step="0.01"
                value={medicineForm.concentration ?? ''}
                onChange={onChange}
                placeholder="Cantidad"
                aria-invalid={Boolean(formErrors.concentration)}
              />
            </div>
            <div className="col-5">
              <select
                className="form-select"
                name="unit"
                value={medicineForm.unit ?? '0'}
                onChange={onChange}
                aria-invalid={Boolean(formErrors.unit)}
              >
                <option value="0">mg</option>
                <option value="1">g</option>
              </select>
            </div>
          </div>
        </div>
        {formErrors.concentration && <span className="admin-field-error">{formErrors.concentration}</span>}
        {!formErrors.concentration && formErrors.unit && <span className="admin-field-error">{formErrors.unit}</span>}
      </label>

      <label>Descripción
        <textarea
          className="form-control"
          name="description"
          value={medicineForm.description}
          onChange={onChange}
          placeholder="Descripción del medicamento"
          rows="6"
          aria-invalid={Boolean(formErrors.description)}
        />
        {formErrors.description && <span className="admin-field-error">{formErrors.description}</span>}
      </label>

      {medicineStatus && (
        <div className={`alert alert-${medicineStatus.type} mt-3`} role="alert">
          {medicineStatus.message}
        </div>
      )}

      <button className="btn btn-salud dashboard-submit-button" type="submit">Agregar Medicamento</button>
    </form>
  );
}
