import { useState } from 'react';
import { requestPasswordReset } from '../../services/authService';
import './LoginPage.css';

export default function ForgotPasswordPage() {
  const [email, setEmail] = useState('');
  const [status, setStatus] = useState({
    isLoading: false,
    error: '',
    success: '',
  });

  const handleSubmit = async (event) => {
    event.preventDefault();

    const normalizedEmail = email.trim();

    if (!normalizedEmail) {
      setStatus({
        isLoading: false,
        error: 'Ingresa tu email.',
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
      // El backend todavia no tiene el flujo de recuperacion implementado.
      // Cuando exista, este fetch va a disparar el email con el enlace de reset.
      await requestPasswordReset(normalizedEmail);

      setStatus({
        isLoading: false,
        error: '',
        success: 'Si el email existe, te enviamos un enlace para recuperar tu contrasena.',
      });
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
              <span className="login-eyebrow">Recuperacion de acceso</span>
              <h1>Volver a entrar sin perder seguridad</h1>
              <p>
                Si olvidaste tu contrasena, te ayudamos a iniciar la recuperacion con tu correo registrado.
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
              <h2>Recuperar contrasena</h2>
              <p>Ingresa tu correo y te enviaremos el enlace para restablecerla.</p>
            </div>

            <label>
              Email
              <div className="login-input-shell">
                <i className="bi bi-envelope" />
                <input
                  type="email"
                  name="email"
                  value={email}
                  onChange={(event) => setEmail(event.target.value)}
                  placeholder="Ingresa tu email"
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
              {status.isLoading ? 'Enviando...' : 'Enviar enlace'}
            </button>

            <div className="login-help">
              <p>Si no te llega, revisa spam o el correo que usaste para registrarte.</p>
              <a href="/login">Volver a iniciar sesion</a>
            </div>
          </form>
        </section>
      </section>
    </main>
  );
}
