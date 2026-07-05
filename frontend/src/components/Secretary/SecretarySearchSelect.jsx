import { useState } from 'react';

export default function SecretarySearchSelect({
  value,
  options = [],
  placeholder,
  searchPlaceholder,
  emptyText = 'Sin resultados',
  onChange,
  disabled = false,
}) {
  const [isOpen, setIsOpen] = useState(false);
  const [query, setQuery] = useState('');
  const selectedOption = options.find(option => String(option.value) === String(value));
  const normalizedQuery = query.trim().toLowerCase();
  const filteredOptions = normalizedQuery
    ? options.filter(option => option.label.toLowerCase().includes(normalizedQuery))
    : options;

  const handleSelect = (optionValue) => {
    onChange?.(optionValue);
    setIsOpen(false);
    setQuery('');
  };

  return (
    <div
      className={`appointment-select appointments-search-select ${isOpen ? 'is-open' : ''} ${disabled ? 'is-disabled' : ''}`}
      onBlur={(event) => {
        if (!event.currentTarget.contains(event.relatedTarget)) {
          setIsOpen(false);
        }
      }}
    >
      <button
        type="button"
        className="appointment-select-trigger appointments-search-trigger"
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
        <div className="appointment-select-menu appointments-search-menu">
          <div className="appointments-search-input-shell">
            <i className="bi bi-search" />
            <input
              type="text"
              className="appointments-search-input"
              value={query}
              onChange={(event) => setQuery(event.target.value)}
              placeholder={searchPlaceholder}
              autoFocus
            />
          </div>

          {filteredOptions.length === 0 ? (
            <div className="appointment-select-empty">{emptyText}</div>
          ) : (
            filteredOptions.map(option => (
              <button
                type="button"
                className={`appointment-select-option ${String(option.value) === String(value) ? 'is-selected' : ''}`}
                key={option.value}
                onClick={() => handleSelect(option.value)}
              >
                <span>{option.label}</span>
                {String(option.value) === String(value) && <i className="bi bi-check2" />}
              </button>
            ))
          )}
        </div>
      )}
    </div>
  );
}
