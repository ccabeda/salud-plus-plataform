import useSecretaryPayment from '../../hooks/useSecretaryPayment';
import { formatPrice } from '../../services/clinicService';
import PaymentAppointmentSelect from './PaymentAppointmentSelect';
import './PaymentView.css';

export default function PaymentView({ patients, storedUser, triggerAlert }) {
  const payment = useSecretaryPayment({ patients, storedUser, triggerAlert });
  const details = payment.paymentDetails;
  const appointment = payment.selectedAppointment;

  return (
    <section className="payment-page">
      <div className="payment-header">
        <div>
          <span className="payment-kicker">Caja</span>
          <h1>Pagos de turnos</h1>
          <p>Seleccioná un paciente, elegí un turno de hoy y confirmá el pago.</p>
        </div>
        <i className="bi bi-credit-card-2-front payment-header-icon" />
      </div>

      {payment.error && (
        <div className="alert alert-danger alert-dismissible fade show shadow-sm" role="alert">
          <strong>Error: </strong>{payment.error}
          <button type="button" className="btn-close" onClick={() => payment.setError('')} aria-label="Close"></button>
        </div>
      )}

      {payment.paymentSuccess && (
        <div className="alert alert-success alert-dismissible fade show shadow-sm" role="alert">
          {payment.paymentSuccess}
        </div>
      )}

      <div className="payment-layout">
        <PaymentAppointmentSelect
          patients={patients}
          patientId={payment.patientId}
          appointments={payment.appointments}
          loading={payment.loading}
          selectedAppointment={payment.selectedAppointment}
          onPatientChange={payment.setPatientId}
          onSearchAppointments={payment.searchAppointments}
          onSelectAppointment={payment.selectAppointment}
        />

        <section className="payment-panel payment-summary-panel">
          <div className="payment-section-heading">
            <span>Resumen</span>
            <h2>Detalle del pago</h2>
          </div>

          {!details && (
            <div className="payment-empty-state payment-summary-empty">
              <i className="bi bi-receipt" />
              <p>Elegí un turno para ver el importe final.</p>
            </div>
          )}

          {details && (
            <>
              <div className="payment-summary-list">
                <div>
                  <span>Paciente</span>
                  <strong>{appointment.patientName}</strong>
                </div>
                <div>
                  <span>Profesional</span>
                  <strong>{appointment.professionalName}</strong>
                </div>
                <div>
                  <span>Nivel</span>
                  <strong>{details.patientLevel}</strong>
                </div>
                <div>
                  <span>Monto</span>
                  <strong>{formatPrice(details.originalPrice)}</strong>
                </div>
                <div>
                  <span>Descuento</span>
                  <strong>{formatPrice(details.discount)}</strong>
                </div>
                <div>
                  <span>Monto final</span>
                  <strong className="payment-total">{details.isFree ? 'Sin cargo' : formatPrice(details.price)}</strong>
                </div>
              </div>

              <button
                type="button"
                className="btn btn-salud payment-confirm-button"
                disabled={payment.isConfirmingPayment || !payment.paymentDetails}
                onClick={payment.confirmPayment}
              >
                <i className={`bi ${payment.isConfirmingPayment ? 'bi-arrow-repeat' : 'bi-check-circle'} me-2`} />
                {payment.isConfirmingPayment ? 'Confirmando...' : 'Confirmar pago'}
              </button>
            </>
          )}
        </section>
      </div>
    </section>
  );
}
