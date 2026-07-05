
import { apiConfig, getAppointmentUrl } from '../config/apiConfig';
import { getAuthHeaders as getStoredAuthHeaders, getStoredAuthUser } from './authStorageService';

function getStoredUser() {
    return getStoredAuthUser();
}
const userBaseUrl = apiConfig.userBaseUrl;
function getAppointmentBaseUrl() {
    return getAppointmentUrl();
}
const fallbackSpecialties = [
    { id: '1', name: 'Kinesiología' },
    { id: '2', name: 'Terapia Ocupacional' },
    { id: '3', name: 'Fonoaudiología' },
    { id: '4', name: 'Psicología' }
];
const sessionSelectOptions = {
    result: [
        { value: 'Success', label: 'Éxito' },
        { value: 'Continue', label: 'Continuar' },
        { value: 'Failure', label: 'Falla' }
    ],
    generalEvolution: [
        { value: 'Improves', label: 'Mejora' },
        { value: 'Stable', label: 'Estable' },
        { value: 'Worsens', label: 'Empeora' }
    ],
    gait: [
        { value: 'Independent', label: 'Independiente' },
        { value: 'CaneAssisted', label: 'Con asistencia bastón' },
        { value: 'WalkerAssisted', label: 'Con asistencia andador' },
        { value: 'Limping', label: 'Claudicante' },
        { value: 'Spastic', label: 'Espástica' },
        { value: 'NonFunctional', label: 'No funcional' }
    ],
    edema: [
        { value: 'None', label: 'Sin edema' },
        { value: 'Grade1', label: 'Grado 1' },
        { value: 'Grade2', label: 'Grado 2' },
        { value: 'Grade3', label: 'Grado 3' },
        { value: 'Grade4', label: 'Grado 4' }
    ],
    functionalTest: [
        { value: 'TimedUpAndGo', label: 'Levantarse y caminar cronometrado' },
        { value: 'SixMinutesWalkTest', label: 'Test de 6 minutos' },
        { value: 'DynamicGaitIndex', label: 'Índice dinámico de marcha' },
        { value: 'BergBalanceScale', label: 'Escala de equilibrio de Berg' }
    ],
    fluency: [
        { value: 'Normal', label: 'Normal' },
        { value: 'MildDisfluency', label: 'Disfemia leve' },
        { value: 'Stuttering', label: 'Tartamudez' },
        { value: 'Repetitive', label: 'Repetitivo' }
    ],
    vocalPitch: [
        { value: 'Normal', label: 'Normal' },
        { value: 'HighPitched', label: 'Agudo' },
        { value: 'LowPitched', label: 'Grave' },
        { value: 'Monotone', label: 'Monótono' },
        { value: 'Fluctuating', label: 'Fluctuante' }
    ],
    speechRate: [
        { value: 'Normal', label: 'Normal' },
        { value: 'Tachylalia', label: 'Taquilalia' },
        { value: 'Bradylalia', label: 'Bradilalia' },
        { value: 'Asshythmic', label: 'Arrítmico' }
    ],
    auditoryComprehencion: [
        { value: 'Preserved', label: 'Conservada' },
        { value: 'MildImpairment', label: 'Alteración leve' },
        { value: 'ModerateImpairment', label: 'Alteración moderada' },
        { value: 'SevereImpairment', label: 'Alteración severa' }
    ],
    orientation: [
        { value: 'Oriented', label: 'Orientado' },
        { value: 'Disoriented', label: 'Desorientado' }
    ],
    motorSkills: [
        { value: 'Functional', label: 'Funcional' },
        { value: 'Semifunctional', label: 'Semifuncional' },
        { value: 'Nonfunctional', label: 'No funcional' }
    ],
    preservedAltered: [
        { value: 'Preserved', label: 'Preservado' },
        { value: 'Altered', label: 'Alterado' }
    ],
    taskCompletion: [
        { value: 'All', label: 'Todas' },
        { value: 'Most', label: 'Mayoría' },
        { value: 'Some', label: 'Algunas' },
        { value: 'Few', label: 'Pocas' },
        { value: 'None', label: 'Ninguna' }
    ]
};

const getAuthHeaders = getStoredAuthHeaders;
const getOptionLabel = (optionGroup, value) => (
    sessionSelectOptions[optionGroup]?.find(option => String(option.value) === String(value))?.label
    ?? value
    ?? '-'
);
const getResponseItems = (data) => data?.items ?? data?.Items ?? [];
const formatAppointmentTime = (value) => new Intl.DateTimeFormat('es-AR', {
    hour: '2-digit',
    minute: '2-digit'
}).format(new Date(value));
const getAppointmentValue = (appointment, key) => appointment[key] ?? appointment[key.charAt(0).toUpperCase() + key.slice(1)];
const normalizeDisciplineText = (value) => (
    String(value || '')
        .normalize('NFD')
        .replace(/[\u0300-\u036f]/g, '')
        .toLowerCase()
);
const getSpecialtyName = (specialtyId, specialtiesList) => (
    specialtiesList.find(specialty => String(specialty.id) === String(specialtyId))?.name ?? 'Especialidad'
);
function getDisciplineFromSpecialtyName(specialtyName = '') {
    const normalizedName = normalizeDisciplineText(specialtyName);

    if (normalizedName.includes('kine')) return 'Kinesiology';
    if (normalizedName.includes('fono') || normalizedName.includes('speech') || normalizedName.includes('audio')) return 'SpeechTherapy';
    if (normalizedName.includes('ocupa') || normalizedName.includes('terapia ocupacional')) return 'Occupational';
    if (normalizedName.includes('psico')) return 'Psychology';
    return '';
}
const mapTodayAppointment = (appointment, professionalData, specialtiesList, patientsById) => {
    const startAt = getAppointmentValue(appointment, 'startAt');
    const endAt = getAppointmentValue(appointment, 'endAt');
    const patientId = getAppointmentValue(appointment, 'patientId');
    const backendPatientName = getAppointmentValue(appointment, 'patient');
    const session = getAppointmentValue(appointment, 'session');
    const specialtyId = String(
        getAppointmentValue(appointment, 'specialtyId')
        ?? getAppointmentValue(appointment, 'specialityId')
        ?? professionalData.specialityId
        ?? professionalData.SpecialityId
        ?? ''
    );
    const asistence = Boolean(getAppointmentValue(appointment, 'asistence'));
    const patient = patientsById.get(Number(patientId));
    const patientName = backendPatientName
        || (patient ? `${patient.name ?? patient.Name} ${patient.surname ?? patient.Surname}`.trim() : `Paciente #${patientId}`);
    const specialtyName = getSpecialtyName(specialtyId, specialtiesList);

    return {
        id: getAppointmentValue(appointment, 'id') ?? getAppointmentValue(appointment, 'appointmentId'),
        patientId,
        patientName,
        startAt,
        endAt,
        time: formatAppointmentTime(startAt),
        endTime: formatAppointmentTime(endAt),
        specialtyId,
        specialtyName,
        workflowStatus: session ? 'Realizado' : 'Pendiente',
        status: session ? 'Realizado' : 'Pendiente',
        attendanceStatus: session ? 'Realizado' : asistence ? 'Presente' : 'Ausente',
        asistence,
        session
    };
};
const mapCompletedSessionLog = (appointment) => {
    const session = appointment.session;
    const getSessionValue = (key) => session?.[key] ?? session?.[key.charAt(0).toUpperCase() + key.slice(1)];

    return {
        id: getSessionValue('id') ?? appointment.id,
        appointmentId: appointment.id,
        patientId: appointment.patientId,
        patientName: appointment.patientName,
        discipline: getSessionValue('discipline') ?? appointment.specialtyName,
        result: getSessionValue('result') ?? 'Asistencia registrada',
        evolution: getSessionValue('generalEvolution') ?? 'Sin sesión cargada',
        startAt: appointment.startAt,
        endAt: appointment.endAt,
        timestamp: appointment.time,
        details: session ?? {}
    };
};
const getPatientFullName = (patient) => `${patient.name ?? patient.Name} ${patient.surname ?? patient.Surname}`.trim();
const fetchPatientsByIds = async (patientIds, headers, fallbackPatients = []) => {
    const uniquePatientIds = [...new Set(patientIds.map(Number).filter(Boolean))];
    if (uniquePatientIds.length === 0) {
        return new Map();
    }

    const patients = await Promise.all(
        uniquePatientIds.map(patientId =>
            fetch(`${userBaseUrl}/api/v1/patients/${patientId}`, { headers })
                .then(res => (res.ok ? res.json().then(patient => ({ patient, requestedPatientId: patientId })) : null))
                .catch(() => null)
        )
    );
    const patientsById = new Map(
        patients
            .filter(Boolean)
            .map(({ patient, requestedPatientId }) => [
                Number(patient.patientId ?? patient.PatientId ?? requestedPatientId),
                patient,
            ])
    );
    const fallbackPatientsByUserId = new Map(
        fallbackPatients.map(patient => [Number(patient.id ?? patient.Id), patient])
    );
    const fallbackPatientsByPatientId = new Map(
        fallbackPatients
            .filter(patient => patient.patientId ?? patient.PatientId)
            .map(patient => [Number(patient.patientId ?? patient.PatientId), patient])
    );

    uniquePatientIds.forEach(patientId => {
        if (fallbackPatientsByPatientId.has(patientId)) {
            patientsById.set(patientId, fallbackPatientsByPatientId.get(patientId));
        } else if (!patientsById.has(patientId) && fallbackPatientsByUserId.has(patientId)) {
            patientsById.set(patientId, fallbackPatientsByUserId.get(patientId));
        }
    });

    return patientsById;
};
const parseApiError = async (response) => {
    const contentType = response.headers.get('content-type');

    if (contentType?.includes('application/json')) {
        const data = await response.json();
        if (data?.errors && typeof data.errors === 'object') {
            const validationMessages = Object.values(data.errors)
                .flat()
                .filter(Boolean)
                .join(' ');

            if (validationMessages) {
                return validationMessages;
            }
        }

        return data?.message
            ?? data?.Message
            ?? data?.error
            ?? data?.Error
            ?? data?.detail
            ?? data?.Detail
            ?? data?.title
            ?? data?.Title
            ?? `No se pudo completar la operación. Código ${response.status}.`;
    }

    const text = await response.text();
    return text || `No se pudo completar la operación. Código ${response.status}.`;
};
function getInitialFormState(discipline) {
    const common = {
        result: 'Continue',
        generalEvolution: 'Stable',
        observations: '',
        files: []
    };
    switch (discipline) {
        case 'Kinesiology':
            return {
                ...common,
                painScale: 5,
                rangeOfMotion: 90,
                muscleStrength: 3,
                gait: 'Independent',
                edema: 'None',
                functionalTest: 'TimedUpAndGo',
                functionalTestResult: ''
            };
        case 'SpeechTherapy':
            return {
                ...common,
                speechIntelligibility: 80,
                fluency: 'Normal',
                vocalPitch: 'Normal',
                speechRate: 'Normal',
                auditoryComprehencion: 'Preserved'
            };
        case 'Occupational':
            return {
                ...common,
                independenceScale: 5,
                fineMotorSkills: 'Functional',
                grossMotorSkills: 'Functional',
                orientation: 'Oriented',
                attention: 'Preserved',
                memory: 'Preserved'
            };
        case 'Psychology':
            return {
                ...common,
                moodScale: 5,
                anxietyLevel: 5,
                taskCompletion: 'Some'
            };
        default:
            return common;
    }
}
function getDisciplineBySpecialty(specialtyId, specialtiesList) {
    const spec = specialtiesList.find(s => String(s.id) === String(specialtyId));
    return getDisciplineFromSpecialtyName(spec?.name) || 'Kinesiology';
}
function renderReadOnlyMetrics(details) {
    const disc = details.discipline || '';
    const speechMetric = details.speechMetric ?? details.SpeechMetric ?? details;
    const occupationalMetric = details.occupationalMetric
        ?? details.OccupationalMetric
        ?? details.occupationalTherapyMetric
        ?? details.OccupationalTherapyMetric
        ?? details;
    if (disc.includes('Kinesiology')) {
        return (
            <div className="row g-3">
                <div className="col-6">
                    <span className="text-muted small d-block">Escala de Dolor</span>
                    <strong className="text-dark">{details.painScale} / 10</strong>
                </div>
                <div className="col-6">
                    <span className="text-muted small d-block">Rango de Movimiento</span>
                    <strong className="text-dark">{details.rangeOfMotion}°</strong>
                </div>
                <div className="col-6">
                    <span className="text-muted small d-block">Fuerza Muscular</span>
                    <strong className="text-dark">{details.muscleStrength} / 5</strong>
                </div>
                <div className="col-6">
                    <span className="text-muted small d-block">Marcha</span>
                    <strong className="text-dark">{getOptionLabel('gait', details.gait)}</strong>
                </div>
                <div className="col-6">
                    <span className="text-muted small d-block">Edema</span>
                    <strong className="text-dark">{getOptionLabel('edema', details.edema)}</strong>
                </div>
                <div className="col-6">
                    <span className="text-muted small d-block">Test Funcional</span>
                    <strong className="text-dark">{getOptionLabel('functionalTest', details.functionalTest)}</strong>
                </div>
                {details.functionalTestResult && (
                    <div className="col-12">
                        <span className="text-muted small d-block">Resultado de Test</span>
                        <div className="bg-light p-2 rounded border border-light-subtle small mt-1 text-dark">{details.functionalTestResult}</div>
                    </div>
                )}
            </div>
        );
    }

    if (disc.includes('SpeechTherapy') || disc.includes('Speech')) {
        return (
            <div className="row g-3">
                <div className="col-6">
                    <span className="text-muted small d-block">Inteligibilidad del Habla</span>
                    <strong className="text-dark">{speechMetric.speechIntelligibility ?? speechMetric.SpeechIntelligibility ?? '-'}%</strong>
                </div>
                <div className="col-6">
                    <span className="text-muted small d-block">Fluidez del Habla</span>
                    <strong className="text-dark">{getOptionLabel('fluency', speechMetric.fluency ?? speechMetric.Fluency)}</strong>
                </div>
                <div className="col-6">
                    <span className="text-muted small d-block">Tono Vocal</span>
                    <strong className="text-dark">{getOptionLabel('vocalPitch', speechMetric.vocalPitch ?? speechMetric.VocalPitch)}</strong>
                </div>
                <div className="col-6">
                    <span className="text-muted small d-block">Velocidad del Habla</span>
                    <strong className="text-dark">{getOptionLabel('speechRate', speechMetric.speechRate ?? speechMetric.SpeechRate)}</strong>
                </div>
                <div className="col-12">
                    <span className="text-muted small d-block">Comprensión Auditiva</span>
                    <strong className="text-dark">{getOptionLabel('auditoryComprehencion', speechMetric.auditoryComprehencion ?? speechMetric.AuditoryComprehencion)}</strong>
                </div>
            </div>
        );
    }
    const normalizedDisc = normalizeDisciplineText(disc);
    if (disc.includes('Occupational') || normalizedDisc.includes('ocupa')) {
        return (
            <div className="row g-3">
                <div className="col-6">
                    <span className="text-muted small d-block">Escala de Independencia</span>
                    <strong className="text-dark">{occupationalMetric.independenceScale ?? occupationalMetric.IndependenceScale ?? '-'} / 10</strong>
                </div>
                <div className="col-6">
                    <span className="text-muted small d-block">Orientación</span>
                    <strong className="text-dark">{getOptionLabel('orientation', occupationalMetric.orientation ?? occupationalMetric.Orientation)}</strong>
                </div>
                <div className="col-6">
                    <span className="text-muted small d-block">Motricidad Fina</span>
                    <strong className="text-dark">{getOptionLabel('motorSkills', occupationalMetric.fineMotorSkills ?? occupationalMetric.FineMotorSkills)}</strong>
                </div>
                <div className="col-6">
                    <span className="text-muted small d-block">Motricidad Gruesa</span>
                    <strong className="text-dark">{getOptionLabel('motorSkills', occupationalMetric.grossMotorSkills ?? occupationalMetric.GrossMotorSkills)}</strong>
                </div>
                <div className="col-6">
                    <span className="text-muted small d-block">Atención</span>
                    <strong className="text-dark">{getOptionLabel('preservedAltered', occupationalMetric.attention ?? occupationalMetric.Attention)}</strong>
                </div>
                <div className="col-6">
                    <span className="text-muted small d-block">Memoria</span>
                    <strong className="text-dark">{getOptionLabel('preservedAltered', occupationalMetric.memory ?? occupationalMetric.Memory)}</strong>
                </div>
            </div>
        );
    }
    if (disc.includes('Psychology') || disc.includes('Psy')) {
        return (
            <div className="row g-3">
                <div className="col-6">
                    <span className="text-muted small d-block">Estado de Ánimo</span>
                    <strong className="text-dark">{details.moodScale} / 10</strong>
                </div>
                <div className="col-6">
                    <span className="text-muted small d-block">Nivel de Ansiedad</span>
                    <strong className="text-dark">{details.anxietyLevel} / 10</strong>
                </div>
                <div className="col-12">
                    <span className="text-muted small d-block">Cumplimiento de Tareas</span>
                    <strong className="text-dark">{getOptionLabel('taskCompletion', details.taskCompletion)}</strong>
                </div>
            </div>
        );
    }
    return <p className="text-muted small">No hay métricas específicas registradas.</p>;
}
const disciplineMapping = {
    'Kinesiology': {
        endpoint: 'kinesiology',
        bodyValue: 'Kinesiology'
    },
    'SpeechTherapy': {
        endpoint: 'speech-therapy',
        bodyValue: 'SpeechTherapy'
    },
    'Occupational': {
        endpoint: 'occupational',
        bodyValue: 'OccupationalTherapy'
    },
    'Psychology': {
        endpoint: 'psychology',
        bodyValue: 'Psychology'
    }
};
const sessionResultLabels = {
    Success: 'Éxito',
    Continue: 'Continuar',
    Failure: 'Falla'
};
const evolutionLabels = {
    Improves: 'Mejora',
    Stable: 'Estable',
    Worsens: 'Empeora'
};
const disciplineLabels = {
    Kinesiology: 'Kinesiología',
    SpeechTherapy: 'Fonoaudiología',
    OccupationalTherapy: 'Terapia Ocupacional',
    Occupational: 'Terapia Ocupacional',
    Psychology: 'Psicología'
};

export {
  getStoredUser,
  userBaseUrl,
  getAppointmentBaseUrl,
  fallbackSpecialties,
  sessionSelectOptions,
  getAuthHeaders,
  getResponseItems,
  formatAppointmentTime,
  getAppointmentValue,
  getSpecialtyName,
  mapTodayAppointment,
  mapCompletedSessionLog,
  getPatientFullName,
  fetchPatientsByIds,
  parseApiError,
  getInitialFormState,
  getDisciplineFromSpecialtyName,
  getDisciplineBySpecialty,
  renderReadOnlyMetrics,
  disciplineMapping,
  sessionResultLabels,
  evolutionLabels,
  disciplineLabels,
};
