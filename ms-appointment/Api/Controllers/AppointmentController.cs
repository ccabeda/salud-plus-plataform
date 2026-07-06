using Application.DTOs;
using Application.Interfaces.IHandler;
using Application.UseCases.Appointments.Commands;
using Application.UseCases.Appointments.Queries;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace Api.Controllers
{
    [Route("api/v1/clinics/{clinicId:int}")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly ICreateAppointmentHandler _createAppointmentHandler;
        private readonly IMarkAppointmentAssistanceHandler _markAppointmentAssistanceHandler;
        private readonly IGetActiveAppointmentsByPatientHandler _getActiveAppointmentsByPatientHandler;
        private readonly IGetAppointmentsByPatientAndDisciplineHandler _getAppointmentsByPatientAndDisciplineHandler;
        private readonly IGetActiveAppointmentsByProfessionalHandler _getActiveAppointmentsByProfessionalHandler;
        private readonly IGetTodayAppointmentsByProfessionalHandler _getTodayAppointmentsByProfessionalHandler;
        private readonly IGetNextAppointmentByPatientHandler _getNextAppointmentByPatientHandler;
        private readonly IGetNextAppointmentsByListPatientsIdsHandler _getNextAppointmentsByListPatientsIdsHandler;
        private readonly IGetAllActiveAppointmentsByDisciplineHandler _getAllActiveAppointmentsByDisciplineHandler;
        private readonly IDeleteAppointmentHandler _deleteAppointmentHandler;
        private readonly IRescheduleAppointmentHandler _rescheduleAppointmentHandler;
        private readonly ICreateSpecialAppointmentHandler _createSpecialAppointmentHandler;
        private readonly IGetSpecialAppointmentsByProfessionalHandler _getSpecialAppointmentsByProfessionalHandler;
        private readonly IGetMonthlyProfessionalAppointmentsHandler _getMonthlyProfessionalAppointmentsHandler;
        private readonly IMarkTodayAppointmentsAsAssistedHandler _markTodayAppointmentsAsAssistedHandler;
        private readonly IGetMonthlyAppointmentAssistanceCountHandler _getMonthlyAppointmentAssistanceCountHandler;
        private readonly IGetAppointmentPaymentHandler _getAppointmentPaymentHandler;
        private readonly IMarkAppointmentPaidHandler _markAppointmentPaidHandler;
        public AppointmentController(
            ICreateAppointmentHandler createAppointmentHandler,
            IMarkAppointmentAssistanceHandler markAppointmentAssistanceHandler,
            IGetActiveAppointmentsByPatientHandler getActiveAppointmentsByPatientHandler,
            IGetAppointmentsByPatientAndDisciplineHandler getAppointmentsByPatientAndDisciplineHandler,
            IGetActiveAppointmentsByProfessionalHandler getActiveAppointmentsByProfessionalHandler,
            IGetTodayAppointmentsByProfessionalHandler getTodayAppointmentsByProfessionalHandler,
            IGetNextAppointmentByPatientHandler getNextAppointmentByPatientHandler,
            IGetAllActiveAppointmentsByDisciplineHandler getAllActiveAppointmentsByDisciplineHandler,
            IDeleteAppointmentHandler deleteAppointmentHandler,
            IRescheduleAppointmentHandler rescheduleAppointmentHandler,
            ICreateSpecialAppointmentHandler createSpecialAppointmentHandler,
            IGetSpecialAppointmentsByProfessionalHandler getSpecialAppointmentsByProfessionalHandler,
            IGetMonthlyProfessionalAppointmentsHandler getMonthlyProfessionalAppointmentsHandler,
            IMarkTodayAppointmentsAsAssistedHandler markTodayAppointmentsAsAssistedHandler,
            IGetNextAppointmentsByListPatientsIdsHandler getNextAppointmentsByListPatientsIdsHandler,
            IGetMonthlyAppointmentAssistanceCountHandler getMonthlyAppointmentAssistanceCountHandler,
            IGetAppointmentPaymentHandler getAppointmentPaymentHandler,
            IMarkAppointmentPaidHandler markAppointmentPaidHandler)
        {
            _createAppointmentHandler = createAppointmentHandler;
            _markAppointmentAssistanceHandler = markAppointmentAssistanceHandler;
            _getActiveAppointmentsByPatientHandler = getActiveAppointmentsByPatientHandler;
            _getAppointmentsByPatientAndDisciplineHandler = getAppointmentsByPatientAndDisciplineHandler;
            _getActiveAppointmentsByProfessionalHandler = getActiveAppointmentsByProfessionalHandler;
            _getNextAppointmentByPatientHandler = getNextAppointmentByPatientHandler;
            _getTodayAppointmentsByProfessionalHandler = getTodayAppointmentsByProfessionalHandler;
            _getAllActiveAppointmentsByDisciplineHandler = getAllActiveAppointmentsByDisciplineHandler;
            _deleteAppointmentHandler = deleteAppointmentHandler;
            _rescheduleAppointmentHandler = rescheduleAppointmentHandler;
            _createSpecialAppointmentHandler = createSpecialAppointmentHandler;
            _getSpecialAppointmentsByProfessionalHandler = getSpecialAppointmentsByProfessionalHandler;
            _getMonthlyProfessionalAppointmentsHandler = getMonthlyProfessionalAppointmentsHandler;
            _markTodayAppointmentsAsAssistedHandler = markTodayAppointmentsAsAssistedHandler;
            _getNextAppointmentsByListPatientsIdsHandler = getNextAppointmentsByListPatientsIdsHandler;
            _getMonthlyAppointmentAssistanceCountHandler = getMonthlyAppointmentAssistanceCountHandler;
            _getAppointmentPaymentHandler = getAppointmentPaymentHandler;
            _markAppointmentPaidHandler = markAppointmentPaidHandler;
        }

        #region Appointments

        [HttpPost("appointments")]
        [Authorize(Roles = "Admin,Secretary")]
        public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentDto request, CancellationToken ct = default)
        {
            var command = new CreateAppointmentCommand
            {
                PatientId = request.PatientId,
                ProfessionalId = request.ProfessionalId,
                StartAt = request.StartAt,
                EndAt = request.EndAt,
            };
            var appointmentId = await _createAppointmentHandler.CreateAppointmentAsync(command, ct);
            return Created(nameof(MarkAssistance), appointmentId);
        }

        [HttpPatch("appointments/{appointmentId}/assistance")]
        [Authorize(Roles = "Admin,Secretary,Professional")]
        public async Task<IActionResult> MarkAssistance(Guid appointmentId, CancellationToken ct)
        {
            await _markAppointmentAssistanceHandler.MarkAssistanceAsync(appointmentId, ct);
            return Ok();
        }

        [HttpDelete("appointments/{appointmentId}")]
        [Authorize(Roles = "Secretary")]
        public async Task<IActionResult> DeleteAppointment(Guid appointmentId, CancellationToken ct = default)
        {
            await _deleteAppointmentHandler.DeleteAppointmentAsync(appointmentId, ct);
            return NoContent();
        }

        [HttpPatch("appointments/{appointmentId}/reschedule")]
        [Authorize(Roles = "Secretary")]
        public async Task<IActionResult> RescheduleAppointment(Guid appointmentId, [FromBody] RescheduleAppointmentDto request, CancellationToken ct = default)
        {
            var command = new RescheduleAppointmentCommand
            {
                AppointmentId = appointmentId,
                StartAt = request.StartAt,
                EndAt = request.EndAt
            };

            await _rescheduleAppointmentHandler.RescheduleAsync(command, ct);
            return NoContent();
        }

        [HttpPost("appointments/special")]
        [Authorize(Roles = "Secretary,Professional")]
        public async Task<IActionResult> CreateSpecialAppointment([FromBody] CreateSpecialAppointmentDto request, CancellationToken ct = default)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized(new { message = "No se pudo identificar al usuario autenticado." });
            }

            var command = new CreateSpecialAppointmentCommand
            {
                ProfessionalId = request.ProfessionalId,
                StartAt = request.StartAt,
                EndAt = request.EndAt,
                Reason = request.Reason
            };
            var id = await _createSpecialAppointmentHandler.HandleAsync(command, userId, ct);
            return Created(string.Empty, id);
        }

        [HttpPatch("appointments/day-assistance")]
        [Authorize(Roles = "Patient,Secretary")]
        public async Task<IActionResult> MarkTodayAppointmentsAsAssisted(CancellationToken ct = default)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized(new { message = "No se pudo identificar al usuario autenticado." });
            }

            var response = await _markTodayAppointmentsAsAssistedHandler.HandleAsync(userId, ct);
            return Ok(new { message = response });
        }

        [HttpGet("appointments/{appointmentId}/payment")]
        [Authorize(Roles = "Admin,Secretary,ClinicService")]
        public async Task<IActionResult> GetAppointmentPaymentDetail(Guid appointmentId, CancellationToken ct = default)
        {
            var token = Request.Headers.Authorization.ToString();
            var result = await _getAppointmentPaymentHandler.HandleAsync(appointmentId, token, ct);
            return Ok(result);
        }

        [HttpPatch("appointments/{appointmentId}/payment")]
        [Authorize(Roles = "ClinicService")]
        public async Task<IActionResult> MarkAppointmentAsPaid(Guid appointmentId, [FromBody] MarkAppointmentPaidDto request, CancellationToken ct = default)
        {
            await _markAppointmentPaidHandler.MarkPaidAsync(appointmentId, request.PaidAt, ct);
            return NoContent();
        }

        [HttpGet("appointments/monthly-count")]
        [Authorize(Roles = "Admin,Secretary")]
        public async Task<IActionResult> GetMonthlyAppointmentAssistanceCount([FromQuery] int year, [FromQuery] int month, CancellationToken ct = default)
        {
            var result = await _getMonthlyAppointmentAssistanceCountHandler.HandleAsync(year, month, ct);
            return Ok(result);
        }

        #endregion

        #region Appointments by Patient

        [HttpGet("patients/{patientId}/appointments")]
        public async Task<IActionResult> GetActiveByPatientId(int patientId, CancellationToken ct = default)
        {
            var result = await _getActiveAppointmentsByPatientHandler.GetActiveByPatientIdAsync(patientId, ct);
            return Ok(result);
        }

        [HttpGet("patients/{patientId}/appointments/exists")]
        [Authorize(Roles = "Admin,Secretary,Professional,Patient")]
        public async Task<IActionResult> PatientHasAppointments(int patientId, CancellationToken ct = default)
        {
            var result = await _getActiveAppointmentsByPatientHandler.HasAnyByPatientIdAsync(patientId, ct);
            return Ok(new { hasAppointments = result });
        }

        [HttpGet("patients/{patientId}/appointments/next")]
        [Authorize(Roles = "Patient,Secretary,ClinicWorker")]
        public async Task<IActionResult> GetNextByPatientId(int patientId, CancellationToken ct = default)
        {
            var result = await _getNextAppointmentByPatientHandler.GetNextByPatientIdAsync(patientId, ct);
            return Ok(result);
        }

        [HttpGet("patients/{patientId}/appointments/discipline/{discipline}")]
        public async Task<IActionResult> GetByPatientIdAndDiscipline(int patientId, SessionEnums.Disciplines discipline, CancellationToken ct = default)
        {
            var appointments = await _getAppointmentsByPatientAndDisciplineHandler.GetAppointmentsAsync(patientId, discipline, ct);
            return Ok(appointments);
        }

        [HttpPost("patients/appointments/next")]
        [Authorize(Roles = "Secretary,ClinicWorker")]
        public async Task<IActionResult> GetNextByListPatientsIds(List<int> patientsIds, CancellationToken ct = default)
        {
            var result = await _getNextAppointmentsByListPatientsIdsHandler.HandleAsync(patientsIds, ct);
            return Ok(result);
        }

        #endregion

        #region Appointments by Professional

        [HttpGet("professionals/{professionalId}/appointments")]
        [Authorize(Roles = "Admin,Secretary,Professional")]
        public async Task<IActionResult> GetActiveByProfessionalId(int professionalId, CancellationToken ct = default)
        {
            var result = await _getActiveAppointmentsByProfessionalHandler.GetActiveByProfessionalIdAsync(professionalId, ct);
            return Ok(result);
        }

        [HttpGet("professionals/{professionalId}/appointments/exists")]
        [Authorize(Roles = "Admin,Secretary,Professional")]
        public async Task<IActionResult> ProfessionalHasAppointments(int professionalId, CancellationToken ct = default)
        {
            var result = await _getActiveAppointmentsByProfessionalHandler.HasAnyByProfessionalIdAsync(professionalId, ct);
            return Ok(new { hasAppointments = result });
        }

        [HttpGet("professionals/{professionalId}/appointments/today")]
        [Authorize(Roles = "Admin,Secretary,Professional")]
        public async Task<IActionResult> GetTodayByProfessionalId(int professionalId, CancellationToken ct = default)
        {
            var result = await _getTodayAppointmentsByProfessionalHandler.GetTodayByProfessionalIdAsync(professionalId, ct);
            return Ok(result);
        }

        [HttpGet("professionals/{professionalId}/appointments/monthly")]
        [Authorize(Roles = "Admin,Secretary,Professional")]
        public async Task<IActionResult> GetMonthlyAppointmentsByProfessionalId(int professionalId, [FromQuery] int year, [FromQuery] int month, CancellationToken ct = default)
        {
            var result = await _getMonthlyProfessionalAppointmentsHandler.HandleAsync(professionalId, year, month, ct);
            return Ok(result);
        }

        [HttpGet("professionals/{professionalId}/appointments/special")]
        [Authorize(Roles = "Admin,Secretary,Professional")]
        public async Task<IActionResult> GetSpecialAppointmentsByProfessionalId(int professionalId, CancellationToken ct = default)
        {
            var result = await _getSpecialAppointmentsByProfessionalHandler.HandleAsync(professionalId, ct);
            return Ok(result);
        }

        #endregion

        #region Appointments by Discipline

        [HttpGet("appointments/discipline/{discipline}")]
        [Authorize(Roles = "Admin,Secretary")]
        public async Task<IActionResult> GetAllActiveAppointmentsByDiscipline(DisciplinesEnums discipline, [FromQuery] GetActiveAppointmentsByDisciplineQuery query, CancellationToken ct = default)
        {
            var result = await _getAllActiveAppointmentsByDisciplineHandler.HandleAsync(discipline, query, ct);
            return Ok(result);
        }

        #endregion

        private bool TryGetCurrentUserId(out int userId)
        {
            var claimValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claimValue, out userId);
        }
    }
}
