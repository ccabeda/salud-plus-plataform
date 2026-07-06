# Salud+ Platform

Plataforma de gestion clinica construida con frontend web y microservicios .NET. El sistema cubre el flujo operativo de una clinica: afiliacion, usuarios, turnos, agendas, sesiones, historia medica, pagos, inventario, auditoria y ejercicios de seguimiento para pacientes.

El proyecto nacio como trabajo academico en equipo y fue migrado a este monorepo para facilitar mantenimiento, demostracion local y evolucion tecnica.

## Arquitectura

```text
salud-plus-plataform/
  frontend/         Aplicacion web React + Vite
  ms-user/          Identidad, usuarios, roles, pacientes y profesionales
  ms-clinic/        Clinicas, inventario, medicamentos, pagos y reportes
  ms-appointment/   Turnos, agendas, asistencia, sesiones y metricas
  ms-history/       Historia medica, auditorias y ejercicios gamificados
```

## Servicios

| Proyecto | Puerto local | Documentacion |
|---|---:|---|
| Frontend | `http://localhost:5173` | [frontend/README.md](frontend/README.md) |
| MS-Clinic | `https://localhost:7001/swagger` | [ms-clinic/README.md](ms-clinic/README.md) |
| MS-User | `https://localhost:7002/swagger` | [ms-user/README.md](ms-user/README.md) |
| MS-Appointment | `https://localhost:7003/swagger` | [ms-appointment/README.md](ms-appointment/README.md) |
| MS-History | `https://localhost:7004/swagger` | [ms-history/README.md](ms-history/README.md) |

## Modelo de distribucion

- `MS-User` y `MS-Clinic` son servicios centralizados. Mantienen informacion comun de identidad, roles, clinicas, inventario y pagos.
- `MS-Appointment` y `MS-History` estan preparados para trabajar por clinica mediante `clinicId`, lo que permite llevarlos a un esquema descentralizado o por shard si el volumen crece.

## Funcionalidades principales

- Autenticacion JWT con roles: administrador, secretaria, profesional y paciente.
- Separacion de datos por clinica.
- Afiliacion de pacientes y alta desde secretaria, incluyendo escaneo de DNI.
- Gestion de turnos con disponibilidad real del profesional.
- Asistencia diaria por QR para pacientes.
- Registro de sesiones clinicas por disciplina.
- Metricas medicas, adjuntos y alertas de empeoramiento.
- Historia medica del paciente y notas clinicas.
- Ejercicios gamificados por disciplina.
- Pagos de turnos, inventario y medicamentos.
- Auditoria filtrable por accion, entidad, usuario y fecha.
- Dashboard mensual administrativo y exportacion a Excel.
- Cuentas internas de servicio para comunicacion entre microservicios.

## Stack

- React
- Vite
- .NET 8
- ASP.NET Core
- ASP.NET Identity
- JWT Bearer Authentication
- Entity Framework Core
- SQL Server
- Swagger / OpenAPI
- Background services
- Arquitectura por capas
- CQRS por casos de uso

## Ejecucion local

Requisitos:

- .NET 8 SDK
- SQL Server
- Node.js
- pnpm

Frontend:

```powershell
cd frontend
pnpm install
pnpm run dev
```

Backends:

```powershell
dotnet run --project .\ms-clinic\Api\Api.csproj
dotnet run --project .\ms-user\API\Api.csproj
dotnet run --project .\ms-appointment\Api\Api.csproj
dotnet run --project .\ms-history\Api\Api.csproj
```

## Validacion

Frontend:

```powershell
cd frontend
pnpm run lint
pnpm run build
pnpm run test
```

Backends:

```powershell
dotnet build .\ms-clinic\Api\Api.csproj
dotnet build .\ms-user\API\Api.csproj
dotnet build .\ms-appointment\Api\Api.csproj
dotnet build .\ms-history\Api\Api.csproj
```

## Configuracion

Los secretos no deben versionarse. Las connection strings, claves JWT, credenciales SMTP y usuarios internos de servicio deben configurarse mediante `dotnet user-secrets`, variables de entorno o archivos locales ignorados.

Cada README interno describe las variables y dependencias principales de su servicio.

## Estado

Proyecto academico finalizado y continuado como version individual para limpieza, documentacion, mejoras de arquitectura y portfolio tecnico.
