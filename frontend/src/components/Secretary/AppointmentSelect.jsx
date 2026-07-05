import { useState } from 'react';

export default function AppointmentSelect({ value, options, onChange, placeholder, disabled = false }) {
  const [isOpen, setIsOpen] = useState(false);
  const selectedOption = options.find(option => option.value === value);

  const handleSelect = (optionValue) => {
    onChange(optionValue);
    setIsOpen(false);
  };

  return (
    <div
      className={`appointment-select ${isOpen ? 'is-open' : ''} ${disabled ? 'is-disabled' : ''}`}
      onBlur={(event) => {
        if (!event.currentTarget.contains(event.relatedTarget)) {
          setIsOpen(false);
        }
      }}
    >
      <button
        type="button"
        className="appointment-select-trigger"
        onClick={() => {
          if (!disabled) {
            setIsOpen(current => !current);
          }
        }}
        disabled={disabled}
      >
        <span className={selectedOption ? '' : 'appointment-select-placeholder'}>
          {selectedOption?.label ?? placeholder}
        </span>
        <i className={`bi ${isOpen ? 'bi-chevron-up' : 'bi-chevron-down'}`} />
      </button>

      {isOpen && (
        <div className="appointment-select-menu">
          {options.length === 0 ? (
            <div className="appointment-select-empty">{placeholder}</div>
          ) : (
            options.map(option => (
              <button
                type="button"
                className={`appointment-select-option ${option.value === value ? 'is-selected' : ''}`}
                key={option.value}
                onClick={() => handleSelect(option.value)}
              >
                <span>{option.label}</span>
                {option.value === value && <i className="bi bi-check2" />}
              </button>
            ))
          )}
        </div>
      )}
    </div>
  );
}
