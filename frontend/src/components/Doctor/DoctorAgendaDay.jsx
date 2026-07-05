import { useState } from 'react';
import './DoctorAgendaDay.css';

export default function DoctorAgendaDay({
  loadingAppointments,
  dailyAppointments,
  selectedAppointment,
  specialtiesList,
  getDisciplineBySpecialty,
  onSelectAppointment,
  onOpenMetrics,
}) {
  const [showAbsent, setShowAbsent] = useState(false);

  const presentAppointments = dailyAppointments.filter(
    app => app.attendanceStatus === 'Presente' || app.attendanceStatus === 'Realizado'
  );
  const absentAppointments = dailyAppointments.filter(
    app => app.attendanceStatus === 'Ausente'
  );

  const firstPresentAppointmentId = presentAppointments.find(
    app => app.workflowStatus === 'Pendiente' && app.attendanceStatus === 'Presente'
  )?.id;

  const hasAppointments = dailyAppointments.length > 0;
  const hasAbsent = absentAppointments.length > 0;

  return (
    <div className="card shadow-sm border-0 rounded-4 p-4 bg-white secretary-card d-flex flex-column">
      <h4 className="fw-bold mb-4 text-teal-custom">Agenda del Día</h4>
      <p className="text-secondary small">Seleccioná un turno del día para seguir el flujo clínico.</p>

      <div className="list-group gap-2 flex-fill min-h-0 doctor-appointments-list">
        {loadingAppointments ? (
          <p className="text-muted text-center py-4">Cargando turnos del día...</p>
        ) : hasAppointments ? (
          presentAppointments.map(app => {
            const appDiscipline = getDisciplineBySpecialty(app.specialtyId, specialtiesList);
            const isSelected = selectedAppointment?.id === app.id;

            return (
              <div
                key={app.id}
                className={`list-group-item border rounded-3 p-3 text-start transition-all-custom ${isSelected ? 'border-primary bg-light shadow-sm' : 'border-light-subtle'}`}
              >
                <button
                  type="button"
                  onClick={() => onSelectAppointment(app)}
                  className="doctor-appointment-card-button"
                >
                  <div className="d-flex justify-content-between align-items-center mb-2">
                    <span className="fw-bold text-dark">{app.patientName}</span>
                    <span className="badge bg-light text-secondary border font-monospace">{app.time} - {app.endTime} hs</span>
                  </div>
                  <div className="d-flex justify-content-between align-items-center">
                    <span className="small text-muted">{app.specialtyName} ({appDiscipline})</span>
                    <div className="d-flex gap-1.5 align-items-center">
                      <span className="badge rounded-pill px-2.5 py-1 text-uppercase small fw-bold bg-success-subtle text-success">
                        {app.attendanceStatus}
                      </span>
                    </div>
                  </div>
                </button>
                {app.id === firstPresentAppointmentId && (
                  <div className="mt-3 pt-3 border-top border-light-subtle">
                    <button
                      type="button"
                      className="btn btn-salud w-100 py-2 rounded-3 fw-bold shadow-sm"
                      onClick={() => onOpenMetrics?.(app)}
                    >
                      <i className="bi bi-graph-up me-2"></i> Registrar sesión y ver métricas
                    </button>
                  </div>
                )}
              </div>
            );
          })
        ) : hasAbsent ? null : (
          <p className="text-muted text-center py-4">No hay turnos registrados para hoy.</p>
        )}
      </div>

      {hasAbsent && (
        <div className="mt-3 border rounded-3">
          <button
            type="button"
            className={`btn w-100 text-start d-flex justify-content-between align-items-center px-3 py-2 border-0 rounded-3 ${showAbsent ? '' : 'collapsed'}`}
            onClick={() => setShowAbsent(prev => !prev)}
            aria-expanded={showAbsent}
            style={{ background: 'none' }}
          >
            <span className="fw-semibold text-muted">
              <i className="bi bi-person-x me-2"></i>Ausentes
            </span>
            <span className="badge bg-secondary rounded-pill">{absentAppointments.length}</span>
          </button>
          <div className={`collapse ${showAbsent ? 'show' : ''}`}>
            <div className="px-3 pb-2">
              {absentAppointments.map(app => (
                <div key={app.id} className="d-flex justify-content-between align-items-center py-2 border-bottom border-light-subtle">
                  <div>
                    <div className="fw-medium text-dark">{app.patientName}</div>
                    <div className="small text-muted">{app.specialtyName} · {app.time}hs</div>
                  </div>
                  <span className="badge bg-warning-subtle text-warning rounded-pill">Ausente</span>
                </div>
              ))}
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
