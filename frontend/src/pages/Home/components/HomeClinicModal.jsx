import { useEffect, useMemo, useState } from 'react';

export default function HomeClinicModal({ clinics, content, onClose }) {
  const pageSize = 5;
  const [currentPage, setCurrentPage] = useState(1);
  const totalPages = Math.max(1, Math.ceil(clinics.length / pageSize));
  const visibleClinics = useMemo(() => {
    const startIndex = (currentPage - 1) * pageSize;
    return clinics.slice(startIndex, startIndex + pageSize);
  }, [clinics, currentPage]);

  useEffect(() => {
    setCurrentPage(1);
  }, [content.detailType, clinics.length]);

  const handlePrevious = () => {
    setCurrentPage(page => Math.max(1, page - 1));
  };

  const handleNext = () => {
    setCurrentPage(page => Math.min(totalPages, page + 1));
  };

  return (
    <div className="home-modal-overlay" role="dialog" aria-modal="true" aria-labelledby="clinic-contact-title">
      <section className="home-clinic-modal">
        <button className="home-modal-close" type="button" onClick={onClose} aria-label="Cerrar información de clínicas">
          <i className="bi bi-x-lg" />
        </button>

        <div className="home-mail-form-heading">
          <span className="home-section-kicker">Clínicas Salud+</span>
          <h3 id="clinic-contact-title">{content.title}</h3>
          <p>{content.description}</p>
        </div>

        <div className="home-clinic-list">
          {visibleClinics.map(clinic => (
            <article className="home-clinic-item" key={clinic.id ?? clinic.name}>
              <div className="home-step-icon">
                <i className={`bi ${content.icon}`} />
              </div>
              <div>
                <h4>{clinic.name}</h4>
                <p>
                  {content.detailType === 'phone'
                    ? clinic.phoneNumber
                    : clinic.venue}
                </p>
              </div>
            </article>
          ))}
        </div>

        {totalPages > 1 && (
          <div className="home-clinic-pagination">
            <button
              type="button"
              className={`btn home-clinic-page-button ${currentPage === 1 ? 'invisible' : ''}`}
              onClick={handlePrevious}
              disabled={currentPage === 1}
            >
              <i className="bi bi-chevron-left" />
              Anterior
            </button>

            <span>Página {currentPage} de {totalPages}</span>

            <button
              type="button"
              className={`btn home-clinic-page-button ${currentPage === totalPages ? 'invisible' : ''}`}
              onClick={handleNext}
              disabled={currentPage === totalPages}
            >
              Siguiente
              <i className="bi bi-chevron-right" />
            </button>
          </div>
        )}
      </section>
    </div>
  );
}
