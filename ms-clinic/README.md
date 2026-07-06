# MS-Clinic

Microservicio centralizado de clinicas, medicamentos, inventario, pagos y reportes administrativos del sistema Salud+.

## Responsabilidad

Este servicio administra:

- Clinicas y sedes.
- Relacion entre clinicas y administradores.
- Medicamentos.
- Inventario por clinica.
- Stock, vencimientos y bajo inventario.
- Pagos de turnos.
- Ingresos mensuales.
- Reportes Excel.
- Notificaciones de medicamentos vencidos.

## Puerto local

```text
https://localhost:7001/swagger
```

## Stack

- .NET 8
- ASP.NET Core
- Entity Framework Core
- SQL Server
- JWT Bearer Authentication
- FuzzySharp
- MailKit
- ClosedXML
- Swagger / OpenAPI

## Estructura

```text
ms-clinic/
  Api/             Controllers, middleware, helpers, extensions y Program.cs
  Application/     DTOs, interfaces, servicios y casos de uso
  Domain/          Entidades, enums y excepciones
  Infrastructure/  DbContext, repositorios, seeds, migraciones, jobs y servicios externos
```

## Endpoints principales

Base: `/api/v1`

| Ruta | Uso |
|---|---|
| `POST /clinics` | Crear clinica |
| `GET /clinics` | Listar clinicas |
| `GET /clinics/{id}` | Obtener clinica |
| `POST /medicines` | Crear medicamento |
| `GET /medicines` | Listar medicamentos |
| `GET /medicines/{id}` | Obtener medicamento |
| `GET /medicines/autocomplete-fuzzy` | Buscar medicamentos por coincidencia |
| `POST /clinic-medicines` | Crear inventario de medicamento por clinica |
| `GET /clinic-medicines/{clinicId}/medicines/{medicineId}/stock` | Consultar stock especifico |
| `DELETE /clinic-medicines/expired/{clinicId}` | Eliminar medicamentos vencidos |
| `POST /payments` | Registrar pago de turno |
| `GET /payments/monthly-income` | Consultar ingresos mensuales |

## Integracion con otros servicios

- `MS-User`: consulta datos de administradores y crea cuentas internas de servicio.
- `MS-Appointment`: consulta informacion de turnos y marca pagos cuando corresponde.
- `MS-History`: consulta auditoria y datos relacionados a beneficios del paciente.
- Frontend: consume clinicas, medicamentos, inventario, pagos y dashboard administrativo.

## Background jobs

- Control de medicamentos vencidos.
- Notificacion por email segun configuracion.
- Intervalos configurables desde `appsettings` o secretos locales.

## Configuracion

Los valores sensibles deben ir en `dotnet user-secrets`, variables de entorno o archivos locales ignorados:

- Connection string.
- Clave JWT.
- SMTP.
- URLs de microservicios externos.
- Credenciales de service accounts.

Ejemplo:

```powershell
cd ms-clinic\Api
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=SaludClinic;Trusted_Connection=True;TrustServerCertificate=True"
```

## Comandos

```powershell
dotnet restore .\ms-clinic\MS-Clinic.slnx
dotnet build .\ms-clinic\Api\Api.csproj
dotnet run --project .\ms-clinic\Api\Api.csproj
```

## Notas tecnicas

- Los pagos dependen de contratos con Appointment, User e History.
- La busqueda difusa de medicamentos esta pensada para mejorar la carga de inventario desde frontend.
- El inventario se modela por clinica, no como stock global.
