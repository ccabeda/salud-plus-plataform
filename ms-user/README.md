# MS-User

Microservicio centralizado de identidad, usuarios, roles y datos base del sistema Salud+.

## Responsabilidad

Este servicio es la fuente principal para:

- Autenticacion con JWT.
- Registro de usuarios.
- Roles y permisos.
- Administradores, secretarias, pacientes y profesionales.
- Datos de paciente: puntos, nivel, seguro de salud y clinica.
- Datos de profesional: disciplina, especialidad, agenda asociada y clinica.
- Especialidades y disciplinas.
- Cuentas internas de servicio usadas por otros microservicios.

## Puerto local

```text
https://localhost:7002/swagger
```

## Stack

- .NET 8
- ASP.NET Core
- ASP.NET Identity
- Entity Framework Core
- SQL Server
- JWT Bearer Authentication
- Swagger / OpenAPI

## Estructura

```text
ms-user/
  API/             Controllers, middleware, extensions y Program.cs
  Application/     DTOs, interfaces, servicios y casos de uso
  Domain/          Entidades, enums, constantes y excepciones
  Infrastructure/  DbContext, repositorios, seeds, migraciones y servicios externos
```

## Endpoints principales

Base: `/api/v1`

| Ruta | Uso |
|---|---|
| `POST /auth/login` | Iniciar sesion y obtener JWT |
| `POST /auth/register` | Registrar usuario |
| `GET /users` | Listar usuarios |
| `GET /users/{id}` | Obtener usuario por ID |
| `PUT /users/{id}` | Actualizar usuario |
| `DELETE /users/{id}` | Eliminar usuario |
| `GET /users/me` | Obtener datos del usuario logueado |
| `PUT /users/me` | Actualizar datos propios |
| `DELETE /users/me` | Eliminar cuenta propia |
| `GET /users/me/patients` | Obtener paciente asociado al usuario logueado |
| `POST /users/admins` | Crear administrador |
| `POST /users/secretaries` | Crear secretaria |
| `POST /users/patients` | Crear paciente |
| `POST /users/professionals` | Crear profesional |
| `POST /patients/ids` | Obtener pacientes en lote |
| `POST /professionals/ids` | Obtener profesionales en lote |
| `PUT /patients/{id}/points` | Actualizar puntos de paciente |
| `GET /patients/{id}/points` | Consultar puntos de paciente |
| `GET /specialities` | Listar especialidades |
| `GET /disciplines` | Listar disciplinas |
| `POST /service-accounts` | Crear cuenta interna de servicio |

## Integracion con otros servicios

- `MS-Appointment` consulta pacientes y profesionales para turnos, agendas y sesiones.
- `MS-History` consulta pacientes y actualiza puntos al completar ejercicios.
- `MS-Clinic` crea cuentas internas de servicio al registrar clinicas.
- El frontend consume autenticacion, usuarios, pacientes, profesionales, especialidades y disciplinas.

## Configuracion

Los valores sensibles deben ir en `dotnet user-secrets`, variables de entorno o archivos locales ignorados:

- Connection string de SQL Server.
- Clave JWT.
- Emisor y audiencia JWT.
- Credenciales de email si aplica.
- Credenciales de service accounts de desarrollo.

Ejemplo:

```powershell
cd ms-user\API
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=SaludUser;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "Jwt:Key" "clave-local"
```

## Comandos

Restaurar y compilar:

```powershell
dotnet restore .\ms-user\MS-User.slnx
dotnet build .\ms-user\API\Api.csproj
```

Ejecutar:

```powershell
dotnet run --project .\ms-user\API\Api.csproj
```

## Notas tecnicas

- Las validaciones de negocio viven en Application/Domain, no en controllers.
- Los controllers solo adaptan HTTP a casos de uso.
- Las seeds se usan para datos base de desarrollo y cuentas necesarias.
- El servicio debe mantener compatibilidad con los contratos usados por los demas microservicios.
