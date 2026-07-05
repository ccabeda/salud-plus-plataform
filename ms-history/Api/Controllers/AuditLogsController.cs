using Application.Interfaces.Handlers._AuditLogs;
using Application.UseCases._AuditLogs.Commands;
using Application.UseCases._AuditLogs.Queries;
using Application.UseCases._MedicalHistories.Queries;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/clinics/1")]
    [Authorize(Roles = "Admin,Secretary,Professional,ClinicService,ClinicWorker")]
    public class AuditLogsController : ControllerBase
    {
        private readonly ICreateAuditLogCommandHandler _createHandler;
        private readonly IGetAllAuditLogQueryHandler _getAllAuditLogHandler;
        private readonly IGetAuditLogByIdQueryHandler _getByIdHandler;
        private readonly IGetAuditLogByPatientIdQueryHandler _getByPatientIdHandler;
        private readonly IGetPagedAuditLogsQueryHandler _getPagedAuditLogsHandler;
        private readonly IGetMonthlyPatientAffiliationsCountQueryHandler _getMonthlyAffiliationsHandler;
        private readonly IBulkCreateAuditLogsCommandHandler _bulkCreateHandler;

        public AuditLogsController(
            ICreateAuditLogCommandHandler createHandler,
            IGetAllAuditLogQueryHandler getAllAuditLogQueryHandler,
            IGetAuditLogByIdQueryHandler getByIdHandler,
            IGetAuditLogByPatientIdQueryHandler getByPatientIdHandler,
            IGetPagedAuditLogsQueryHandler getPagedAuditLogsHandler,
            IGetMonthlyPatientAffiliationsCountQueryHandler getMonthlyAffiliationsHandler,
            IBulkCreateAuditLogsCommandHandler bulkCreateHandler
            )
        {
            _createHandler = createHandler;
            _getAllAuditLogHandler = getAllAuditLogQueryHandler;
            _getByIdHandler = getByIdHandler;
            _getByPatientIdHandler = getByPatientIdHandler;
            _getPagedAuditLogsHandler = getPagedAuditLogsHandler;
            _getMonthlyAffiliationsHandler = getMonthlyAffiliationsHandler;
            _bulkCreateHandler = bulkCreateHandler;
        }

        [HttpPost("audit-logs")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Create([FromBody] CreateAuditLogCommand command)
        {
            var id = await _createHandler.HandleAsync(command);
            return CreatedAtAction(nameof(GetById), new { id = id }, id);
        }

        [HttpPost("audit-logs/bulk")]
        [ProducesResponseType(typeof(IEnumerable<Guid>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> BulkCreate([FromBody] BulkCreateAuditLogsCommand command)
        {
            var ids = await _bulkCreateHandler.HandleAsync(command);
            return Ok(ids);
        }

        [HttpGet("audit-logs")]
        [ProducesResponseType(typeof(Application.DTOs.PagedResultDto<AuditLog>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAllAuditLog([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var query = new GetAllAuditLogQuery { PageNumber = pageNumber, PageSize = pageSize };
            var result = await _getAllAuditLogHandler.HandleAsync(query);
            return Ok(result);
        }

        [HttpGet("audit-logs/paged")]
        [ProducesResponseType(typeof(Application.DTOs.PagedResultDto<AuditLog>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetPaged([FromQuery] GetPagedAuditLogsQuery query)
        {
            var result = await _getPagedAuditLogsHandler.HandleAsync(query);
            return Ok(result);
        }

        [HttpGet("audit-logs/{id:guid}")]
        [ProducesResponseType(typeof(IEnumerable<AuditLog>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var query = new GetAuditLogByIdQuery { Id = id };
            var result = await _getByIdHandler.HandleAsync(query);

            if (result == null)
                return NotFound(new { Message = $"No se encontró el log de auditoría con ID {id}." });

            return Ok(result);
        }

        [HttpGet("patients/{patientId:int}/audit-logs")]
        [ProducesResponseType(typeof(Application.DTOs.PagedResultDto<AuditLog>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetByPatientId(int patientId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var query = new GetAuditLogByPatientIdQuery { PatientId = patientId, PageNumber = pageNumber, PageSize = pageSize };
            var result = await _getByPatientIdHandler.HandleAsync(query);
            return Ok(result);
        }

        [HttpGet("audit-logs/affiliations")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetMonthlyPatientAffiliations([FromQuery] int year, [FromQuery] int month)
        {
            if (year <= 0 || month < 1 || month > 12)
                return BadRequest(new { Message = "Año o mes inválido." });

            var query = new GetMonthlyPatientAffiliationsCountQuery
            {
                ClinicId = 1,
                Year = year,
                Month = month
            };

            var result = await _getMonthlyAffiliationsHandler.HandleAsync(query);
            return Ok(result);
        }
    }
}
