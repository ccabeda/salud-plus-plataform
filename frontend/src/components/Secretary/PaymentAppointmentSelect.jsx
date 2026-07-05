import SecretarySearchSelect from './SecretarySearchSelect';

const hasExplicitTimezone = (value) => /(?:Z|[+-]\d{2}:?\d{2})$/i.test(value);

const parseAppointmentDateTime = (value) => {
  if (typeof value === 'string' && value.includes('T') && !hasExplicitTimezone(value)) {
    return new Date(`${value}Z`);
  }

  return new Date(value);
};

const formatDateTime = (value) => new Intl.DateTimeFormat('es-AR', {
  hour: '2-digit',
  minute: '2-digit',
}).format(parseAppointmentDateTime(value));

export default function PaymentAppointmentSelect({
  patients,
  patientId,
  appointments,
  loading,
  selectedAppointment,
  onPatientChange,
  onSearchAppointments,
  onSelectAppointment,
}) {
  const patientOptions = patients.map(patient => ({
    value: patient.id,
    label: `${patient.name}${patient.email ? ` - ${patient.email}` : ''}`,
  }));

  return (
    <section className="payment-panel">
      <div className="payment-section-heading">
        <span>Paciente</span>
        <h2>Turnos de hoy</h2>
      </div>

      <div className="payment-search-grid">
        <SecretarySearchSelect
          value={patientId}
          options={patientOptions}
          placeholder="Seleccioná un paciente"
          searchPlaceholder="Buscar paciente"
          emptyText="No hay pacientes disponibles"
          onChange={(value) => {
            onPatientChange(value);
            onSearchAppointments(value);
          }}
        />
        <button
          type="button"
          className="btn btn-salud payment-refresh-button"
          disabled={!patientId || loading}
          onClick={() => onSearchAppointments(patientId)}
        >
          <i className={`bi ${loading ? 'bi-arrow-repeat' : 'bi-search'} me-2`} />
          {loading ? 'Consultando...' : 'Consultar turnos'}
        </button>
      </div>

      <div className="payment-appointments-list">
        {appointments.length === 0 && (
          <div className="payment-empty-state">
            <i className="bi bi-calendar-x" />
            <p>No hay turnos cargados para pagar.</p>
          </div>
        )}

        {appointments.map(appointment => {
          const isSelected = String(selectedAppointment?.id) === String(appointment.id);

          return (
            <article className={`payment-appointment-card ${isSelected ? 'is-selected' : ''}`} key={appointment.id}>
              <div>
                <strong>{formatDateTime(appointment.startAt)} - {formatDateTime(appointment.endAt)}</strong>
                <span>{appointment.professionalName}</span>
                <small>{appointment.specialty}</small>
              </div>
              <button
                type="button"
                className="btn btn-outline-teal payment-select-button"
                onClick={() => onSelectAppointment(appointment)}
              >
                Pagar
              </button>
            </article>
          );
        })}
      </div>
    </section>
  );
}
