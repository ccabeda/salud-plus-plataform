import { useState } from 'react';
import { loginUser } from '../../services/authService';
import { clearAuthSession } from '../../services/authStorageService';
import { getHomePathForToken } from '../../utils/auth';
import './LoginPage.css';

export default function LoginPage() {
  const [credentials, setCredentials] = useState({
    email: '',
    password: '',
  });
  const [showPassword, setShowPassword] = useState(false);
  const [rememberMe, setRememberMe] = useState(false);
  const [status, setStatus] = useState({
    isLoading: false,
    error: '',
  });

  const handleChange = (event) => {
    const { name, value } = event.target;
    setCredentials((currentCredentials) => ({
      ...currentCredentials,
      [name]: value,
    }));
    setStatus((currentStatus) => ({
      ...currentStatus,
      error: '',
    }));
  };

  const handleSubmit = async (event) => {
    event.preventDefault();

    const email = credentials.email.trim();
    const password = credentials.password.trim();

    if (!email) {
      setStatus({
        isLoading: false,
        error: 'Ingresá tu mail.',
      });
      return;
    }

    if (!email.includes('@')) {
      setStatus({
        isLoading: false,
        error: 'Mail incorrecto.',
      });
      return;
    }

    if (!password) {
      setStatus({
        isLoading: false,
        error: 'Ingresá tu contraseña.',
      });
      return;
    }

    setStatus({
      isLoading: true,
      error: '',
    });

    try {
      const session = await loginUser(credentials);
      clearAuthSession();
      const storage = rememberMe ? localStorage : sessionStorage;

      storage.setItem('authToken', session.token);
      storage.setItem('clinicId', String(session.clinicId ?? 1));
      storage.setItem('authUser', JSON.stringify({
        email: session.email,
        name: session.name,
        surname: session.surname,
        phoneNumber: session.phoneNumber,// Se recupera el numero de telefono
      }));

      const postLoginRedirectPath = sessionStorage.getItem('postLoginRedirectPath');

      if (postLoginRedirectPath === '/todayPatientAssistance') {
        sessionStorage.removeItem('postLoginRedirectPath');
        window.location.href = postLoginRedirectPath;
        return;
      }

      sessionStorage.removeItem('postLoginRedirectPath');
      window.location.href = getHomePathForToken(session.token);
    } catch (error) {
      setStatus({
        isLoading: false,
        error: error.message,
      });
    }
  };

  const handleTogglePassword = () => {
    setShowPassword((currentValue) => !currentValue);
  };

  const handleRememberChange = (event) => {
    setRememberMe(event.target.checked);
  };

  return (
    <main className="login-page">
      <section className="login-hero">
        <a className="login-back-link" href="/inicio">
          <i className="bi bi-arrow-left" />
          Volver al inicio
        </a>

        <div className="login-visual">
          <div className="login-visual-content">
            <div>
              <span className="login-eyebrow">Portal clínico</span>
              <h1>Atención conectada, gestión simple y acceso seguro</h1>
              <p>
                Salud+ centraliza turnos, profesionales e información clínica para acompañar cada etapa de la atención.
              </p>
            </div>
          </div>
        </div>

        <section className="login-panel">
          <div className="login-brand">
            <img src="/Salud_Icono.png" alt="Salud+" />
            <strong>Salud<span>+</span></strong>
          </div>

          <form className="login-card" onSubmit={handleSubmit} noValidate>
            <div className="login-card-heading">
              <h2>Iniciar sesión</h2>
              <p>Ingresá tus credenciales para continuar en el portal.</p>
            </div>

            <label>
              Email
              <div className="login-input-shell">
                <i className="bi bi-envelope" />
                <input
                  type="text"
                  name="email"
                  value={credentials.email}
                  onChange={handleChange}
                  placeholder="Ingresá tu email"
                  disabled={status.isLoading}
                />
              </div>
            </label>

            <label>
              Contraseña
              <div className="login-input-shell login-password-field">
                <i className="bi bi-lock" />
                <input
                  type={showPassword ? 'text' : 'password'}
                  name="password"
                  value={credentials.password}
                  onChange={handleChange}
                  placeholder="Ingresá tu contraseña"
                  disabled={status.isLoading}
                />
                <button
                  className="login-password-toggle"
                  type="button"
                  onClick={handleTogglePassword}
                  aria-label={showPassword ? 'Ocultar contraseña' : 'Mostrar contraseña'}
                >
                  <i className={`bi ${showPassword ? 'bi-eye-slash' : 'bi-eye'}`} />
                </button>
              </div>
            </label>

            <div className="login-options">
              <label className="login-remember">
                <input type="checkbox" checked={rememberMe} onChange={handleRememberChange} disabled={status.isLoading} />
                Recordarme
              </label>
              <a href="/forgot-password">Olvidé mi contraseña</a>
            </div>

            {status.error && (
              <div className="login-error" role="alert">
                <i className="bi bi-exclamation-circle" />
                {status.error}
              </div>
            )}

            <button className="btn login-submit" type="submit" disabled={status.isLoading}>
              {status.isLoading ? 'Ingresando...' : 'Ingresar'}
            </button>

            <div className="login-help">
              <p>Si todavía no tenés cuenta, solicitá la afiliación con secretaría.</p>
              <a href="/inicio#virtual">Solicitar contacto</a>
            </div>
          </form>
        </section>
      </section>

    </main>
  );
}
