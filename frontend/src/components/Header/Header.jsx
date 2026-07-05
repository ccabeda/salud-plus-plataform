import { useEffect, useState } from 'react';
import './Header.css';

function formatCurrentDateTime(date) {
  const dayName = new Intl.DateTimeFormat('es-AR', { weekday: 'long' }).format(date);
  const fullDate = new Intl.DateTimeFormat('es-AR', {
    day: '2-digit',
    month: 'long',
    year: 'numeric',
  }).format(date);
  const time = new Intl.DateTimeFormat('es-AR', {
    hour: '2-digit',
    minute: '2-digit',
  }).format(date);

  return {
    dayName,
    fullDate,
    time,
  };
}

export default function Header({ userName = 'usuario', onLogout, onHomeClick }) {
  const [currentDate, setCurrentDate] = useState(() => new Date());

  useEffect(() => {
    const timerId = window.setInterval(() => {
      setCurrentDate(new Date());
    }, 60000);

    return () => window.clearInterval(timerId);
  }, []);

  const handleLogoutClick = () => {
    if (onLogout) {
      onLogout();
    }
  };

  const handleLogoClick = () => {
    onHomeClick?.();
  };

  const dateTime = formatCurrentDateTime(currentDate);

  return (
    <header className="d-flex align-items-center px-4 py-3 border-bottom bg-white shadow-sm header-container">
      <div className="d-flex align-items-center">
        <button className="m-0 fw-bold d-flex align-items-center header-logo-text header-logo-link" type="button" onClick={handleLogoClick}>
          Salud<span className="header-logo-plus">+</span>
        </button>
      </div>

      <div className="d-flex align-items-center gap-3 header-actions">
        <div className="header-date-badge" aria-label={`${dateTime.dayName}, ${dateTime.fullDate}, ${dateTime.time}`}>
          <i className="bi bi-calendar2-week" />
          <div>
            <span>{dateTime.dayName}</span>
            <strong>{dateTime.fullDate} · {dateTime.time}</strong>
          </div>
        </div>

        <div className="px-3 py-2 rounded bg-light header-welcome-badge d-none d-md-flex">
          <span className="header-welcome-text">Bienvenido, {userName}</span>
        </div>

        <button
          onClick={handleLogoutClick}
          className="btn rounded-pill px-4 py-2 fw-semibold transition-all-custom shadow-sm btn-salud d-none d-md-inline-flex"
          type="button"
        >
          CERRAR SESION
        </button>
      </div>
    </header>
  );
}
