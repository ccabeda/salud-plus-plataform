# Análisis de rutas frontend vs backend

## Problemas detectados

### 1. CRÍTICO — MS-Clinic: prefijo `/api/v1` vs `/api`

El frontend usa `apiConfig.clinicApiUrl = 'https://localhost:7001/api/v1'` y construye URLs con kebab-case plural (ej: `/clinics`, `/medicines`, `/clinic-medicines`, `/payments`).

La rama `main` de MS-Clinic usa `[Route("api/[controller]")]` que produce rutas PascalCase sin versionado:
| Frontend (roto) | Backend main (real) |
|---|---|
| `/api/v1/clinics` | `/api/Clinic` |
| `/api/v1/medicines` | `/api/Medicine` |
| `/api/v1/clinic-medicines` | `/api/ClinicMedicine` |
| `/api/v1/payments` | `/api/Payment` |
| `/api/v1/clinic-medicines/{clinicId}/medicines/{medicineId}/stock` | `/api/ClinicMedicine/{clinicId}/medicines/{medicineId}/stock` |
| `/api/v1/clinic-medicines/expired/{clinicId}` | `/api/ClinicMedicine/expired/{clinicId}` |
| `/api/v1/payments/monthly-income?...` | `/api/Payment/monthly-income?...` |

**Impacto**: Todas las funcionalidades del AdminDashboard que usan MS-Clinic están rotas (crear clínica, medicamentos, inventario, stock, pagos, ingresos mensuales).

**Cómo se rompió**: El commit `81f8781` alineó las rutas del frontend con la rama `Rocio2`/`multitenant-clinic` (que ya tiene `/api/v1/`), pero la rama `main` de MS-Clinic todavía usa `/api/`.

**Fix opción A** (recomendada): Hacer merge de `multitenant-clinic` (o `Rocio2`) a `main` en MS-Clinic — así el backend coincide con el frontend.

**Fix opción B**: Revertir el frontend a las rutas viejas:
```js
// apiConfig.js
clinicApiUrl: 'https://localhost:7001/api',  // sin /v1
```
Y actualizar todos los paths en `clinicService.js` a PascalCase singular:
- `'clinics'` → `'Clinic'`
- `'medicines'` → `'Medicine'`
- `'clinic-medicines'` → `'ClinicMedicine'`
- `'payments'` → `'Payment'`

Además, `useAdminDashboard.js` (líneas 137-138, 216, 376, 411, 449, 481, 509, 547) y `useClinicAffiliationHome.js` y `useSecretaryPayment.js` usan `clinicApiUrl` y paths en kebab-case.

---

### 2. POSIBLE — MS-Clinic: falta de autenticación en el frontend

Si se corre MS-Clinic desde la rama `multitenant-clinic`, todos los controllers tienen `[Authorize]`. El frontend actual NO envía token JWT a MS-Clinic (`fetchClinicApi` en `clinicService.js` no agrega `Authorization` header).

**Fix**: Agregar token a `fetchClinicApi` (similar a `getAppointmentAuthHeaders`):
```js
async function fetchClinicApi(path, options = {}) {
  const token = getAuthToken();
  const response = await fetch(`${apiConfig.clinicApiUrl}${path}`, {
    ...options,
    headers: {
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...options.headers,
    },
  });
  ...
}
```

---

### 3. Rutas que SÍ coinciden (verificadas correctas)

**MS-Appointment** (via `getAppointmentUrl()` → `https://localhost:7003/api/v1/clinics/{clinicId}`):
| Frontend | Backend |
|---|---|
| `GET /professionals/{id}/agenda` | `GET /api/v1/clinics/1/professionals/{id}/agenda` |
| `POST /appointments/special` | `POST /api/v1/clinics/1/appointments/special` |
| `GET /appointments/discipline/{discipline}` | `GET /api/v1/clinics/1/appointments/discipline/{discipline}` |
| `GET /professionals/{id}/appointments` | `GET /api/v1/clinics/1/professionals/{id}/appointments` |
| `GET /professionals/{id}/appointments/monthly` | `GET /api/v1/clinics/1/professionals/{id}/appointments/monthly` |
| `GET /professionals/{id}/appointments/today` | `GET /api/v1/clinics/1/professionals/{id}/appointments/today` |
| `GET /patients/{id}/appointments` | `GET /api/v1/clinics/1/patients/{id}/appointments` |
| `GET /patients/{id}/sessions` | `GET /api/v1/clinics/1/patients/{id}/sessions` |
| `GET /patients/{id}/sessions/{sid}/attached-files` | `GET /api/v1/clinics/1/patients/{id}/sessions/{sid}/attached-files` |
| `POST /appointments/{id}/sessions/{discipline}` | `POST /api/v1/clinics/1/appointments/{id}/sessions/{discipline}` |
| `PATCH /appointments/{id}/assistance` | `PATCH /api/v1/clinics/1/appointments/{id}/assistance` |
| `PATCH /appointments/day-assistance` | `PATCH /api/v1/clinics/1/appointments/day-assistance` |
| `DELETE /appointments/{id}` | `DELETE /api/v1/clinics/1/appointments/{id}` |
| `PATCH /appointments/{id}/reschedule` | `PATCH /api/v1/clinics/1/appointments/{id}/reschedule` |
| `GET /appointments/{id}/payment` | `GET /api/v1/clinics/1/appointments/{id}/payment` |
| `GET /appointments/monthly-count` | `GET /api/v1/clinics/1/appointments/monthly-count` |
| `POST /appointments` | `POST /api/v1/clinics/1/appointments` |

**MS-History** (via `getHistoryUrl()` → `https://localhost:7004/api/v1/clinics/{clinicId}`):
| Frontend | Backend |
|---|---|
| `GET /patients/{id}/medical-histories` | `GET /api/v1/clinics/1/patients/{id}/medical-histories` |
| `POST /medical-histories` | `POST /api/v1/clinics/1/medical-histories` |
| `GET /patients/{id}/medical-histories/pending-exercise` | `GET /api/v1/clinics/1/patients/{id}/medical-histories/pending-exercise` |
| `GET /patients/{id}/medical-histories/completed-exercises` | `GET /api/v1/clinics/1/patients/{id}/medical-histories/completed-exercises` |
| `PATCH /medical-histories/{id}/complete` | `PATCH /api/v1/clinics/1/medical-histories/{id}/complete` |
| `GET /medical-histories/abandonment-count` | `GET /api/v1/clinics/1/medical-histories/abandonment-count` |
| `GET /audit-logs/affiliations` | `GET /api/v1/clinics/1/audit-logs/affiliations` |

**MS-User** (via `apiConfig.userApiUrl` → `https://localhost:7002/api/v1`):
| Frontend | Backend |
|---|---|
| `POST /auth/login` | `POST /api/v1/auth/login` |
| `POST /auth/register` | `POST /api/v1/auth/register` |
| `POST /auth/forgot-password` | — debe existir en AuthController |
| `POST /auth/reset-password` | — debe existir en AuthController |
| `GET /users/me` | `GET /api/v1/users/me` |
| `DELETE /users/me` | `DELETE /api/v1/users/me` |
| `GET /users?role=Patient` | `GET /api/v1/users?role=Patient` |
| `GET /users/admins/{id}/GetPatients` | `GET /api/v1/users/admins/{id}/GetPatients` |
| `GET /patients/{id}` | `GET /api/v1/patients/{id}` |
| `GET /patients/user/{id}/points` | `GET /api/v1/patients/user/{id}/points` |
| `PATCH /patients/user/{id}/points` | `PATCH /api/v1/patients/user/{id}/points` |
| `GET /professionals/{id}` | `GET /api/v1/professionals/{id}` |
| `GET /professionals/ids?disciplineId=` | `GET /api/v1/professionals/ids?disciplineId=` |
| `GET /specialities` | `GET /api/v1/specialities` |
| `GET /disciplines` | `GET /api/v1/disciplines` |

---

## Resumen

| Microservicio | Estado | Acción requerida |
|---|---|---|
| MS-Appointment | ✅ Correcto | Ninguna |
| MS-History | ✅ Correcto | Ninguna |
| MS-User | ✅ Correcto | Ninguna (verificar que ForgotPassword/ResetPassword endpoints existan) |
| MS-Clinic | ❌ Roto | Mergear `multitenant-clinic` a `main` O revertir frontend a `/api/` con PascalCase |
