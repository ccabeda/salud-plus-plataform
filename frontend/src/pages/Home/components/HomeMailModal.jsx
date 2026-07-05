import { useState } from 'react';

export default function HomeMailModal({
  clinics,
  mailForm,
  mailErrors,
  mailStatus,
  onChange,
  onSubmit,
  onClose,
}) {
  const [isClinicSelectOpen, setIsClinicSelectOpen] = useState(false);
  const selectedClinic = clinics.find(clinic => clinic.name === mailForm.clinic);

  const handleClinicSelect = (clinicName) => {
    onChange({
      target: {
        name: 'clinic',
        value: clinicName,
      },
    });
    setIsClinicSelectOpen(false);
  };

  return (
    <div className="home-modal-overlay" role="dialog" aria-modal="true" aria-labelledby="mail-form-title">
      <form className="home-mail-form home-mail-modal" onSubmit={onSubmit} noValidate>
        <button className="home-modal-close" type="button" onClick={onClose} aria-label="Cerrar solicitud por mail">
          <i className="bi bi-x-lg" />
        </button>

        <div className="home-mail-form-heading">
          <span className="home-section-kicker">Solicitud por mail</span>
          <h3 id="mail-form-title">Pedí que secretaría se comunique con vos</h3>
          <p>
            Completá tus datos y se abrirá un correo listo para enviar. La secretaria usará esta información para orientarte con la afiliación.
          </p>
        </div>

        <div className="home-mail-grid">
          <label>
            Nombre y apellido
            <input type="text" name="fullName" value={mailForm.fullName} onChange={onChange} placeholder="Ej: Martina Gomez" aria-invalid={Boolean(mailErrors.fullName)} />
            {mailErrors.fullName && <span className="home-field-error">{mailErrors.fullName}</span>}
          </label>

          <label>
            DNI
            <input type="text" name="document" value={mailForm.document} onChange={onChange} placeholder="Ej: 40123456" inputMode="numeric" aria-invalid={Boolean(mailErrors.document)} />
            {mailErrors.document && <span className="home-field-error">{mailErrors.document}</span>}
          </label>

          <label>
            Teléfono
            <input type="tel" name="phone" value={mailForm.phone} onChange={onChange} placeholder="Ej: 3515550123" inputMode="numeric" aria-invalid={Boolean(mailErrors.phone)} />
            {mailErrors.phone && <span className="home-field-error">{mailErrors.phone}</span>}
          </label>

          <label>
            Email
            <input type="email" name="email" value={mailForm.email} onChange={onChange} placeholder="Ej: paciente@mail.com" aria-invalid={Boolean(mailErrors.email)} />
            {mailErrors.email && <span className="home-field-error">{mailErrors.email}</span>}
          </label>

          <label>
            Seguro de salud
            <input type="text" name="healthInsurance" value={mailForm.healthInsurance} onChange={onChange} placeholder="Ej: OSDE, Swiss Medical, particular" />
          </label>

          <label>
            Clínica o sede
            <div className={`home-mail-select ${isClinicSelectOpen ? 'is-open' : ''}`}>
              <button
                className={`home-mail-select-trigger ${mailErrors.clinic ? 'is-invalid' : ''}`}
                type="button"
                onClick={() => setIsClinicSelectOpen(current => !current)}
                aria-expanded={isClinicSelectOpen}
                aria-invalid={Boolean(mailErrors.clinic)}
              >
                <span>{selectedClinic?.name ?? 'Seleccioná una clínica'}</span>
                <i className="bi bi-chevron-down" />
              </button>
              {isClinicSelectOpen && (
                <div className="home-mail-select-menu">
                  {clinics.map(clinic => (
                    <button
                      className={`home-mail-select-option ${clinic.name === mailForm.clinic ? 'is-selected' : ''}`}
                      key={clinic.id ?? clinic.name}
                      type="button"
                      onClick={() => handleClinicSelect(clinic.name)}
                    >
                      <span>{clinic.name}</span>
                      {clinic.venue && <small>{clinic.venue}</small>}
                    </button>
                  ))}
                </div>
              )}
            </div>
            {mailErrors.clinic && <span className="home-field-error">{mailErrors.clinic}</span>}
          </label>

          <label>
            Horario preferido para llamada
            <input type="text" name="preferredTime" value={mailForm.preferredTime} onChange={onChange} placeholder="Ej: Lunes por la mañana" aria-invalid={Boolean(mailErrors.preferredTime)} />
            {mailErrors.preferredTime && <span className="home-field-error">{mailErrors.preferredTime}</span>}
          </label>

          <label className="home-mail-message">
            Mensaje adicional
            <textarea name="message" value={mailForm.message} onChange={onChange} placeholder="Contanos si tenés alguna consulta puntual." rows="4" />
          </label>
        </div>

        <div className="home-mail-actions">
          <button className="btn home-virtual-action" type="submit">
            <i className="bi bi-envelope-arrow-up" />
            Enviar por correo
          </button>
          <span>Se abrirá tu aplicación de correo con el mensaje armado.</span>
        </div>
        {mailStatus && <p className="home-mail-success">{mailStatus}</p>}
      </form>
    </div>
  );
}
