# Sprint 3 — Plan de trabajo

Organizado por dificultad ascendente (⭐ más fácil, ⭐⭐⭐⭐⭐ más difícil).

---

## ⭐ 1. Paciente — Escáner QR
**Solo frontend**

Botón para abrir cámara, escanear QR con `BrowserQRCodeReader` de `@zxing/browser`, leer URL del QR y redirigir con `window.location.href = url`.

- [x] Componente `QrScanner.jsx` + `QrScanner.css`
- [x] Ícono en sidebar del paciente (`bi-qr-code-scan`)
- Sin backend necesario

---

## ⭐ 2. Paciente — Ver ejercicios completados
**Frontend + endpoint dedicado**

Endpoint `GET /MedicalHistories/Patient/{patientId}/completed-exercises?page=&pageSize=` devuelve `{ items, totalCount }`. Se usa en `exerciseService.js` con `fetchCompletedExercises(patientId, token, { page, pageSize })`. Paginación de a 10, con botones Anterior/Siguiente.

- [x] Service `fetchCompletedExercises` en `exerciseService.js` (usando endpoint `/completed-exercises`)
- [x] Sección "Ejercicios completados" en `PatientExercisePanel.jsx` con `CompletedSection`
- [x] Paginación: estado `completedPage`, `completedTotalPages` en `usePatientExercises.js`
- [x] Botones "Anterior / Siguiente" + "Página X"
- Sin backend nuevo

---

## ⭐ 3. Login — Olvidé mi contraseña
**Frontend ya implementado**

`ForgotPasswordPage.jsx` + `ResetPasswordPage.jsx` + `authService.js` listos. Si MS-User ya tiene `POST /auth/forgot-password` y `POST /auth/reset-password` funcionando, no hay nada que hacer. Si no, toca implementar en backend.

- [ ] Verificar si MS-User tiene los endpoints implementados
- [ ] Probar flujo completo

---

## ⭐⭐⭐ 4. Admin — Dashboard info del mes
**Backend mixto** — 5 cards de KPIs mensuales

| KPI | MS | Endpoint | Estado |
|-----|----|----------|--------|
| Pacientes activos de la clínica | MS-User | `GET /users?role=Patient&pageSize=1&clinicId=` | ✅ Existe (verificar filtro clinicId) |
| Afiliaciones del mes | MS-History | `GET /AuditLogs/clinic/{clinicId}/affiliations` | ✅ Existe |
| Abandonos del mes | MS-History/Auditoría | AuditLogs con filtro de abandonos | ❓ Por confirmar endpoint |
| Turnos vs asistencias | MS-Appointment | Agregar asistencias del mes | ❓ Endpoint parcial |
| Ingresos monetarios | MS-Clinic | Endpoint de pagos/ingresos | ❌ No existe |

- [ ] Crear `services/adminService.js`
- [ ] Crear hook `useAdminDashboardMetrics.js`
- [ ] Crear componente `AdminDashboardMetrics.jsx`

---

## ⭐⭐⭐⭐ 5. Doctor — Atender paciente
**Frontend complejo + endpoints existentes**

Viene desde la vista de turnos diarios (DoctorAgendaDay → SessionForm).

### 5a. Gráfica de métricas (líneas con puntos)
`PatientMetricsView.jsx` ya tiene Recharts. Agregar `LineChart` de `GeneralEvolution`:
- Eje Y: -1 (Worsens), 0 (Stable), 1 (Improves)
- Puntos clickeables → popup con datos de esa sesión
- Botón "Ver archivos adjuntos" en el popup

### 5b. Archivos adjuntos
Endpoint `GET /Patient/{patientId}/Appointments/Sessions/{sessionId}/AttachedFiles` ya existe. `SessionDetailsContent.jsx` ya sabe renderizarlos. Conectar desde el popup de métrica.

### 5c. Ejercicios de gamificación
`GET /MedicalHistories/Patient/{patientId}` ya existe. Filtrar por `exerciseId != null` y disciplina para mostrar ejercicios hechos en historia médica.

- [ ] Agregar `LineChart` de evolución en PatientMetricsView
- [ ] Modal de detalle de punto clickeado
- [ ] Botón "Ver archivos adjuntos" → SessionDetailsContent
- [ ] Sección de ejercicios completados en PatientMedicalHistoryView

---

## ⭐⭐⭐⭐⭐ 6. Secretaría — Vista de pago
**Backend intensivo + frontend nuevo**

### Flujo
1. Filtro "Filtrar para pagar" en `AppointmentsByDiscipline`
   - Input de paciente + fecha actual automática
   - Llama a `GET /Appointments/discipline/{discipline}/active?year=&month=&patientId=`
   - Retorna turnos del paciente del mes (filtrados a hoy)
2. Botón "Pagar" en cada turno → modal/vista de detalle de pago
3. MS-Appointment debe retornar detalle de pago:
   - Datos del appointment, precio de especialidad, nivel del paciente, `isFree` (bool), `discount` (int)
   - ❌ **Endpoint nuevo**: `GET /Appointments/{id}/payment-detail`
4. Cálculo de precio:
   - `isFree = true` → turno gratis, se registra en MS-Clinic igual
   - `isFree = false`:
     - Bronze → descuento 0%
     - Silver → descuento 5%
     - Gold → descuento 10%
     - Platinum → descuento 15%
   - `PaydAmmount = AppointmentAmmount * (100 - Discount) / 100`
5. POST pago a MS-Clinic:
   - **❌ Endpoint nuevo**: `POST /Payments`
   - Payload: `patientId, professionalId, AppointmentId, AppointmentAmmount, PaydAmmount, CreatedAt, Discount, PatientLevel`

### Tareas
- [ ] MS-Appointment: Endpoint detalle de pago
- [ ] MS-Clinic: Endpoint POST Payment
- [ ] Frontend: `services/paymentService.js`
- [ ] Frontend: Hook `usePayment.js`
- [ ] Frontend: Componente `PaymentDetailModal.jsx`
- [ ] Frontend: Filtro "Filtrar para pagar" en AppointmentsByDiscipline
