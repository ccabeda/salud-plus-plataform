# MS-Appointment

Microservicio de turnos, agendas, asistencia, sesiones clinicas y metricas del sistema Salud+.

## Responsabilidad

Este servicio administra:

- Creacion, eliminacion y reprogramacion de turnos.
- Agendas de profesionales.
- Disponibilidad horaria.
- Bloqueos de agenda profesional.
- Asistencia de pacientes.
- Estado de pago de turnos.
- Sesiones clinicas por disciplina.
- Metricas especificas de kinesiologia, fonoaudiologia, terapia ocupacional y psicologia.
- Adjuntos de sesiones.
- Alertas clinicas y mensajes automaticos.

## Puerto local

```text
https://localhost:7003/swagger
```

## Stack

- .NET 8
- ASP.NET Core
- Entity Framework Core
- SQL Server
- JWT Bearer Authentication
- MediatR
- MailKit
- EPPlus
- Swagger / OpenAPI

## Estructura

```text
ms-appointment/
  Api/             Controllers, web requests, middleware, extensions y Program.cs
  Application/     DTOs, interfaces, servicios y casos de uso
  Domain/          Entidades, enums y excepciones
  Infrastructure/  DbContext, repositorios, seeds, migraciones, jobs y servicios externos
```

## Endpoints principales

Base: `/api/v1/clinics/{clinicId}`

| Ruta | Uso |
|---|---|
| `POST /appointments` | Crear turno |
| `DELETE /appointments/{id}` | Eliminar turno |
| `PATCH /appointments/{id}/reschedule` | Reprogramar turno |
| `PATCH /appointments/{id}/assistance` | Marcar asistencia |
| `PATCH /appointments/day-assistance` | Marcar asistencia diaria del paciente |
| `GET /appointments/{id}/payment` | Obtener detalle de pago |
| `PATCH /appointments/{id}/mark-paid` | Marcar turno como pagado |
| `GET /appointments/monthly-count` | Conteo mensual de turnos y asistencias |
| `GET /patients/{patientId}/appointments` | Turnos por paciente |
| `GET /professionals/{professionalId}/appointments/today` | Agenda diaria del profesional |
| `GET /professionals/{professionalId}/appointments/monthly` | Agenda mensual del profesional |
| `POST /professionals/{professionalId}/agenda` | Crear agenda profesional |
| `GET /professionals/{professionalId}/agenda` | Obtener agenda profesional |
| `POST /professionals/{professionalId}/special-appointments` | Bloquear horario profesional |
| `GET /professionals/{professionalId}/special-appointments` | Obtener bloqueos |
| `POST /appointments/{id}/sessions/kinesiology` | Crear sesion de kinesiologia |
| `POST /appointments/{id}/sessions/speech-therapy` | Crear sesion de fonoaudiologia |
| `POST /appointments/{id}/sessions/occupational` | Crear sesion de terapia ocupacional |
| `POST /appointments/{id}/sessions/psychology` | Crear sesion de psicologia |

## Integracion con otros servicios

- `MS-User`: consulta pacientes, profesionales, disciplinas y especialidades.
- `MS-History`: registra informacion clinica y consulta historial cuando corresponde.
- `MS-Clinic`: consulta turnos para pagos.
- Frontend: consume turnos, agendas, asistencia, sesiones, bloqueos y metricas.

## Background jobs

El servicio contiene jobs para:

- Alertas de ausencias.
- Deteccion de empeoramiento.
- Mensajes motivacionales.
- Recordatorios de proximos turnos cuando estan habilitados por configuracion.

## Configuracion

Los valores sensibles deben ir en `dotnet user-secrets`, variables de entorno o archivos locales ignorados:

- Connection string.
- Clave JWT.
- URLs de microservicios externos.
- Credenciales de service accounts.
- SMTP si se habilitan notificaciones.

Ejemplo:

```powershell
cd ms-appointment\Api
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=SaludAppointment;Trusted_Connection=True;TrustServerCertificate=True"
```

## Comandos

```powershell
dotnet restore .\ms-appointment\MS-Appointment.slnx
dotnet build .\ms-appointment\Api\Api.csproj
dotnet run --project .\ms-appointment\Api\Api.csproj
```

## Notas tecnicas

- El `clinicId` viaja en la ruta para permitir separacion por clinica.
- Las validaciones de disponibilidad y solapamiento se resuelven en backend.
- Las sesiones usan `multipart/form-data` cuando incluyen archivos adjuntos.
- Los turnos pagados se excluyen de los flujos de pago pendientes.
