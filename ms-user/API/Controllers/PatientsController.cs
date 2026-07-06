using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.UseCases.Patients.Commands;
using Application.UseCases.Patients.Queries;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MS_User.Extensions;

namespace MS_User.Controllers;

[Route("api/v1/patients")]
[ApiController]
[Tags("Patients")]
public class PatientsController : ControllerBase
{
    private readonly IGetPatientByIdQueryHandler _getPatientByIdQueryHandler;
    private readonly IGetPatientPointsByUserIdQueryHandler _getPatientPointsByUserIdQueryHandler;
    private readonly IUpdatePatientHandler _updatePatientHandler;
    private readonly IUpdatePatientPointsByUserIdCommandHandler _updatePatientPointsByUserIdCommandHandler;
    private readonly IGetPatientsDetailsByIdsQueryHandler _getPatientsDetailsByIdsQueryHandler;
    private readonly IUpdatePatientsPointsByUserIdsCommandHandler _updatePatientsPointsByUserIdsCommandHandler;
    public PatientsController(
        IGetPatientByIdQueryHandler getPatientByIdQueryHandler,
        IGetPatientPointsByUserIdQueryHandler getPatientPointsByUserIdQueryHandler,
        IUpdatePatientHandler updatePatientHandler,
        IUpdatePatientPointsByUserIdCommandHandler updatePatientPointsByUserIdCommandHandler,
        IGetPatientsDetailsByIdsQueryHandler getPatientsDetailsByIdsQueryHandler, 
        IUpdatePatientsPointsByUserIdsCommandHandler updatePatientsPointsByUserIdsCommandHandler)
    {
        _getPatientByIdQueryHandler = getPatientByIdQueryHandler;
        _getPatientPointsByUserIdQueryHandler = getPatientPointsByUserIdQueryHandler;
        _updatePatientHandler = updatePatientHandler;
        _updatePatientPointsByUserIdCommandHandler = updatePatientPointsByUserIdCommandHandler;
        _getPatientsDetailsByIdsQueryHandler = getPatientsDetailsByIdsQueryHandler;
        _updatePatientsPointsByUserIdsCommandHandler = updatePatientsPointsByUserIdsCommandHandler;
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PatientDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Secretary},{UserRoles.Professional},{UserRoles.ClinicService},{UserRoles.ClinicWorker}")]
    public async Task<IActionResult> GetPatientById([FromRoute] int id)
    {
        if (!TryBuildClinicAccessContext(out var requesterClinicId, out var allowCrossClinicAccess, out var errorResult))
        {
            return errorResult;
        }

        var result = await _getPatientByIdQueryHandler.Handle(new GetPatientByIdQuery
        {
            Id = id,
            RequesterClinicId = requesterClinicId,
            AllowCrossClinicAccess = allowCrossClinicAccess
        });

        return Ok(result);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(PatientUpdatedResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Secretary}")]
    public async Task<IActionResult> UpdatePatient([FromRoute] int id, [FromBody] UpdatePatientRequest request)
    {
        if (!TryBuildClinicAccessContext(out var requesterClinicId, out var allowCrossClinicAccess, out var errorResult))
        {
            return errorResult;
        }

        var result = await _updatePatientHandler.Handle(new UpdatePatientCommand
        {
            Id = id,
            RequesterClinicId = requesterClinicId,
            AllowCrossClinicAccess = allowCrossClinicAccess,
            DateOfBirth = request.BirthDate,
            HealthInsurance = request.HealthInsurance,
            Points = request.Points,
            PatientLevel = request.PatientLevel
        });

        return Ok(result);
    }

    [HttpGet("user/{userId}/points")]
    [ProducesResponseType(typeof(PatientPointsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Secretary},{UserRoles.Professional},{UserRoles.Patient},{UserRoles.ClinicWorker}")]
    public async Task<IActionResult> GetPatientPointsByUserId([FromRoute] int userId)
    {
        var result = await _getPatientPointsByUserIdQueryHandler.Handle(new GetPatientPointsByUserIdQuery { UserId = userId });
        return Ok(result);
    }

    [HttpPatch("user/{userId}/points")]
    [ProducesResponseType(typeof(PatientPointsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Secretary},{UserRoles.Professional},{UserRoles.Patient},{UserRoles.ClinicWorker}")]
    public async Task<IActionResult> UpdatePatientPointsByUserId([FromRoute] int userId, [FromBody] UpdatePatientPointsRequest request)
    {

        var result = await _updatePatientPointsByUserIdCommandHandler.Handle(new UpdatePatientPointsByUserIdCommand
        {
            UserId = userId,
            Points = request.Points
        });

        return Ok(result);
    }

    [HttpPost("ids")]
    [ProducesResponseType(typeof(List<PatientDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Secretary},{UserRoles.Professional},{UserRoles.ClinicWorker}")]
    public async Task<IActionResult> GetPatientsByIds([FromBody] List<int> patientIds)
    {
        if (!TryBuildClinicAccessContext(out var requesterClinicId, out var allowCrossClinicAccess, out var errorResult))
        {
            return errorResult;
        }

        var result = await _getPatientsDetailsByIdsQueryHandler.Handle(
            new GetPatientsDetailsByIdsQuery
            {
                PatientIds = patientIds,
                RequesterClinicId = requesterClinicId,
                AllowCrossClinicAccess = allowCrossClinicAccess
            });

        return Ok(result);
    }

    [HttpPatch("users/points")]
    [ProducesResponseType(typeof(List<PatientPointsResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Secretary},{UserRoles.Professional},{UserRoles.ClinicWorker}")]
    public async Task<IActionResult> UpdatePatientsPointsByUserIds(
    [FromBody] UpdatePatientsPointsByUserIdsRequest request)
    {
        var result = await _updatePatientsPointsByUserIdsCommandHandler.Handle(
            new UpdatePatientsPointsByUserIdsCommand
            {
                UserIds = request.UserIds,
                Points = request.Points
            });

        return Ok(result);
    }

    private bool TryBuildClinicAccessContext(out int? requesterClinicId, out bool allowCrossClinicAccess, out IActionResult errorResult)
    {
        allowCrossClinicAccess = User.IsInternalService();
        requesterClinicId = null;
        errorResult = Ok();

        if (allowCrossClinicAccess)
        {
            return true;
        }

        var clinicId = User.GetClinicIdOrDefault();
        if (clinicId == -1)
        {
            errorResult = Unauthorized(new { message = "No se pudo identificar la clínica del usuario autenticado." });
            return false;
        }

        requesterClinicId = clinicId;
        return true;
    }
}
