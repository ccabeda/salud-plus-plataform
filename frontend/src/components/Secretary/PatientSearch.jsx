export default function PatientSearch({
  searchPatientQuery,
  searchedPatients,
  selectedPatient,
  showPatientResults,
  onFocus,
  onChange,
  onSelectPatient,
}) {
  return (
    <div className="mb-4 position-relative">
      <label className="form-label fw-semibold text-secondary small">Buscar Paciente</label>
      <div className="input-group">
        <span className="input-group-text bg-light border-end-0">
          <i className="bi bi-search"></i>
        </span>
        <input
          type="text"
          className="form-control bg-light border-start-0"
          placeholder="Buscar Paciente..."
          value={searchPatientQuery}
          onFocus={onFocus}
          onChange={(event) => onChange(event.target.value)}
        />
      </div>

      {showPatientResults && searchedPatients.length > 0 && (
        <ul className="list-group position-absolute w-100 shadow-sm z-3 mt-1 autocomplete-box">
          {searchedPatients.map(patient => (
            <li
              key={patient.id}
              className="list-group-item list-group-item-action cursor-pointer py-2 small"
              onClick={() => onSelectPatient(patient)}
            >
              {patient.name}
            </li>
          ))}
        </ul>
      )}

      {selectedPatient && (
        <div className="form-text text-success mt-1">
          <i className="bi bi-check-circle-fill me-1"></i> Paciente seleccionado: <strong>{selectedPatient.name}</strong>
        </div>
      )}
    </div>
  );
}
