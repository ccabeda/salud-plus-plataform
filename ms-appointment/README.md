# MS-Appointment
<img width="188" height="188" alt="image" src="https://github.com/user-attachments/assets/30a5b37d-9e8d-4ca9-9d9f-985ccd8bbc18" />

Microservicio de gestion de turnos, agendas y sesiones clinicas del sistema Salud+.

## Stack

.NET 8 + EF Core + SQL Server + MediatR 12 + JWT Bearer + MailKit + EPPlus

## Que maneja

- **Turnos**: Creacion, cancelacion, reprogramacion, turnos especiales fuera de agenda
- **Asistencia**: Marcar asistencia del paciente, asistencia diaria masiva
- **Pagos**: Detalle de pago por turno, marcado como pagado
- **Agendas**: Configuracion de disponibilidad horaria por profesional
- **Sesiones clinicas**: Registro de sesiones por disciplina (Kinesiologia, Fonoaudiologia, Terapia Ocupacional, Psicologia) con metricas especificas
- **Archivos adjuntos**: Subida y consulta de archivos asociados a sesiones
- **Notificaciones**: Background jobs para alertas de ausencia, mensajes motivacionales, recordatorios de turnos
- **Metricas**: Conteo mensual de turnos, reportes por disciplina, evolucion del paciente

## Estructura de carpetas

```
MS-Appointment/
├── Api/                          # Presentacion
│   ├── Controllers/              # Appointment, Agenda, Session
│   ├── Middlewares/              # ExceptionMiddleware
│   ├── WebRequestDto/            # DTOs de entrada para sesiones
│   └── Program.cs
├── Application/                  # Casos de uso (con MediatR para sesiones)
│   ├── DTOs/                     # Request/Response objects
│   ├── Interfaces/               # IHandler, IRepository (Command/Query), IService
│   └── UseCases/
│       ├── _Agenda/              # CRUD agendas
│       ├── _Appointment/         # CRUD turnos, asistencia, pagos, reschedule
│       ├── _Session/             # Sesiones 4 disciplinas + metricas
│       └── _AuditLog/            # Logs de auditoria
├── Domain/                       # Entidades
│   ├── Entities/                 # Appointment, Agenda, Session, KinesiologyMetric,
│   │                             # SpeechTherapyMetric, OccupationalTherapyMetric,
│   │                             # PsychologyMetric, AttachedFile
│   ├── Enum/                     # DisciplinesEnums, SessionEnums, metric enums
│   └── Exceptions/               # BadRequest, Conflict, NotFound, Unauthorized
└── Infrastructure/               # Persistencia y servicios
    ├── BackgroundJobs/           # AbsenceAlert, MotivationalMessages, NotifyNextAppointments, CheckWorsening
    ├── Persistence/              # DbContext, Configurations, Migrations
    ├── Repositories/             # Commands + Queries + UnitOfWork
    └── Services/                 # EmailService, WhatsAppService, MicroserviceUser, MicroserviceHistory
```

## Endpoints principales

Base: `/api/v1/clinics/{clinicId}`

| Ruta | Descripcion |
|---|---|
| `POST /appointments` | Crear turno |
| `PATCH /appointments/{id}/assistance` | Marcar asistencia |
| `DELETE /appointments/{id}` | Eliminar turno |
| `PATCH /appointments/{id}/reschedule` | Reprogramar |
| `POST /appointments/special` | Turno especial |
| `PATCH /appointments/day-assistance` | Asistencia del dia |
| `GET /appointments/{id}/payment` | Detalle de pago |
| `PATCH /appointments/{id}/mark-paid` | Marcar pagado |
| `GET /appointments/monthly-count` | Conteo mensual |
| `GET /patients/{patientId}/appointments` | Turnos del paciente |
| `GET /professionals/{professionalId}/appointments/today` | Turnos del dia |
| `POST /professionals/{professionalId}/agenda` | Crear agenda |
| `GET /professionals/{professionalId}/agenda` | Agenda del profesional |
| `POST /appointments/{id}/sessions/kinesiology` | Sesion de kinesiologia |
| `POST /appointments/{id}/sessions/speech-therapy` | Sesion de fonoaudiologia |
| `POST /appointments/{id}/sessions/occupational` | Sesion de TO |
| `POST /appointments/{id}/sessions/psychology` | Sesion de psicologia |

## Interaccion con otros microservicios

- **MS-User**: Consulta datos de pacientes y profesionales via service account
- **MS-History**: Envia datos de sesiones al historial clinico
- **MS-Clinic**: Consultada por PaymentController para obtener detalle de turnos
