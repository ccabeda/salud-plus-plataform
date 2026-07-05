# MS-History
<img width="157" height="133" alt="image" src="https://github.com/user-attachments/assets/7ab9e6a9-6deb-4405-b57c-7bb347e18381" />

Microservicio de historias clinicas, ejercicios, auditoria y reportes PDF del sistema Salud+.

## Stack

.NET 8 + EF Core + SQL Server + QuestPDF + JWT Bearer

## Que maneja

- **Historias clinicas**: Registro de historiales medicos por paciente, con seguimiento de ejercicios asignados, completados y abandonados
- **Ejercicios**: CRUD de ejercicios clasificados por categoria (disciplina). Asignacion automatica via background job
- **Audio**: Almacenamiento de grabaciones de audio asociadas a historiales
- **Auditoria**: Logs de auditoria con soporte para creacion individual y bulk. Consultas paginadas y por paciente. Reporte de afiliaciones mensuales
- **Reportes PDF**: Generacion de PDFs de historial individual, historia completa del paciente y metricas generales usando QuestPDF
- **Background jobs**: Asignacion automatica de ejercicios a pacientes segun su proximo turno y disciplina

## Estructura de carpetas

```
MS-History/
├── Api/                          # Presentacion
│   ├── Controllers/              # MedicalHistories, Exercise, AuditLogs
│   ├── HostedServices/           # AssignExerciseBackgroundJob
│   ├── Middlewares/              # ExceptionMiddleware
│   └── Program.cs
├── Application/                  # Casos de uso
│   ├── DTOs/                     # Request/Response objects
│   ├── Interfaces/               # Handlers, Repositories, Services
│   └── UseCases/
│       ├── _MedicalHistories/    # CRUD + CompleteExercise + PendingExercise + CompletedExercises
│       ├── _Exercises/           # CRUD ejercicios
│       └── _AuditLogs/           # Create (individual + bulk), Get (por ID, paciente, paginado, afiliaciones)
├── Domain/                       # Entidades
│   └── Entities/                 # MedicalHistory, Exercise, ExerciseContent, AuditLog
└── Infrastructure/               # Persistencia y servicios
    ├── Persistence/              # DbContext, DbInitializer
    ├── Repositories/             # MedicalHistory, Exercise, AuditLog + UnitOfWork
    └── Services/                 # PatientService (HTTP a MS-User), PdfReportService (QuestPDF)
```

## Endpoints principales

Base: `/api/v1/clinics/{clinicId}`

| Ruta | Descripcion |
|---|---|
| `POST /medical-histories` | Crear historial |
| `GET /medical-histories` | Listar historiales |
| `GET /medical-histories/{id}` | Historial por ID |
| `PUT /medical-histories/{id}` | Actualizar |
| `DELETE /medical-histories/{id}` | Eliminar |
| `PATCH /medical-histories/{id}/complete` | Completar ejercicio |
| `GET /patients/{patientId}/medical-histories/pending-exercise` | Ejercicio pendiente |
| `GET /patients/{patientId}/medical-histories/completed-exercises` | Ejercicios completados |
| `GET /medical-histories/{id}/download` | PDF de historial |
| `GET /patients/{patientId}/download` | PDF historia completa |
| `POST /exercises` | Crear ejercicio |
| `GET /exercises` | Listar ejercicios |
| `POST /audit-logs` | Crear log |
| `POST /audit-logs/bulk` | Crear multiples logs |
| `GET /audit-logs` | Listar logs (paginado) |
| `GET /audit-logs/affiliations` | Afiliaciones mensuales |

## Interaccion con otros microservicios

- **MS-User**: Consulta datos de pacientes via PatientService (HTTP)
- **MS-Appointment**: Obtiene informacion de proximos turnos para asignacion de ejercicios
- **MS-Clinic**: Consultada por PaymentController para obtener datos de auditoria y calcular nivel del paciente

## Seed data

31 ejercicios precargados en 4 disciplinas: Psicologia (7), Fonoaudiologia (9), Kinesiologia (8), Terapia Ocupacional (7).


```tex
⢀⡴⠑⡄⠀⠀⠀⠀⠀⠀⠀⣀⣀⣤⣤⣤⣀⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀ 
⠸⡇⠀⠿⡀⠀⠀⠀⣀⡴⢿⣿⣿⣿⣿⣿⣿⣿⣷⣦⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀ 
⠀⠀⠀⠀⠑⢄⣠⠾⠁⣀⣄⡈⠙⣿⣿⣿⣿⣿⣿⣿⣿⣆⠀⠀⠀⠀⠀⠀⠀⠀ 
⠀⠀⠀⠀⢀⡀⠁⠀⠀⠈⠙⠛⠂⠈⣿⣿⣿⣿⣿⠿⡿⢿⣆⠀⠀⠀⠀⠀⠀⠀ 
⠀⠀⠀⢀⡾⣁⣀⠀⠴⠂⠙⣗⡀⠀⢻⣿⣿⠭⢤⣴⣦⣤⣹⠀⠀⠀⢀⢴⣶⣆ 
⠀⠀⢀⣾⣿⣿⣿⣷⣮⣽⣾⣿⣥⣴⣿⣿⡿⢂⠔⢚⡿⢿⣿⣦⣴⣾⠁⠸⣼⡿ 
⠀⢀⡞⠁⠙⠻⠿⠟⠉⠀⠛⢹⣿⣿⣿⣿⣿⣌⢤⣼⣿⣾⣿⡟⠉⠀⠀⠀⠀⠀ 
⠀⣾⣷⣶⠇⠀⠀⣤⣄⣀⡀⠈⠻⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡇⠀⠀⠀⠀⠀⠀ 
⠀⠉⠈⠉⠀⠀⢦⡈⢻⣿⣿⣿⣶⣶⣶⣶⣤⣽⡹⣿⣿⣿⣿⡇⠀⠀⠀⠀⠀⠀ 
⠀⠀⠀⠀⠀⠀⠀⠉⠲⣽⡻⢿⣿⣿⣿⣿⣿⣿⣷⣜⣿⣿⣿⡇⠀⠀⠀⠀⠀⠀ 
⠀⠀⠀⠀⠀⠀⠀⠀⢸⣿⣿⣷⣶⣮⣭⣽⣿⣿⣿⣿⣿⣿⣿⠀⠀⠀⠀⠀⠀⠀ 
⠀⠀⠀⠀⠀⠀⣀⣀⣈⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⠇⠀⠀⠀⠀⠀⠀⠀ 
⠀⠀⠀⠀⠀⠀⢿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⠃⠀⠀⠀⠀⠀⠀⠀⠀ 
⠀⠀⠀⠀⠀⠀⠀⠹⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡿⠟⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀ 
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠉⠛⠻⠿⠿⠿⠿⠛⠉
```


## Estado
Todos los endpoints listados se encuentran **implementados y listos para usar**.
