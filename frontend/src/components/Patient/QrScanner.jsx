import { useCallback, useEffect, useRef, useState } from 'react';
import './QrScanner.css';

const SCAN_INTERVAL_MS = 400;
const HELP_DELAY_MS = 6000;
const SCAN_TIMEOUT_MS = 28000;

export default function QrScanner({ onClose }) {
  const videoRef = useRef(null);
  const canvasRef = useRef(null);
  const fileInputRef = useRef(null);
  const streamRef = useRef(null);
  const readerRef = useRef(null);
  const scanTimerRef = useRef(null);
  const helpTimerRef = useRef(null);
  const timeoutTimerRef = useRef(null);
  const detectedRef = useRef(false);
  const mountedRef = useRef(true);
  const [status, setStatus] = useState('starting');
  const [error, setError] = useState('');
  const [previewUrl, setPreviewUrl] = useState(null);
  const [showHelp, setShowHelp] = useState(false);

  const clearPreview = useCallback(() => {
    setPreviewUrl(currentUrl => {
      if (currentUrl) URL.revokeObjectURL(currentUrl);
      return null;
    });
  }, []);

  const stopScanLoop = useCallback(() => {
    if (scanTimerRef.current) {
      clearTimeout(scanTimerRef.current);
      scanTimerRef.current = null;
    }
    if (helpTimerRef.current) {
      clearTimeout(helpTimerRef.current);
      helpTimerRef.current = null;
    }
    if (timeoutTimerRef.current) {
      clearTimeout(timeoutTimerRef.current);
      timeoutTimerRef.current = null;
    }
  }, []);

  const stopCamera = useCallback(() => {
    stopScanLoop();
    if (streamRef.current) {
      streamRef.current.getTracks().forEach(track => track.stop());
      streamRef.current = null;
    }
    if (videoRef.current) {
      videoRef.current.srcObject = null;
    }
  }, [stopScanLoop]);

  const getReader = useCallback(async () => {
    if (!readerRef.current) {
      const { BrowserQRCodeReader } = await import('@zxing/browser');
      readerRef.current = new BrowserQRCodeReader();
    }
    return readerRef.current;
  }, []);

  const decodeCanvas = useCallback(async (canvas) => {
    try {
      const reader = await getReader();
      const result = reader.decodeFromCanvas(canvas);
      return result?.getText?.() || '';
    } catch {
      return '';
    }
  }, [getReader]);

  const decodeVideoFrame = useCallback(async () => {
    const video = videoRef.current;
    const sourceCanvas = canvasRef.current;
    if (!video || !sourceCanvas || video.readyState < HTMLMediaElement.HAVE_CURRENT_DATA) {
      return '';
    }

    sourceCanvas.width = video.videoWidth;
    sourceCanvas.height = video.videoHeight;
    const ctx = sourceCanvas.getContext('2d', { willReadFrequently: true });
    ctx.drawImage(video, 0, 0);
    return decodeCanvas(sourceCanvas);
  }, [decodeCanvas]);

  const handleDetected = useCallback((text) => {
    if (detectedRef.current) return;
    detectedRef.current = true;
    stopCamera();
    setStatus('found');

    const url = text.startsWith('http://') || text.startsWith('https://')
      ? text
      : `https://${text}`;
    window.location.href = url;
  }, [stopCamera]);

  const scheduleNextScan = useCallback(() => {
    const scanFrame = async () => {
      if (!mountedRef.current || detectedRef.current) return;
      const text = await decodeVideoFrame();
      if (text) {
        handleDetected(text);
        return;
      }
      scanTimerRef.current = setTimeout(scanFrame, SCAN_INTERVAL_MS);
    };

    scanTimerRef.current = setTimeout(scanFrame, SCAN_INTERVAL_MS);
  }, [decodeVideoFrame, handleDetected]);

  const startLiveScan = useCallback(() => {
    stopScanLoop();
    setShowHelp(false);
    helpTimerRef.current = setTimeout(() => {
      if (mountedRef.current && !detectedRef.current) {
        setShowHelp(true);
      }
    }, HELP_DELAY_MS);
    timeoutTimerRef.current = setTimeout(() => {
      if (!mountedRef.current || detectedRef.current) return;
      stopCamera();
      setError('No se detectó ningún código QR. Asegurate de que el código esté bien iluminado y dentro del marco.');
      setStatus('error');
    }, SCAN_TIMEOUT_MS);
    scheduleNextScan();
  }, [scheduleNextScan, stopCamera, stopScanLoop]);

  const startCamera = useCallback(async () => {
    detectedRef.current = false;
    setError('');
    setShowHelp(false);
    clearPreview();
    stopCamera();
    setStatus('starting');

    try {
      const stream = await navigator.mediaDevices.getUserMedia({
        video: {
          facingMode: { ideal: 'environment' },
          width: { ideal: 1280 },
          height: { ideal: 720 },
        },
        audio: false,
      });

      if (!mountedRef.current) {
        stream.getTracks().forEach(track => track.stop());
        return;
      }

      streamRef.current = stream;
      const video = videoRef.current;
      if (!video) return;

      video.srcObject = stream;
      video.onloadedmetadata = async () => {
        try {
          await video.play();
          if (!mountedRef.current || detectedRef.current) return;
          setStatus('scanning');
          startLiveScan();
        } catch {
          stopCamera();
          setError('No se pudo iniciar la cámara.');
          setStatus('error');
        }
      };
    } catch (err) {
      const msg = err.name === 'NotAllowedError'
        ? 'Permití el acceso a la cámara en el navegador e intentá de nuevo.'
        : err.name === 'NotFoundError'
          ? 'No se encontró ninguna cámara en este dispositivo.'
          : 'No se pudo acceder a la cámara. Verificá los permisos e intentá de nuevo.';

      setError(msg);
      setStatus('error');
    }
  }, [clearPreview, startLiveScan, stopCamera]);

  useEffect(() => {
    mountedRef.current = true;
    startCamera();

    return () => {
      mountedRef.current = false;
      stopCamera();
      readerRef.current?.reset?.();
      readerRef.current = null;
      clearPreview();
    };
  }, [clearPreview, startCamera, stopCamera]);

  const decodeImage = useCallback(async (image) => {
    const canvas = canvasRef.current;
    if (!canvas) return '';
    canvas.width = image.naturalWidth || image.width;
    canvas.height = image.naturalHeight || image.height;
    const ctx = canvas.getContext('2d', { willReadFrequently: true });
    ctx.drawImage(image, 0, 0);
    return decodeCanvas(canvas);
  }, [decodeCanvas]);

  const handleFileSelected = async (event) => {
    const file = event.target.files?.[0];
    if (!file) return;

    stopCamera();
    detectedRef.current = false;
    setError('');
    setShowHelp(false);
    clearPreview();
    const url = URL.createObjectURL(file);
    setPreviewUrl(url);
    setStatus('processing');

    const image = new Image();
    image.onload = async () => {
      const text = await decodeImage(image);
      if (text) {
        handleDetected(text);
      } else {
        setError('No se detectó ningún código QR en la imagen.');
        setStatus('error');
      }
    };
    image.onerror = () => {
      setError('No se pudo leer la imagen seleccionada.');
      setStatus('error');
    };
    image.src = url;
    event.target.value = '';
  };

  const handleRetry = () => {
    detectedRef.current = false;
    startCamera();
  };

  const handleClose = () => {
    stopCamera();
    clearPreview();
    onClose();
  };

  const openFilePicker = () => {
    fileInputRef.current?.click();
  };

  const isScanning = status === 'starting' || status === 'scanning';

  return (
    <div className="qr-scanner-backdrop" role="presentation" onMouseDown={handleClose}>
      <section className="qr-scanner-modal" role="dialog" aria-modal="true" aria-labelledby="qr-scanner-title" onMouseDown={event => event.stopPropagation()}>
        <header className="qr-scanner-header">
          <div>
            <span>Escáner QR</span>
            <h5 id="qr-scanner-title">Escanear código QR</h5>
          </div>
          <button className="qr-scanner-close" type="button" onClick={handleClose} aria-label="Cerrar">
            <i className="bi bi-x-lg" />
          </button>
        </header>

        <div className="qr-scanner-body">
          {isScanning && (
            <>
              <div className="qr-scanner-video-shell">
                <video ref={videoRef} autoPlay playsInline muted className="qr-scanner-video" />
                <div className="qr-scanner-frame" />
                {status === 'starting' && (
                  <div className="qr-scanner-camera-overlay">
                    <div className="spinner-border text-light" role="status" />
                    <p>Abriendo cámara...</p>
                  </div>
                )}
              </div>
              <div className="qr-scanner-help">
                <div>
                  <strong>Apuntá el código QR dentro del marco.</strong>
                  <span>Escaneando con cámara...</span>
                </div>
                <button className="btn btn-outline-secondary" type="button" onClick={openFilePicker}>
                  <i className="bi bi-image me-1" />Subir imagen
                </button>
              </div>
              {showHelp && (
                <div className="qr-scanner-tip">
                  Acercá el código QR, evitá reflejos y mantenelo dentro del marco.
                </div>
              )}
            </>
          )}

          {status === 'processing' && (
            <div className="qr-scanner-state">
              {previewUrl ? (
                <img src={previewUrl} alt="QR" className="qr-scanner-preview" />
              ) : (
                <i className="bi bi-upc-scan fs-1 text-muted" />
              )}
              <div className="qr-scanner-processing">
                <div className="spinner-border spinner-border-sm" role="status" />
                <span>Procesando imagen subida...</span>
              </div>
            </div>
          )}

          <canvas ref={canvasRef} className="qr-scanner-canvas" />
          <input ref={fileInputRef} type="file" accept="image/*" hidden onChange={handleFileSelected} />

          {status === 'found' && (
            <div className="qr-scanner-state qr-scanner-success">
              <i className="bi bi-check-circle-fill" />
              <p>QR detectado. Redirigiendo...</p>
            </div>
          )}

          {status === 'error' && (
            <div className="qr-scanner-state qr-scanner-error">
              <i className="bi bi-exclamation-triangle-fill" />
              <p>{error}</p>
              <div className="d-flex gap-2 flex-wrap justify-content-center">
                <button className="btn btn-salud" type="button" onClick={handleRetry}>Reintentar</button>
                <button className="btn btn-outline-secondary" type="button" onClick={openFilePicker}>
                  Subir imagen
                </button>
              </div>
            </div>
          )}
        </div>

        <footer className="qr-scanner-footer">
          <button className="btn btn-outline-secondary" type="button" onClick={handleClose}>
            {status === 'found' ? 'Cerrar' : 'Cancelar'}
          </button>
        </footer>
      </section>
    </div>
  );
}
