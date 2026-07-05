import { useEffect, useState } from 'react';
import { resetPassword } from '../../services/authService';
import './LoginPage.css';

const readResetParams = () => {
  const params = new URLSearchParams(window.location.search);
  return {
    email: params.get('email') ?? '',
    token: params.get('token') ?? '',
  };
};

export default function ResetPasswordPage() {
  const [formData, setFormData] = useState({
    email: '',
    token: '',
    newPassword: '',
    confirmPassword: '',
  });
  const [status, setStatus] = useState({
    isLoading: false,
    error: '',
    success: '',
  });

  useEffect(() => {
    const queryData = readResetParams();
    setFormData((current) => ({
      ...current,
      email: queryData.email,
      token: queryData.token,
    }));
  }, []);

  const handleChange = (event) => {
    const { name, value } = event.target;
    setFormData((current) => ({
      ...current,
      [name]: value,
    }));
    setStatus((current) => ({
      ...current,
      error: '',
      success: '',
    }));
  };

  const handleSubmit = async (event) => {
    event.preventDefault();

    const email = formData.email.trim();
    const token = formData.token.trim();
    const newPassword = formData.newPassword.trim();
    const confirmPassword = formData.confirmPassword.trim();

    if (!email || !token) {
      setStatus({
        isLoading: false,
        error: 'Falta el email o el token del enlace de recuperacion.',
        success: '',
      });
      return;
    }

    if (!newPassword) {
      setStatus({
        isLoading: false,
        error: 'Ingresa la nueva contrasena.',
        success: '',
      });
      return;
    }

    if (newPassword !== confirmPassword) {
      setStatus({
        isLoading: false,
        error: 'Las contrasenas no coinciden.',
        success: '',
      });
      return;
    }

    setStatus({
      isLoading: true,
      error: '',
      success: '',
    });

    try {
      // Este submit quedara conectado al backend de reset cuando exista el endpoint.
      await resetPassword({
        email,
        token,
        newPassword,
      });

      setStatus({
        isLoading: false,
        error: '',
        success: 'Tu contrasena fue actualizada. Ya podes iniciar sesion nuevamente.',
      });

      setTimeout(() => {
        window.location.href = '/login';
      }, 1800);
    } catch (error) {
      setStatus({
        isLoading: false,
        error: error.message,
        success: '',
      });
    }
  };

  return (
    <main className="login-page">
      <section className="login-hero">
        <a className="login-back-link" href="/login">
          <i className="bi bi-arrow-left" />
          Volver al login
        </a>

        <div className="login-visual">
          <div className="login-visual-content">
            <div>
              <span className="login-eyebrow">Nuevo acceso</span>
              <h1>Definir una nueva contrasena</h1>
              <p>
                Usar el enlace recibido por correo para validar tu identidad y generar una nueva clave.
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
              <h2>Restablecer contrasena</h2>
              <p>Completá los datos del enlace para crear una nueva clave segura.</p>
            </div>

            <label>
              Email
              <div className="login-input-shell">
                <i className="bi bi-envelope" />
                <input
                  type="email"
                  name="email"
                  value={formData.email}
                  onChange={handleChange}
                  placeholder="Ingresa tu email"
                  disabled={status.isLoading}
                />
              </div>
            </label>

            <label>
              Token de recuperacion
              <div className="login-input-shell">
                <i className="bi bi-key" />
                <input
                  type="text"
                  name="token"
                  value={formData.token}
                  onChange={handleChange}
                  placeholder="Pegá el token del enlace"
                  disabled={status.isLoading}
                />
              </div>
            </label>

            <label>
              Nueva contrasena
              <div className="login-input-shell">
                <i className="bi bi-lock" />
                <input
                  type="password"
                  name="newPassword"
                  value={formData.newPassword}
                  onChange={handleChange}
                  placeholder="Ingresa la nueva contrasena"
                  disabled={status.isLoading}
                />
              </div>
            </label>

            <label>
              Confirmar contrasena
              <div className="login-input-shell">
                <i className="bi bi-shield-lock" />
                <input
                  type="password"
                  name="confirmPassword"
                  value={formData.confirmPassword}
                  onChange={handleChange}
                  placeholder="Repeti la nueva contrasena"
                  disabled={status.isLoading}
                />
              </div>
            </label>

            {status.error && (
              <div className="login-error" role="alert">
                <i className="bi bi-exclamation-circle" />
                {status.error}
              </div>
            )}

            {status.success && (
              <div className="login-error" role="status" style={{ borderColor: 'rgba(22, 163, 74, 0.18)', backgroundColor: '#f0fdf4', color: '#166534' }}>
                <i className="bi bi-check-circle" />
                {status.success}
              </div>
            )}

            <button className="btn login-submit" type="submit" disabled={status.isLoading}>
              {status.isLoading ? 'Actualizando...' : 'Actualizar contrasena'}
            </button>

            <div className="login-help">
              <p>Si el token expiro, pedí un nuevo enlace desde la pantalla anterior.</p>
              <a href="/forgot-password">Solicitar otro enlace</a>
            </div>
          </form>
        </section>
      </section>
    </main>
  );
}
