import { useMemo, useState } from 'react';
import PatientCreateForm from './PatientCreateForm';

const pageSize = 10;

export default function PatientDirectorySearch({
  patients,
  showNewPatientForm,
  newPatientData,
  newPatientErrors,
  isCreatingPatient,
  onShowNewPatient,
  onCloseNewPatient,
  onCreatePatientSubmit,
  onNewPatientFieldChange,
}) {
  const [query, setQuery] = useState('');
  const [selectedPatient, setSelectedPatient] = useState(null);
  const [currentPage, setCurrentPage] = useState(1);
  const normalizedQuery = query.trim().toLowerCase();

  const filteredPatients = useMemo(() => {
    if (!normalizedQuery) {
      return [];
    }

    return patients.filter((patient) => {
      const searchableText = [
        patient.name,
        patient.surname,
        patient.email,
        patient.phone,
      ].filter(Boolean).join(' ').toLowerCase();

    return searchableText.includes(normalizedQuery);
  });
  }, [normalizedQuery, patients]);

  const totalPages = Math.max(1, Math.ceil(filteredPatients.length / pageSize));
  const visiblePage = Math.min(currentPage, totalPages);
  const paginatedPatients = filteredPatients.slice((visiblePage - 1) * pageSize, visiblePage * pageSize);
  const hasNextPage = visiblePage < totalPages;

  return (
    <section className="admin-page-section patient-directory-section">
      <div className="patient-directory-header">
        <div>
          <span className="context-eyebrow">Pacientes</span>
          <h1>Buscar pacientes</h1>
          <p>Ingresá un nombre o apellido para encontrar pacientes afiliados.</p>
        </div>
        <div className="patient-directory-actions">
          <div className="patient-directory-total">
            <span>{patients.length}</span>
            <small>registrados</small>
          </div>
          <button className="btn btn-salud patient-directory-new-button" type="button" onClick={onShowNewPatient}>
            <i className="bi bi-person-plus" />
            Nuevo paciente
          </button>
        </div>
      </div>

      <div className="patient-directory-search">
        <i className="bi bi-search" />
        <input
          type="text"
          value={query}
          onChange={(event) => {
            setQuery(event.target.value);
            setCurrentPage(1);
          }}
          placeholder="Buscar por nombre o apellido"
          aria-label="Buscar pacientes por nombre o apellido"
        />
      </div>

      <div className="patient-directory-results">
        {!normalizedQuery && (
          <div className="patient-directory-empty">
            <i className="bi bi-search" />
            <p>Escribí al menos una letra para comenzar la búsqueda.</p>
          </div>
        )}

        {normalizedQuery && filteredPatients.length === 0 && (
          <div className="patient-directory-empty">
            <i className="bi bi-person-x" />
            <p>No se encontraron pacientes con ese nombre.</p>
          </div>
        )}

        {paginatedPatients.map((patient) => (
          <article className="patient-directory-card" key={`${patient.id}-${patient.email}`}>
            <div className="patient-directory-avatar">
              <i className="bi bi-person" />
            </div>
            <div>
              <h2>{patient.name || 'Paciente sin nombre'}</h2>
              <p>{patient.email || 'Sin email registrado'}</p>
            </div>
            <button className="btn btn-salud patient-directory-detail-button" type="button" onClick={() => setSelectedPatient(patient)}>
              Ver detalles
            </button>
          </article>
        ))}

        {normalizedQuery && filteredPatients.length > pageSize && (
          <div className="d-flex justify-content-center align-items-center mt-4 mb-2 gap-3 directory-pagination">
            <button
              className={`btn btn-salud px-4 ${visiblePage === 1 ? 'invisible' : ''}`}
              type="button"
              onClick={() => setCurrentPage((page) => Math.max(1, page - 1))}
              disabled={visiblePage === 1}
            >
              <i className="bi bi-chevron-left me-2" /> Anterior
            </button>
            <span className="text-teal-custom fw-bold">Página {visiblePage}</span>
            <button
              className={`btn btn-salud px-4 ${!hasNextPage ? 'invisible' : ''}`}
              type="button"
              onClick={() => setCurrentPage((page) => Math.min(totalPages, page + 1))}
              disabled={!hasNextPage}
            >
              Siguiente <i className="bi bi-chevron-right ms-2" />
            </button>
          </div>
        )}
      </div>

      {selectedPatient && (
        <div className="patient-detail-modal-backdrop" role="presentation">
          <section className="patient-detail-modal" role="dialog" aria-modal="true" aria-labelledby="patient-detail-title">
            <button className="btn-close patient-detail-close" type="button" onClick={() => setSelectedPatient(null)} aria-label="Cerrar" />
            <div className="patient-directory-avatar patient-detail-avatar">
              <i className="bi bi-person" />
            </div>
            <h2 id="patient-detail-title">{selectedPatient.name || 'Paciente sin nombre'}</h2>
            <div className="patient-detail-grid">
              <div>
                <span>Email</span>
                <strong>{selectedPatient.email || 'Sin email registrado'}</strong>
              </div>
              <div>
                <span>Teléfono</span>
                <strong>{selectedPatient.phone || 'Sin teléfono'}</strong>
              </div>
              <div>
                <span>Puntos</span>
                <strong>{selectedPatient.points ?? 'Sin puntos registrados'}</strong>
              </div>
              <div>
                <span>Apellido</span>
                <strong>{selectedPatient.surname || 'Sin apellido registrado'}</strong>
              </div>
            </div>
          </section>
        </div>
      )}

      {showNewPatientForm && (
        <div className="patient-detail-modal-backdrop" role="presentation">
          <section className="patient-detail-modal patient-create-modal" role="dialog" aria-modal="true" aria-label="Crear paciente">
            <PatientCreateForm
              newPatientData={newPatientData}
              newPatientErrors={newPatientErrors}
              isCreatingPatient={isCreatingPatient}
              onFieldChange={onNewPatientFieldChange}
              onSubmit={onCreatePatientSubmit}
              onCancel={onCloseNewPatient}
            />
          </section>
        </div>
      )}
    </section>
  );
}
