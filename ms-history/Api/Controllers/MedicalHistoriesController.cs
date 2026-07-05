using Application.DTOs;
using Application.Interfaces.Handlers._IMedicalHistories;
using Application.Interfaces.Services;
using Application.UseCases._MedicalHistories.Commands;
using Application.UseCases._MedicalHistories.Handlers;
using Application.UseCases._MedicalHistories.Queries;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/clinics/1")]
    [Authorize(Roles = "Admin,Professional,Patient")]
    public class MedicalHistoriesController : ControllerBase
    {
        private readonly ICreateMedicalHistoryCommandHandler _createHandler;
        private readonly IDeleteMedicalHistoryCommandHandler _deleteMeditalHistoryHandler;
        private readonly IGetAllMedicalHistoryQueryHandler _getAllMedicalHistory;
        private readonly IGetMedicalHistoryByIdQueryHandler _getByIdHandler;
        private readonly IGetMedicalHistoryByPatientIdQueryHandler _getPatientIdHandler;
        private readonly IUpdateMedicalHistoryCommandHandler _updateMedicalHistory;
        private readonly ICompleteMedicalHistoryExerciseCommandHandler _completeExerciseHandler;
        private readonly IGetPendingExerciseByPatientIdQueryHandler _getPendingExerciseHandler;
        private readonly IGetCompletedExercisesByPatientIdQueryHandler _getCompletedExercisesHandler;
        private readonly IGetAbandonmentCountByMonthQueryHandler _getAbandonmentCountHandler;
        private readonly IPdfReportService _pdfReportService;
        private readonly IPatientService _patientService;
        
        public MedicalHistoriesController(
            ICreateMedicalHistoryCommandHandler createHandler,
            IDeleteMedicalHistoryCommandHandler deleteMeditalHistoryHandler,
            IGetAllMedicalHistoryQueryHandler getAllMedicalHistory,
            IGetMedicalHistoryByIdQueryHandler getByIdHandler,
            IGetMedicalHistoryByPatientIdQueryHandler getPatientByIdHandler,
            IUpdateMedicalHistoryCommandHandler updateMedicalHistory,
            ICompleteMedicalHistoryExerciseCommandHandler completeExerciseHandler,
            IGetPendingExerciseByPatientIdQueryHandler getPendingExerciseHandler,
            IGetCompletedExercisesByPatientIdQueryHandler getCompletedExercisesHandler,
            IGetAbandonmentCountByMonthQueryHandler getAbandonmentCountHandler,
            IPdfReportService pdfReportService,
            IPatientService patientService)
        {
            _createHandler = createHandler;
            _deleteMeditalHistoryHandler = deleteMeditalHistoryHandler;
            _getAllMedicalHistory = getAllMedicalHistory;
            _getByIdHandler = getByIdHandler;
            _getPatientIdHandler = getPatientByIdHandler;
            _updateMedicalHistory = updateMedicalHistory;
            _completeExerciseHandler = completeExerciseHandler;
            _getPendingExerciseHandler = getPendingExerciseHandler;
            _getCompletedExercisesHandler = getCompletedExercisesHandler;
            _getAbandonmentCountHandler = getAbandonmentCountHandler;
            _pdfReportService = pdfReportService;
            _patientService = patientService;
        }

        /// <summary>
        /// Crea un nuevo historial médico.
        /// </summary>
        #region Medical Histories CRUD

        [HttpPost("medical-histories")]
        [Authorize(Roles = "Admin,Professional")]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Create([FromBody] CreateMedicalHistoryCommand command)
        {
            var id = await _createHandler.HandleAsync(command);
            return CreatedAtAction(nameof(GetById), new { id = id }, id);
        }

        [HttpGet("medical-histories")]
        [Authorize(Roles = "Admin,Professional")]
        [ProducesResponseType(typeof(Application.DTOs.PagedResultDto<MedicalHistory>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAllMedicalHistory([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var query = new GetAllMedicalHistoryQuery { PageNumber = pageNumber, PageSize = pageSize };
            var result = await _getAllMedicalHistory.HandleAsync(query);
            return Ok(result);
        }

        [HttpGet("medical-histories/{id:int}")]
        [Authorize(Roles = "Admin,Professional")]
        [ProducesResponseType(typeof(MedicalHistory), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetById(int id)
        {
            var query = new GetMedicalHistoryByIdQuery { Id = id };
            var result = await _getByIdHandler.HandleAsync(query);

            if (result == null)
                return NotFound(new { Message = $"No se encontró el historial médico con ID {id}." });

            return Ok(result);
        }

        [HttpPut("medical-histories/{id:int}")]
        [Authorize(Roles = "Admin,Professional")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateMedicalHistoryCommand command)
        {
            command.Id = id;
            await _updateMedicalHistory.HandleAsync(command);
            return NoContent();
        }

        [HttpDelete("medical-histories/{id:int}")]
        [Authorize(Roles = "Admin,Professional")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeleteMedicalHistoryCommand { Id = id };
            await _deleteMeditalHistoryHandler.HandleAsync(command);
            return NoContent();
        }

        [HttpPatch("medical-histories/{id:int}/complete")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> CompleteExercise(int id, [FromBody] CompleteMedicalHistoryExerciseCommand command)
        {
            var history = await _getByIdHandler.HandleAsync(new GetMedicalHistoryByIdQuery { Id = id });
            if (history == null)
                return NotFound(new { Message = $"No se encontró el historial médico con ID {id}." });

            if (!await CurrentPatientCanAccessAsync(history.PatientId))
                return Forbid();

            command.MedicalHistoryId = id;
            var points = await _completeExerciseHandler.HandleAsync(command);
            return Ok(new
            {
                Message = "Ejercicio marcado como completado correctamente.",
                Points = points
            });
        }

        [HttpGet("medical-histories/{id:int}/download")]
        [Authorize(Roles = "Admin,Professional")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> DownloadMedicalHistoryPdf(int id)
        {
            var query = new GetMedicalHistoryByIdQuery { Id = id };
            var history = await _getByIdHandler.HandleAsync(query);

            if (history == null)
                return NotFound(new { Message = $"No se encontró el historial médico con ID {id}." });

            var pdfBytes = _pdfReportService.GenerateMedicalHistoryPdf(history);
            Response.Headers.Append("Content-Disposition", $"inline; filename=reporte-clinico-{id}.pdf");
            return File(pdfBytes, "application/pdf");
        }

        #endregion

        #region Medical Histories by Patient

        [HttpGet("patients/{patientId:int}/medical-histories")]
        [Authorize(Roles = "Admin,Professional")]
        [ProducesResponseType(typeof(Application.DTOs.PagedResultDto<MedicalHistory>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetByPatientId(int patientId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var query = new GetMedicalHistoryByPatientIdQuery { PatientId = patientId, PageNumber = pageNumber, PageSize = pageSize };
            var result = await _getPatientIdHandler.HandleAsync(query);
            return Ok(result);
        }

        [HttpGet("patients/{patientId:int}/medical-histories/pending-exercise")]
        [ProducesResponseType(typeof(PendingExerciseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetPendingExerciseByPatientId(int patientId)
        {
            if (!await CurrentPatientCanAccessAsync(patientId))
                return Forbid();

            var query = new GetPendingExerciseByPatientIdQuery { PatientId = patientId };
            var result = await _getPendingExerciseHandler.HandleAsync(query);

            if (result == null)
                return NotFound(new { Message = $"No se encontró ningún ejercicio pendiente para el paciente {patientId}." });

            return Ok(result);
        }

        [HttpGet("patients/{patientId:int}/medical-histories/completed-exercises")]
        [ProducesResponseType(typeof(PagedResultDto<CompletedExerciseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetCompletedExercisesByPatientId(
                        int patientId,
                        [FromQuery] int? professionalId,
                        [FromQuery] int pageNumber = 1,
                        [FromQuery] int pageSize = 10)
        {
            if (!await CurrentPatientCanAccessAsync(patientId))
                return Forbid();

            var query = new GetCompletedExercisesByPatientIdQuery
            {
                PatientId = patientId,
                ProfessionalId = professionalId,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            var result = await _getCompletedExercisesHandler.HandleAsync(query);
            return Ok(result);
        }

        private async Task<bool> CurrentPatientCanAccessAsync(int patientId)
        {
            if (!User.IsInRole("Patient"))
                return true;

            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdValue, out var currentUserId))
                return false;

            var patientData = await _patientService.GetPatientDataFromPatientsIdsAsync(new List<int> { patientId });
            var patient = patientData.FirstOrDefault();

            if (patient == null)
                return false;

            if (patient.UserId == patientId)
                return false;

            return patient.UserId == currentUserId;
        }

        [HttpGet("patients/{patientId:int}/medical-histories/download")]
        [Authorize(Roles = "Admin,Professional")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> DownloadPatientMedicalHistoryPdf(int patientId)
        {
            var query = new GetMedicalHistoryByPatientIdQuery
            {
                PatientId = patientId,
                PageNumber = 1,
                PageSize = 1000
            };
            var result = await _getPatientIdHandler.HandleAsync(query);
            var pdfBytes = _pdfReportService.GeneratePatientMedicalHistoryPdf(result.Items, patientId);
            Response.Headers.Append("Content-Disposition", $"inline; filename=historia-medica-paciente-{patientId}.pdf");
            return File(pdfBytes, "application/pdf");
        }

        #endregion

        #region Abandonment Metrics

        [HttpGet("medical-histories/abandonment-count")]
        [Authorize(Roles = "Admin,Professional")]
        [ProducesResponseType(typeof(AbandonmentCountDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAbandonmentCountByMonth([FromQuery] int year, [FromQuery] int month)
        {
            var query = new GetAbandonmentCountByMonthQuery { Year = year, Month = month };
            var result = await _getAbandonmentCountHandler.HandleAsync(query);
            return Ok(result);
        }

        [HttpGet("medical-histories/metrics/download")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> DownloadMetricsPdf([FromQuery] int year, [FromQuery] int month)
        {
            var query = new GetAbandonmentCountByMonthQuery { Year = year, Month = month };
            var result = await _getAbandonmentCountHandler.HandleAsync(query);
            var pdfBytes = _pdfReportService.GenerateMetricsPdf(result.Year, result.Month, result.AbandonmentCount);
            Response.Headers.Append("Content-Disposition", $"inline; filename=metricas-{year}-{month}.pdf");
            return File(pdfBytes, "application/pdf");
        }

        #endregion
    }
}
