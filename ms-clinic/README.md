# MS-Clinic
<img width="157" height="133" alt="image" src="https://github.com/user-attachments/assets/7ab9e6a9-6deb-4405-b57c-7bb347e18381" />

Microservicio de gestion de clinicas, medicamentos, inventario y pagos del sistema Salud+.

## Stack

.NET 8 + EF Core + SQL Server + FuzzySharp + MailKit + ClosedXML + JWT Bearer

## Que maneja

- **Clinicas**: Registro y consulta de clinicas. Al crear una clinica, crea automaticamente las service accounts en MS-User
- **Medicamentos**: CRUD de medicamentos con busqueda difusa (FuzzySharp) para autocompletado
- **Inventario**: Stock de medicamentos por clinica con fecha de vencimiento. Control de medicamentos vencidos
- **Pagos**: Registro de pagos de turnos, consulta a MS-Appointment y MS-History para calcular montos y descuentos. Reporte de ingresos mensuales
- **Notificaciones**: Background job semanal que notifica por email sobre medicamentos vencidos
- **Reportes Excel**: Generacion de reportes de pagos e ingresos usando ClosedXML

## Estructura de carpetas

```
MS-Clinic/
├── Api/                          # Presentacion
│   ├── Controllers/              # Clinic, Medicine, ClinicMedicine, Payment
│   ├── Helpers/                  # ClinicIdHelper
│   └── Program.cs
├── Application/                  # Casos de uso
│   ├── DTOs/                     # Request/Response objects
│   ├── Interfaces/               # IRepositories, IHandlers, IServices (Email, Excel, Microservices)
│   └── UseCases/
│       ├── Clinics/              # Create, GetAll, GetById
│       ├── Medicines/            # Create, GetAll, GetById, SearchFuzzy
│       ├── ClinicsMedicines/     # Create, GetStock, Delete, DeleteExpired, Notifications
│       └── Payments/             # CreatePayment, GetMonthlyIncome
├── Domain/                       # Entidades
│   ├── Entities/                 # Clinic, Medicine, ClinicMedicine, Payment
│   └── Enums/                    # MedicineUnit
└── Infrastructure/               # Persistencia y servicios
    ├── BackgroundJobs/           # ExpiredMedicineBackground
    ├── Persistence/              # DbContext, Configurations, Migrations, DataSeeder
    ├── Repositories/             # Clinic, Medicine, ClinicMedicine, Payment + UnitOfWork
    └── Services/
        ├── Email/                # EmailService (MailKit)
        ├── Excel/                # ExcelReportService (ClosedXML)
        └── Microservices/        # MicroserviceUser, MicroserviceAppointment, MicroserviceHistory
```

## Endpoints principales

Base: `/api/v1`

| Ruta | Descripcion |
|---|---|
| `POST /Clinic` | Crear clinica (crea service accounts en MS-User) |
| `GET /Clinic` | Listar clinicas |
| `GET /Clinic/{id}` | Clinica por ID |
| `POST /Medicine` | Crear medicamento |
| `GET /Medicine` | Listar medicamentos |
| `GET /Medicine/{id}` | Medicamento por ID |
| `GET /Medicine/autocomplete-fuzzy?query=` | Busqueda difusa |
| `POST /ClinicMedicine` | Asociar medicamento a clinica |
| `GET /ClinicMedicine/{clinicId}/medicines/{medicineId}/stock` | Consultar stock |
| `DELETE /ClinicMedicine/expired/{clinicId}` | Eliminar vencidos |
| `POST /Payment` | Crear pago |
| `GET /Payment/monthly-income` | Ingresos mensuales |

## Interaccion con otros microservicios

- **MS-User**: Crea ClinicWorker accounts al registrar una nueva clinica. Consulta datos de usuarios
- **MS-Appointment**: Obtiene detalle del turno para calcular montos de pago
- **MS-History**: Consulta audit logs del paciente para determinar nivel/fidelidad y descuentos
