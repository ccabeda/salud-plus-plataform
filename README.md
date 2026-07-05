# Salud+

Plataforma de gestion clinica desarrollada como proyecto academico con arquitectura de microservicios y frontend web.

## Resumen

Salud+ centraliza la gestion operativa de una clinica: usuarios, pacientes, profesionales, turnos, agendas, sesiones medicas, historia clinica, pagos, inventario, auditoria y ejercicios de seguimiento para pacientes.

El proyecto fue migrado a este monorepo para facilitar su mantenimiento individual y su presentacion como portfolio tecnico.

## Arquitectura

```text
salud-plus-plataform/
  frontend/         Aplicacion web React
  ms-user/          Identidad, usuarios, roles, pacientes y profesionales
  ms-clinic/        Clinicas, inventario, medicamentos, pagos y reportes
  ms-appointment/   Turnos, agendas, asistencia, sesiones y metricas clinicas
  ms-history/       Historia medica, auditorias y ejercicios gamificados
```

## Microservicios

### MS-User

Servicio centralizado de identidad y datos base.

Responsabilidades principales:

- Login con JWT
- Gestion de roles y permisos
- Usuarios administradores, secretarias, pacientes y profesionales
- Datos de pacientes: puntos, nivel, seguro de salud
- Datos de profesionales: especialidad, disciplina y clinica
- Cuentas internas de servicio para comunicacion entre microservicios

### MS-Clinic

Servicio centralizado de gestion clinica administrativa.

Responsabilidades principales:

- Clinicas y sedes
- Medicamentos
- Inventario por clinica
- Pagos de turnos
- Ingresos mensuales
- Reportes de stock, vencimientos y bajo inventario

### MS-Appointment

Servicio operativo de turnos y atencion.

Responsabilidades principales:

- Creacion y administracion de turnos
- Agendas profesionales
- Asistencia de pacientes
- Bloqueos de horarios profesionales
- Sesiones medicas por disciplina
- Metricas clinicas
- Alertas de empeoramiento
- Estado de pago de turnos

### MS-History

Servicio de historia clinica, auditoria y ejercicios.

Responsabilidades principales:

- Historia medica del paciente
- Notas clinicas
- Auditorias del sistema
- Ejercicios de gamificacion
- Ejercicios completados por paciente
- Asignacion automatica de ejercicios segun turnos y disciplina
- Conteos mensuales de afiliaciones y abandonos

## Frontend

Aplicacion React para los distintos roles del sistema.

Vistas principales:

- Inicio publico y solicitud de afiliacion
- Login con JWT
- Dashboard de administracion
- Dashboard de secretaria
- Dashboard profesional
- Dashboard paciente
- Escaneo de DNI desde camara
- Gestion de turnos
- Pagos
- Auditorias
- Historia medica
- Ejercicios de pacientes

## Stack tecnico

- React
- Vite
- .NET 8
- ASP.NET Core
- ASP.NET Identity
- JWT Bearer Authentication
- Entity Framework Core
- SQL Server
- Swagger / OpenAPI
- Arquitectura por capas
- CQRS por casos de uso
- Background jobs con `BackgroundService`

## Funcionalidades destacadas

- Autenticacion con JWT y roles
- Separacion por clinica mediante `clinicId`
- Microservicios centralizados y descentralizados
- Gestion de turnos con disponibilidad real del profesional
- Registro de sesiones clinicas por disciplina
- Adjuntos en sesiones
- Alertas de empeoramiento clinico
- Escaneo de DNI con camara y PDF417
- Auditoria filtrable por accion, entidad, usuario y fecha
- Dashboard mensual administrativo
- Exportacion de datos a Excel
- Gamificacion con ejercicios por disciplina
- Cuentas internas de servicio para comunicacion entre microservicios

## Nota de configuracion

Los archivos de configuracion locales (`appsettings.json`, `appsettings.Development.json`, `.env`) estan ignorados para evitar publicar cadenas de conexion, secretos JWT o credenciales. Para ejecutar el sistema localmente se deben crear esos archivos en cada microservicio con las connection strings y claves correspondientes.

## Estado

Proyecto academico finalizado y continuado como version individual para evolucion tecnica y portfolio.
