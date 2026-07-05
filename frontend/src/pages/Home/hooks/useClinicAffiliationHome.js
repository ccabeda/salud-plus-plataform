import { useEffect, useState } from 'react';
import { apiConfig } from '../../../config/apiConfig';

const clinicBaseUrl = apiConfig.clinicBaseUrl;

export const fallbackClinics = [
  { id: 1, name: 'Salud+ Centro', venue: 'Av. Colon 1240, Cordoba', phoneNumber: '3514001001' },
  { id: 2, name: 'Salud+ Norte', venue: 'Av. Rafael Nunez 4120, Cordoba', phoneNumber: '3514001002' },
  { id: 3, name: 'Salud+ Nueva Cordoba', venue: 'Obispo Trejo 780, Cordoba', phoneNumber: '3514001003' },
  { id: 4, name: 'Salud+ Villa Allende', venue: 'Rio de Janeiro 220, Villa Allende', phoneNumber: '3514001004' },
];

export const affiliationSteps = [
  {
    icon: 'bi-person-vcard',
    title: 'Acercate a recepción',
    description: 'Una secretaria valida tus datos personales y confirma a qué clínica querés afiliarte.',
  },
  {
    icon: 'bi-clipboard2-pulse',
    title: 'Presentá tu cobertura',
    description: 'Se registra tu seguro de salud o cobertura particular para dejar tu ficha inicial completa.',
  },
  {
    icon: 'bi-shield-check',
    title: 'Activá tu acceso',
    description: 'Cuando tu afiliación queda aprobada, recibís las indicaciones para usar el portal Salud+.',
  },
];

export const requiredDocuments = [
  'DNI o documento vigente',
  'Credencial de seguro de salud',
  'Teléfono y correo de contacto',
  'Datos de contacto de emergencia',
];

export const virtualOptions = [
  {
    icon: 'bi-telephone',
    title: 'Llamada con secretaría',
    description: 'Consultá la lista de números de secretaría disponibles para comunicarte con la clínica que prefieras.',
    action: 'Ver teléfonos',
  },
  {
    icon: 'bi-envelope',
    title: 'Consulta por correo',
    description: 'Completá una solicitud con tus datos para que secretaría pueda responderte por mail o coordinar una llamada.',
    action: 'Enviar consulta',
    opensMailForm: true,
  },
  {
    icon: 'bi-geo-alt',
    title: 'Ubicaciones',
    description: 'Consultá las sedes disponibles y elegí cuál te queda más cómoda para completar la afiliación.',
    action: 'Ver ubicaciones',
    opensLocations: true,
  },
];

const emptyMailForm = {
  fullName: '',
  document: '',
  phone: '',
  email: '',
  healthInsurance: '',
  clinic: '',
  preferredTime: '',
  message: '',
};

export default function useClinicAffiliationHome() {
  const [showMailForm, setShowMailForm] = useState(false);
  const [contactModal, setContactModal] = useState(null);
  const [clinics, setClinics] = useState(fallbackClinics);
  const [mailErrors, setMailErrors] = useState({});
  const [mailStatus, setMailStatus] = useState('');
  const [mailForm, setMailForm] = useState(emptyMailForm);

  useEffect(() => {
    fetch(`${clinicBaseUrl}/api/v1/clinics`)
      .then(response => {
        if (!response.ok) {
          throw new Error('No se pudieron cargar las clínicas.');
        }

        return response.json();
      })
      .then(data => {
        const mappedClinics = Array.from(
          new Map(data.map(clinic => {
            const mappedClinic = {
              id: clinic.id ?? clinic.Id,
              name: clinic.name ?? clinic.Name,
              venue: clinic.venue ?? clinic.Venue,
              phoneNumber: clinic.phoneNumber ?? clinic.PhoneNumber,
            };

            return [mappedClinic.name, mappedClinic];
          })).values()
        );

        if (mappedClinics.length > 0) {
          setClinics(mappedClinics);
        }
      })
      .catch(() => setClinics(fallbackClinics));
  }, []);

  const handleMailFormChange = (event) => {
    const { name, value } = event.target;
    const nextValue = ['document', 'phone'].includes(name)
      ? value.replace(/\D/g, '')
      : value;

    setMailForm((currentForm) => ({
      ...currentForm,
      [name]: nextValue,
    }));
    setMailErrors((currentErrors) => ({
      ...currentErrors,
      [name]: '',
    }));
    setMailStatus('');
  };

  const validateMailForm = () => {
    const nextErrors = {};

    if (!mailForm.fullName.trim()) {
      nextErrors.fullName = 'Ingresá tu nombre y apellido.';
    }

    if (!mailForm.document.trim()) {
      nextErrors.document = 'Ingresá tu DNI.';
    }

    if (!mailForm.phone.trim()) {
      nextErrors.phone = 'Ingresá un teléfono de contacto.';
    }

    if (!mailForm.email.trim()) {
      nextErrors.email = 'Ingresá tu correo electrónico.';
    } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(mailForm.email.trim())) {
      nextErrors.email = 'Ingresá un correo válido.';
    }

    if (!mailForm.clinic) {
      nextErrors.clinic = 'Seleccioná una clínica o sede.';
    }

    if (!mailForm.preferredTime.trim()) {
      nextErrors.preferredTime = 'Indicá un horario preferido para la llamada.';
    }

    setMailErrors(nextErrors);
    return Object.keys(nextErrors).length === 0;
  };

  const handleMailFormSubmit = (event) => {
    event.preventDefault();

    if (!validateMailForm()) {
      setMailStatus('');
      return;
    }

    const subject = encodeURIComponent('Solicitud de afiliación - Salud+');
    const body = encodeURIComponent(
      `Hola, quiero iniciar mi afiliación a la clínica.

Nombre y apellido: ${mailForm.fullName}
DNI: ${mailForm.document}
Teléfono: ${mailForm.phone}
Email: ${mailForm.email}
Seguro de salud: ${mailForm.healthInsurance}
Clínica o sede: ${mailForm.clinic}
Horario preferido para llamada: ${mailForm.preferredTime}
Mensaje: ${mailForm.message}`
    );

    window.location.href = `mailto:secretaria@salud.com?subject=${subject}&body=${body}`;
    setMailStatus('Correo preparado correctamente. Revisá tu aplicación de correo para enviarlo.');
  };

  const handleVirtualAction = (option) => {
    if (option.opensMailForm) {
      setShowMailForm(true);
      return;
    }

    if (option.opensLocations) {
      setContactModal('locations');
      return;
    }

    setContactModal('phones');
  };

  const handleCloseMailForm = () => {
    setShowMailForm(false);
    setMailErrors({});
    setMailStatus('');
  };

  const handleCloseContactModal = () => {
    setContactModal(null);
  };

  const getContactModalContent = () => {
    if (contactModal === 'locations') {
      return {
        title: 'Ubicaciones disponibles',
        description: 'Estas son las sedes donde podés completar el alta presencial con secretaría.',
        icon: 'bi-geo-alt',
        detailType: 'venue',
      };
    }

    return {
      title: 'Teléfonos de secretaría',
      description: 'Elegí la clínica más conveniente y comunicate con secretaría para iniciar la afiliación.',
      icon: 'bi-telephone',
      detailType: 'phone',
    };
  };

  return {
    affiliationSteps,
    requiredDocuments,
    virtualOptions,
    showMailForm,
    contactModal,
    clinics,
    mailErrors,
    mailStatus,
    mailForm,
    handleMailFormChange,
    handleMailFormSubmit,
    handleVirtualAction,
    handleCloseMailForm,
    handleCloseContactModal,
    getContactModalContent,
  };
}
