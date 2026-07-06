import { useCallback, useEffect, useRef, useState } from 'react';
import './DniScanner.css';

const SCAN_INTERVAL_MS = 320;
const HELP_DELAY_MS = 6000;
const SCAN_TIMEOUT_MS = 28000;

const cropStrategies = [
  null,
  { x: 0.08, y: 0.29, width: 0.84, height: 0.42 },
  { x: 0.04, y: 0.24, width: 0.92, height: 0.52 },
  { x: 0.14, y: 0.34, width: 0.72, height: 0.32 },
];

export default function DniScanner({ onScan, onClose }) {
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
      const { BrowserPDF417Reader } = await import('@zxing/browser');
      readerRef.current = new BrowserPDF417Reader();
    }
    return readerRef.current;
  }, []);

  const drawVideoFrame = useCallback((sourceCanvas, video, crop) => {
    const sourceWidth = video.videoWidth;
    const sourceHeight = video.videoHeight;
    if (!sourceWidth || !sourceHeight) return null;

    const canvas = crop ? document.createElement('canvas') : sourceCanvas;
    const sx = crop ? Math.round(sourceWidth * crop.x) : 0;
    const sy = crop ? Math.round(sourceHeight * crop.y) : 0;
    const sw = crop ? Math.round(sourceWidth * crop.width) : sourceWidth;
    const sh = crop ? Math.round(sourceHeight * crop.height) : sourceHeight;

    canvas.width = sw;
    canvas.height = sh;
    const ctx = canvas.getContext('2d', { willReadFrequently: true });
    ctx.drawImage(video, sx, sy, sw, sh, 0, 0, sw, sh);
    return canvas;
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

    for (const crop of cropStrategies) {
      const candidateCanvas = drawVideoFrame(sourceCanvas, video, crop);
      if (!candidateCanvas) continue;
      const decoded = await decodeCanvas(candidateCanvas);
      if (decoded) return decoded;
    }

    return '';
  }, [decodeCanvas, drawVideoFrame]);

  const handleDetected = useCallback((rawText) => {
    if (detectedRef.current) return;
    detectedRef.current = true;
    stopCamera();
    setStatus('found');
    onScan(rawText);
  }, [onScan, stopCamera]);

  const scheduleNextScan = useCallback(() => {
    const scanFrame = async () => {
      if (!mountedRef.current || detectedRef.current) return;
      const rawText = await decodeVideoFrame();
      if (rawText) {
        handleDetected(rawText);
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
      setError('No se pudo detectar el código. Acercá el DNI, evitá reflejos y mantené el código dentro del marco.');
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
          setStatus('scanning-live');
          startLiveScan();
        } catch {
          stopCamera();
          setError('No se pudo iniciar la cámara. Probá cerrar el escáner y volver a intentarlo.');
          setStatus('error');
        }
      };
    } catch {
      setError('No se pudo acceder a la cámara. Permití el acceso e intentá de nuevo.');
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
    ctx.drawImage(image, 0, 0, canvas.width, canvas.height);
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
    setStatus('processing-image');

    const image = new Image();
    image.onload = async () => {
      const rawText = await decodeImage(image);
      if (rawText) {
        handleDetected(rawText);
      } else {
        setError('No se detectó código PDF417 en la imagen. Probá con otra foto más nítida del código del DNI.');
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

  const isScanning = status === 'starting' || status === 'scanning-live';

  return (
    <div className="dni-scanner-backdrop" role="presentation" onMouseDown={handleClose}>
      <section className="dni-scanner-modal" role="dialog" aria-modal="true" aria-labelledby="dni-scanner-title" onMouseDown={event => event.stopPropagation()}>
        <header className="dni-scanner-header">
          <div>
            <span>Nuevo paciente</span>
            <h5 id="dni-scanner-title">Escanear DNI</h5>
          </div>
          <button className="dni-scanner-close" type="button" onClick={handleClose} aria-label="Cerrar">
            <i className="bi bi-x-lg" />
          </button>
        </header>

        <div className="dni-scanner-body">
          {isScanning && (
            <>
              <div className="dni-scanner-video-shell">
                <video ref={videoRef} autoPlay playsInline muted className="dni-scanner-video" />
                <div className="dni-scanner-frame" />
                {status === 'starting' && (
                  <div className="dni-scanner-camera-overlay">
                    <div className="spinner-border text-light" role="status" />
                    <p>Abriendo cámara...</p>
                  </div>
                )}
              </div>
              <div className="dni-scanner-help">
                <div>
                  <strong>Apuntá el código del DNI dentro del marco.</strong>
                  <span>Escaneando con cámara...</span>
                </div>
                <button className="btn btn-outline-secondary" type="button" onClick={openFilePicker}>
                  <i className="bi bi-image me-1" />Subir imagen
                </button>
              </div>
              {showHelp && (
                <div className="dni-scanner-tip">
                  Acercá un poco el DNI, evitá reflejos y mantené el código completo dentro del marco.
                </div>
              )}
            </>
          )}

          {status === 'processing-image' && (
            <div className="dni-scanner-state">
              {previewUrl ? (
                <img src={previewUrl} alt="DNI" className="dni-scanner-preview" />
              ) : (
                <i className="bi bi-upc-scan fs-1 text-muted" />
              )}
              <div className="dni-scanner-processing">
                <div className="spinner-border spinner-border-sm" role="status" />
                <span>Procesando imagen subida...</span>
              </div>
            </div>
          )}

          <canvas ref={canvasRef} className="dni-scanner-canvas" />
          <input ref={fileInputRef} type="file" accept="image/*" hidden onChange={handleFileSelected} />

          {status === 'found' && (
            <div className="dni-scanner-state dni-scanner-success">
              <i className="bi bi-check-circle-fill" />
              <p>DNI escaneado correctamente.</p>
            </div>
          )}

          {status === 'error' && (
            <div className="dni-scanner-state dni-scanner-error">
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

        <footer className="dni-scanner-footer">
          <button className="btn btn-outline-secondary" type="button" onClick={handleClose}>
            {status === 'found' ? 'Cerrar' : 'Cancelar'}
          </button>
        </footer>
      </section>
    </div>
  );
}
