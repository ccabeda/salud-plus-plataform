import { useState } from 'react';
import saludIcon from '../../assets/Salud_Icono.png';
import './Sidebar.css';

const defaultMenuItems = [
  { id: 'dashboard', icon: 'bi-grid-fill', label: 'Panel Principal' },
  { id: 'calendar', icon: 'bi-calendar3', label: 'Agenda y Citas' },
  { id: 'patients', icon: 'bi-person-circle', label: 'Pacientes' },
];

export default function Sidebar({ onNavigate, activeItem, menuItems = defaultMenuItems }) {
  const [internalActiveItem, setInternalActiveItem] = useState('dashboard');
  const selectedItem = activeItem ?? internalActiveItem;

  const handleItemClick = (id) => {
    setInternalActiveItem(id);

    if (onNavigate) {
      onNavigate(id);
    }
  };

  return (
    <aside className="d-flex flex-column align-items-center py-4 vh-100 flex-shrink-0 sidebar-container">
      <div className="mb-0 mb-lg-5 d-flex justify-content-center align-items-center w-100 sidebar-logo-container">
        <button
          type="button"
          className="border-0 bg-transparent p-0 d-flex justify-content-center align-items-center"
          onClick={() => handleItemClick('dashboard')}
          aria-label="Ir al panel principal"
        >
          <img
            src={saludIcon}
            alt="Salud+ Logo"
            className="img-fluid transition-all-custom sidebar-logo"
          />
        </button>
      </div>

      <nav className="w-100 d-flex flex-column align-items-center gap-3 sidebar-nav">
        {menuItems.map((item) => {
          const isActive = item.id === selectedItem;

          return (
            <button
              key={item.id}
              onClick={() => handleItemClick(item.id)}
              className={`btn border-0 w-100 d-flex justify-content-center align-items-center position-relative py-3 transition-all-custom sidebar-btn ${isActive ? 'active' : ''}`}
              title={item.label}
              aria-label={item.label}
              type="button"
            >
              {isActive && <div className="position-absolute start-0 rounded-end sidebar-btn-active-bar" />}
              <i className={`bi ${item.icon} fs-4 sidebar-icon`} />
              {item.hasNotification && <span className="sidebar-notification-dot" aria-hidden="true" />}
            </button>
          );
        })}
      </nav>

      <div className="mt-auto" />
    </aside>
  );
}
