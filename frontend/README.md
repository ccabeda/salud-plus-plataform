# Frontend Salud+

Aplicacion web React para operar Salud+ desde los distintos roles del sistema: administrador, secretaria, profesional y paciente.

## Stack

- React
- Vite
- pnpm
- React Router manual desde `main.jsx`
- Servicios HTTP centralizados en `src/services`
- Hooks por dominio en `src/hooks`
- Componentes separados por rol en `src/components`

## Vistas principales

- `/inicio`: pagina publica de afiliacion, clinicas, ubicaciones y contacto.
- `/login`: autenticacion con JWT.
- `/todayPatientAssistance`: ruta publica para QR de asistencia diaria del paciente.
- `/admin`: dashboard administrativo.
- `/secretary`: gestion de pacientes, turnos y pagos.
- `/doctor`: agenda profesional, sesiones, metricas e historia medica.
- `/user`: panel del paciente, turnos y ejercicios.

## Funcionalidades

- Login con persistencia de token.
- Redireccion por rol.
- Alta y busqueda de usuarios.
- Escaneo de DNI desde camara o imagen.
- Creacion de turnos con disponibilidad real.
- Marcar asistencia de turnos.
- Pago de turnos desde secretaria.
- Registro de sesiones profesionales.
- Adjuntos en sesiones.
- Historia medica del paciente.
- Ejercicios gamificados.
- Dashboard mensual administrativo.
- Auditoria con filtros.
- Exportacion de datos a Excel.

## Configuracion

El frontend lee las URL de microservicios desde variables `VITE_*`.

Ejemplo:

```env
VITE_CLINIC_BASE_URL=https://localhost:7001
VITE_CLINIC_API_URL=https://localhost:7001/api/v1
VITE_USER_BASE_URL=https://localhost:7002
VITE_USER_API_URL=https://localhost:7002/api/v1
VITE_APPOINTMENT_BASE_URL=https://localhost:7003
VITE_HISTORY_BASE_URL=https://localhost:7004
VITE_APPOINTMENT_HISTORY_CLINIC_ID=1
```

La configuracion central esta en `src/config/apiConfig.js`.

## Comandos

Instalar dependencias:

```powershell
pnpm install
```

Ejecutar en desarrollo:

```powershell
pnpm run dev
```

Validar:

```powershell
pnpm run lint
pnpm run build
pnpm run test
```

## Estructura

```text
src/
  components/     Componentes reutilizables y por rol
  config/         URLs y configuracion del frontend
  hooks/          Logica de pantallas y flujos
  pages/          Paginas principales
  services/       Clientes HTTP y persistencia local
  utils/          Helpers de PDF, Excel, DNI y formato
```

## Notas tecnicas

- Las llamadas HTTP deben pasar por `src/services`.
- Las URLs nuevas deben agregarse en `apiConfig.js`, no quedar hardcodeadas en componentes.
- Los componentes pesados se cargan con imports dinamicos cuando aplica.
- Los errores de API se normalizan para mostrar mensajes entendibles al usuario.
