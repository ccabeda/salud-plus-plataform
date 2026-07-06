# MS-History

Microservicio de historia medica, auditoria, ejercicios gamificados y reportes clinicos del sistema Salud+.

## Responsabilidad

Este servicio administra:

- Historias medicas de pacientes.
- Notas clinicas.
- Ejercicios asignados y completados.
- Contenido configurable de ejercicios.
- Auditoria de acciones relevantes.
- Reportes PDF.
- Conteos mensuales de afiliaciones y abandonos.
- Asignacion automatica de ejercicios segun turnos y disciplina.

## Puerto local

```text
https://localhost:7004/swagger
```

## Stack

- .NET 8
- ASP.NET Core
- Entity Framework Core
- SQL Server
- JWT Bearer Authentication
- QuestPDF
- Swagger / OpenAPI

## Estructura

```text
ms-history/
  Api/             Controllers, hosted services, middleware, extensions y Program.cs
  Application/     DTOs, interfaces, servicios y casos de uso
  Domain/          Entidades, enums y excepciones
  Infrastructure/  DbContext, repositorios, seeds, migraciones y servicios externos
```

## Endpoints principales

Base: `/api/v1/clinics/{clinicId}`

| Ruta | Uso |
|---|---|
| `POST /medical-histories` | Crear historia medica |
| `GET /medical-histories` | Listar historias medicas |
| `GET /medical-histories/{id}` | Obtener historia medica |
| `PUT /medical-histories/{id}` | Actualizar historia medica |
| `DELETE /medical-histories/{id}` | Eliminar historia medica |
| `PATCH /medical-histories/{id}/complete` | Completar ejercicio asignado |
| `GET /patients/{patientId}/medical-histories` | Historia medica por paciente |
| `GET /patients/{patientId}/medical-histories/pending-exercise` | Ejercicio pendiente |
| `GET /patients/{patientId}/medical-histories/completed-exercises` | Ejercicios completados |
| `GET /medical-histories/{id}/download` | Descargar PDF de una historia |
| `GET /patients/{patientId}/download` | Descargar PDF completo del paciente |
| `GET /exercises` | Listar ejercicios |
| `POST /exercises` | Crear ejercicio |
| `GET /audit-logs` | Listar auditorias |
| `GET /audit-logs/paged` | Listar auditorias paginadas |
| `POST /audit-logs` | Crear auditoria |
| `POST /audit-logs/bulk` | Crear auditorias en lote |
| `GET /audit-logs/affiliations` | Afiliaciones del mes |
| `GET /medical-histories/abandonment-count` | Abandonos del mes |

## Integracion con otros servicios

- `MS-User`: consulta pacientes y actualiza puntos al completar ejercicios.
- `MS-Appointment`: consulta turnos para asignar ejercicios por disciplina.
- `MS-Clinic`: consume auditorias e indicadores historicos.
- Frontend: consume historia medica, ejercicios, auditorias y reportes.

## Background jobs

- Asignacion automatica de ejercicios pendientes a pacientes.
- El job consulta turnos proximos, determina disciplina y crea una historia medica asociada al ejercicio.
- Usa service account para comunicarse con otros microservicios.

## Seed data

Incluye ejercicios base para:

- Psicologia.
- Fonoaudiologia.
- Kinesiologia.
- Terapia ocupacional.

Algunos ejercicios tienen configuracion JSON asociada en `ExerciseContent` para frases, palabras, objetos o consignas variables.

## Configuracion

Los valores sensibles deben ir en `dotnet user-secrets`, variables de entorno o archivos locales ignorados:

- Connection string.
- Clave JWT.
- URLs de microservicios externos.
- Credenciales de service accounts.

Ejemplo:

```powershell
cd ms-history\Api
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=SaludHistory;Trusted_Connection=True;TrustServerCertificate=True"
```

## Comandos

```powershell
dotnet restore .\ms-history\MS-History.slnx
dotnet build .\ms-history\Api\Api.csproj
dotnet run --project .\ms-history\Api\Api.csproj
```

## Notas tecnicas

- El `clinicId` viaja en la ruta para separar datos por clinica.
- La historia medica tambien se usa como base para ejercicios de gamificacion.
- Completar ejercicios impacta en puntos del paciente mediante `MS-User`.
- La consistencia entre History y User se maneja con llamadas HTTP y reintentos, no con transacciones distribuidas.
