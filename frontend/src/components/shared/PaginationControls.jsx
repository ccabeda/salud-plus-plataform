export default function PaginationControls({
  currentPage,
  totalPages,
  onPrevious,
  onNext,
  className = '',
}) {
  const hasPreviousPage = currentPage > 1;
  const hasNextPage = currentPage < totalPages;

  return (
    <div className={`d-flex justify-content-center align-items-center mt-4 mb-2 gap-3 directory-pagination ${className}`}>
      <button
        className={`btn btn-salud px-4 ${!hasPreviousPage ? 'invisible' : ''}`}
        type="button"
        onClick={onPrevious}
        disabled={!hasPreviousPage}
        aria-label="Página anterior"
      >
        <i className="bi bi-chevron-left me-2" /> Anterior
      </button>
      <span className="text-teal-custom fw-bold">Página {currentPage}</span>
      <button
        className={`btn btn-salud px-4 ${!hasNextPage ? 'invisible' : ''}`}
        type="button"
        onClick={onNext}
        disabled={!hasNextPage}
        aria-label="Página siguiente"
      >
        Siguiente <i className="bi bi-chevron-right ms-2" />
      </button>
    </div>
  );
}
