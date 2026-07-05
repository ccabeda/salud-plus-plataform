import { useState } from 'react';

export default function DoctorSelect({ value, options, onChange, placeholder = 'Seleccionar opción' }) {
  const [isOpen, setIsOpen] = useState(false);
  const selectedOption = options.find(option => option.value === value);

  const handleSelect = (optionValue) => {
    onChange(optionValue);
    setIsOpen(false);
  };

  return (
    <div
      className={`doctor-select ${isOpen ? 'is-open' : ''}`}
      onBlur={(event) => {
        if (!event.currentTarget.contains(event.relatedTarget)) {
          setIsOpen(false);
        }
      }}
    >
      <button type="button" className="doctor-select-trigger" onClick={() => setIsOpen(current => !current)}>
        <span>{selectedOption?.label ?? placeholder}</span>
        <i className={`bi ${isOpen ? 'bi-chevron-up' : 'bi-chevron-down'}`} />
      </button>
      {isOpen && (
        <div className="doctor-select-menu">
          {options.map(option => (
            <button
              type="button"
              className={`doctor-select-option ${option.value === value ? 'is-selected' : ''}`}
              key={option.value}
              onClick={() => handleSelect(option.value)}
            >
              <span>{option.label}</span>
              {option.value === value && <i className="bi bi-check2" />}
            </button>
          ))}
        </div>
      )}
    </div>
  );
}
