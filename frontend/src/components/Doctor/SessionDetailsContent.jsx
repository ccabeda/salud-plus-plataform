import { useEffect, useState } from 'react';

const fileExtensionByType = {
  'application/pdf': 'pdf',
  'image/png': 'png',
  'image/jpeg': 'jpg',
  'image/jpg': 'jpg',
  'text/plain': 'txt',
  'application/msword': 'doc',
  'application/vnd.openxmlformats-officedocument.wordprocessingml.document': 'docx',
  'audio/mpeg': 'mp3',
  'audio/mp3': 'mp3',
  'audio/wav': 'wav',
  'audio/x-wav': 'wav',
  'audio/ogg': 'ogg',
  'audio/mp4': 'm4a',
  'video/mp4': 'mp4',
  'video/webm': 'webm',
  'video/ogg': 'ogv',
  'video/quicktime': 'mov',
  'video/x-msvideo': 'avi',
};

function bytesToBlob(bytes, contentType) {
  if (typeof bytes === 'string') {
    const binary = window.atob(bytes);
    const buffer = new Uint8Array(binary.length);

    for (let index = 0; index < binary.length; index += 1) {
      buffer[index] = binary.charCodeAt(index);
    }

    return new Blob([buffer], { type: contentType || 'application/octet-stream' });
  }

  return new Blob([new Uint8Array(bytes ?? [])], { type: contentType || 'application/octet-stream' });
}

function getFileName(file, index) {
  if (file.name) {
    return file.name;
  }

  const contentType = file.contentType ?? file.ContentType ?? '';
  const extension = fileExtensionByType[contentType] ?? 'bin';
  return `archivo-sesion-${index + 1}.${extension}`;
}

function downloadFile(file, index) {
  const bytes = file.bytes ?? file.Bytes;
  const contentType = file.contentType ?? file.ContentType ?? '';
  const blob = bytesToBlob(bytes, contentType);
  const url = URL.createObjectURL(blob);
  const link = document.createElement('a');

  link.href = url;
  link.download = getFileName(file, index);
  document.body.appendChild(link);
  link.click();
  link.remove();
  URL.revokeObjectURL(url);
}

function getPreviewKind(contentType) {
  if (!contentType) {
    return 'unsupported';
  }

  if (contentType.startsWith('image/')) {
    return 'image';
  }

  if (contentType === 'application/pdf') {
    return 'pdf';
  }

  if (contentType.startsWith('audio/')) {
    return 'audio';
  }

  if (contentType.startsWith('video/')) {
    return 'video';
  }

  if (contentType === 'text/plain') {
    return 'text';
  }

  return 'unsupported';
}

function AttachmentPreviewModal({ preview, onClose, onDownload }) {
  if (!preview) {
    return null;
  }

  const previewTitle = preview.name || 'Archivo adjunto';

  return (
    <div className="dashboard-modal-backdrop" role="presentation" onMouseDown={onClose}>
      <div
        className="dashboard-modal-card attachment-preview-modal"
        role="dialog"
        aria-modal="true"
        aria-labelledby="attachment-preview-title"
        onMouseDown={(event) => event.stopPropagation()}
      >
        <div className="d-flex justify-content-between align-items-start gap-3 mb-3">
          <div>
            <span className="d-block fw-semibold text-secondary small text-uppercase">Vista previa</span>
            <strong id="attachment-preview-title" className="text-dark">{previewTitle}</strong>
          </div>
          <div className="d-flex align-items-center gap-2">
            <button type="button" className="btn btn-outline-secondary btn-sm rounded-3" onClick={onDownload}>
              Descargar
            </button>
            <button type="button" className="btn btn-outline-secondary btn-sm rounded-3" onClick={onClose}>
              Cerrar
            </button>
          </div>
        </div>

        {preview.loading ? (
          <div className="text-center py-4">
            <div className="spinner-border spinner-border-sm text-teal-custom" role="status">
              <span className="visually-hidden">Cargando...</span>
            </div>
            <p className="text-muted small mt-2 mb-0">Cargando vista previa...</p>
          </div>
        ) : preview.kind === 'image' ? (
          <div className="text-center">
            <img
              src={preview.url}
              alt={previewTitle}
              className="img-fluid rounded-3 border border-light-subtle bg-white"
              style={{ maxHeight: '70vh', objectFit: 'contain' }}
            />
          </div>
        ) : preview.kind === 'pdf' ? (
          <iframe
            title={previewTitle}
            src={preview.url}
            className="w-100 rounded-3 border border-light-subtle bg-white"
            style={{ minHeight: '70vh' }}
          />
        ) : preview.kind === 'audio' ? (
          <audio src={preview.url} controls className="w-100">
            Tu navegador no soporta audio embebido.
          </audio>
        ) : preview.kind === 'video' ? (
          <video
            src={preview.url}
            controls
            className="w-100 rounded-3 border border-light-subtle bg-dark"
            style={{ maxHeight: '70vh' }}
          >
            Tu navegador no soporta video embebido.
          </video>
        ) : preview.kind === 'text' ? (
          <pre
            className="bg-white border border-light-subtle rounded-3 p-3 mb-0"
            style={{ maxHeight: '70vh', overflow: 'auto', whiteSpace: 'pre-wrap', wordBreak: 'break-word' }}
          >
            {preview.textContent || 'El archivo no contiene texto visible.'}
          </pre>
        ) : (
          <div className="alert alert-warning mb-0" role="alert">
            Este archivo no admite vista previa integrada. Podés descargarlo si necesitás revisarlo.
          </div>
        )}
      </div>
    </div>
  );
}

export default function SessionDetailsContent({
  session,
  loading,
  renderReadOnlyMetrics,
  disciplineLabels,
  sessionResultLabels,
  evolutionLabels,
  title = 'Detalle de la sesion',
  eyebrow = 'Sesion completada',
  className = '',
}) {
  const files = session?.attachedFiles ?? [];
  const containerClassName = ['session-details-content', className].filter(Boolean).join(' ');
  const [preview, setPreview] = useState(null);

  useEffect(() => {
    return () => {
      if (preview?.url) {
        URL.revokeObjectURL(preview.url);
      }
    };
  }, [preview]);

  useEffect(() => {
    if (!preview) {
      return undefined;
    }

    const previousBodyOverflow = document.body.style.overflow;
    const previousHtmlOverflow = document.documentElement.style.overflow;

    document.body.style.overflow = 'hidden';
    document.documentElement.style.overflow = 'hidden';

    return () => {
      document.body.style.overflow = previousBodyOverflow;
      document.documentElement.style.overflow = previousHtmlOverflow;
    };
  }, [preview]);

  if (!session && !loading) {
    return null;
  }

  const closePreview = () => {
    setPreview((currentPreview) => {
      if (currentPreview?.url) {
        URL.revokeObjectURL(currentPreview.url);
      }

      return null;
    });
  };

  const openPreviewFile = async (file, index) => {
    const bytes = file.bytes ?? file.Bytes;
    const contentType = file.contentType ?? file.ContentType ?? '';
    const name = getFileName(file, index);
    const kind = getPreviewKind(contentType);

    closePreview();
    setPreview({
      kind,
      name,
      contentType,
      loading: true,
      url: '',
      textContent: '',
      sourceFile: file,
      sourceIndex: index,
    });

    try {
      const blob = bytesToBlob(bytes, contentType);

      if (kind === 'text') {
        const textContent = await blob.text();
        setPreview({
          kind,
          name,
          contentType,
          loading: false,
          url: '',
          textContent,
          sourceFile: file,
          sourceIndex: index,
        });
        return;
      }

      if (kind === 'unsupported') {
        setPreview({
          kind,
          name,
          contentType,
          loading: false,
          url: '',
          textContent: '',
          sourceFile: file,
          sourceIndex: index,
        });
        return;
      }

      const url = URL.createObjectURL(blob);

      setPreview({
        kind,
        name,
        contentType,
        loading: false,
        url,
        textContent: '',
        sourceFile: file,
        sourceIndex: index,
      });
    } catch {
      setPreview({
        kind: 'unsupported',
        name,
        contentType,
        loading: false,
        url: '',
        textContent: '',
        sourceFile: file,
        sourceIndex: index,
      });
    }
  };

  return (
    <div className={containerClassName}>
      <div className="d-flex justify-content-between align-items-start gap-3 mb-3">
        <div>
          <span className="dashboard-section-eyebrow">{eyebrow}</span>
          <h5 className="fw-bold text-teal-custom mb-1">{title}</h5>
          <p className="text-muted small mb-0">{session?.patientName ?? 'Paciente'}</p>
        </div>
      </div>

      {loading ? (
        <div className="text-center py-5">
          <div className="spinner-border text-teal-custom" role="status">
            <span className="visually-hidden">Cargando...</span>
          </div>
          <p className="text-muted small mt-3 mb-0">Cargando detalle de la sesion...</p>
        </div>
      ) : (
        <>
          <div className="row g-3 mb-3">
            <div className="col-md-6">
              <span className="d-block fw-semibold text-secondary small text-uppercase">Disciplina</span>
              <span className="badge bg-light text-secondary border mt-1">
                {disciplineLabels[session.discipline] ?? session.discipline}
              </span>
            </div>
            <div className="col-md-6">
              <span className="d-block fw-semibold text-secondary small text-uppercase">Hora</span>
              <strong className="text-dark">{session.timestamp ?? 'Sin horario'}</strong>
            </div>
            <div className="col-md-6">
              <span className="d-block fw-semibold text-secondary small text-uppercase">Resultado</span>
              <span className="badge bg-success-subtle text-success border border-success-subtle mt-1">
                {sessionResultLabels[session.result] ?? session.result}
              </span>
            </div>
            <div className="col-md-6">
              <span className="d-block fw-semibold text-secondary small text-uppercase">Evolucion</span>
              <span className="badge bg-warning-subtle text-warning border border-warning-subtle mt-1">
                {evolutionLabels[session.generalEvolution] ?? session.generalEvolution}
              </span>
            </div>
          </div>

          <hr className="my-3 text-secondary opacity-25" />
          <h6 className="fw-bold text-teal-custom mb-3">
            Metricas de {disciplineLabels[session.discipline] ?? 'la especialidad'}
          </h6>
          {renderReadOnlyMetrics(session)}

          <hr className="my-3 text-secondary opacity-25" />
          <div className="mb-3">
            <span className="d-block fw-semibold text-secondary small text-uppercase">Observaciones</span>
            <div className="bg-light p-3 rounded-3 mt-1 text-dark border border-light-subtle completed-session-observations">
              {session.observations || 'Sin observaciones.'}
            </div>
          </div>

          <div>
            <span className="d-block fw-semibold text-secondary small text-uppercase mb-2">Adjuntos</span>
            {files.length === 0 ? (
              <p className="text-muted small mb-0">No se adjuntaron archivos en esta sesion.</p>
            ) : (
              <div className="d-flex flex-column gap-2">
                {files.map((file, index) => (
                  <div
                    key={`${file.contentType ?? file.ContentType ?? 'file'}-${index}`}
                    className="border border-light-subtle rounded-3 bg-white px-3 py-2 d-flex justify-content-between align-items-center gap-3 flex-wrap"
                  >
                    <span className="text-dark">
                      <i className="bi bi-paperclip me-2"></i>
                      {getFileName(file, index)}
                    </span>
                    <div className="d-flex align-items-center gap-2">
                      <button
                        type="button"
                        className="btn btn-outline-secondary btn-sm rounded-3"
                        onClick={() => openPreviewFile(file, index)}
                      >
                        Ver
                      </button>
                      <button
                        type="button"
                        className="btn btn-outline-secondary btn-sm rounded-3"
                        onClick={() => downloadFile(file, index)}
                      >
                        Descargar
                      </button>
                    </div>
                  </div>
                ))}
              </div>
            )}
          </div>
        </>
      )}

      <AttachmentPreviewModal
        preview={preview}
        onClose={closePreview}
        onDownload={() => {
          if (preview?.sourceFile !== undefined && preview?.sourceIndex !== undefined) {
            downloadFile(preview.sourceFile, preview.sourceIndex);
          }
        }}
      />
    </div>
  );
}
