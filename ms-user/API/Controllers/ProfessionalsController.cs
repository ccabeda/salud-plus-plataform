using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.UseCases.Professionals.Queries;
using Application.UseCases.Specialities.Handlers;
using Application.UseCases.Users.Commands;
using Domain.Constants;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MS_User.Controllers;

[Route("api/v1/professionals")]
[ApiController]
[Tags("Professionals")]
public class ProfessionalsController : ControllerBase
{
    private readonly ICreateProfessionalCommandHandler _createProfessionalCommandHandler;
    private readonly IGetProfessionalIdsByDisciplineQueryHandler _getProfessionalIdsByDisciplineQueryHandler;
    private readonly IGetProfessionalByIdQueryHandler _getProfessionalByIdQueryHandler;
    private readonly IGetProfessionalSpecialityPriceByIdQueryHandler _getProfessionalSpecialityPriceByIdQueryHandler;
    private readonly IGetProfessionalsDetailsByIdsQueryHandler _getProfessionalsDetailsByIdsQueryHandler;
    public ProfessionalsController(
        ICreateProfessionalCommandHandler createProfessionalCommandHandler,
        IGetProfessionalIdsByDisciplineQueryHandler getProfessionalIdsByDisciplineQueryHandler,
        IGetProfessionalByIdQueryHandler getProfessionalByIdQueryHandler,
        IGetProfessionalSpecialityPriceByIdQueryHandler getProfessionalSpecialityPriceByIdQueryHandler,
        IGetProfessionalsDetailsByIdsQueryHandler getProfessionalsDetailsByIdsQueryHandler)
    {
        _createProfessionalCommandHandler = createProfessionalCommandHandler;
        _getProfessionalIdsByDisciplineQueryHandler = getProfessionalIdsByDisciplineQueryHandler;
        _getProfessionalByIdQueryHandler = getProfessionalByIdQueryHandler;
        _getProfessionalSpecialityPriceByIdQueryHandler = getProfessionalSpecialityPriceByIdQueryHandler;
        _getProfessionalsDetailsByIdsQueryHandler = getProfessionalsDetailsByIdsQueryHandler;
    }

    [HttpPost]
    [ProducesResponseType(typeof(UserCreatedByAdminResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(void), StatusCodes.Status500InternalServerError)]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> CreateProfessional([FromBody] CreateProfessionalRequest request)
    {
        var clinicId = GetClinicId();
        if (clinicId == -1)
            return Unauthorized(new { message = "No se pudo identificar la clínica del usuario autenticado." });

        var result = await _createProfessionalCommandHandler.Handle(new CreateProfessionalCommand
        {
            Email = request.Email,
            Password = request.Password,
            Name = request.Name,
            Surname = request.Surname,
            PhoneNumber = request.PhoneNumber,
            ClinicId = clinicId,
            SpecialityId = request.SpecialityId,
            Licence = request.Licence,
            Agendas = request.Agendas
        });

        return Created($"/api/v1/users/{result.Id}", result);
    }

    [HttpGet("ids")]
    [ProducesResponseType(typeof(ProfessionalIdsByDisciplineResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Secretary},{UserRoles.ClinicWorker}")]
    public async Task<IActionResult> GetProfessionalIdsByDiscipline([FromQuery] int disciplineId)
    {
        var clinicId = GetClinicId();
        if (clinicId == -1)
        {
            return Unauthorized(new { message = "No se pudo identificar la clínica del usuario autenticado." });
        }

        var result = await _getProfessionalIdsByDisciplineQueryHandler.Handle(new GetProfessionalIdsByDisciplineQuery
        {
            DisciplineId = disciplineId,
            ClinicId = clinicId
        });

        return Ok(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProfessionalDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Secretary},{UserRoles.Professional},{UserRoles.ClinicService},{UserRoles.ClinicWorker}")]
    public async Task<IActionResult> GetProfessionalById([FromRoute] int id)
    {
        var result = await _getProfessionalByIdQueryHandler.Handle(new GetProfessionalByIdQuery { Id = id });
        var clinicId = GetClinicId();

        if (clinicId == -1)
        {
            return Unauthorized(new { message = "No se pudo identificar la clínica del usuario autenticado." });
        }

        var role = User.FindFirstValue(ClaimTypes.Role);
        if (role != UserRoles.ClinicService && result.ClinicId != clinicId)
        {
            return Forbid();
        }

        return Ok(result);
    }

    [HttpGet("{id}/precio")]
    [ProducesResponseType(typeof(ProfessionalSpecialityPriceByIdResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Secretary},{UserRoles.Professional},{UserRoles.ClinicService},{UserRoles.ClinicWorker}")]
    public async Task<IActionResult> GetProfessionalSpecialityPriceById([FromRoute] int id)
    {
        var result = await _getProfessionalSpecialityPriceByIdQueryHandler
                            .Handle(new GetProfessionalSpecialityPriceByIdQuery { Id = id});
        return Ok(result);
    }

    private int GetClinicId()
    {
        var clinicIdClaim = User.FindFirstValue("clinicId");
        return int.TryParse(clinicIdClaim, out var clinicId) ? clinicId : -1;
    }

    [HttpPost("ids")]
    [ProducesResponseType(typeof(List<ProfessionalDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Secretary},{UserRoles.Professional},{UserRoles.Patient},{UserRoles.ClinicService},{UserRoles.ClinicWorker}")]
    public async Task<IActionResult> GetProfessionalsByIds([FromBody] List<int> professionalIds)
    {
        var result = await _getProfessionalsDetailsByIdsQueryHandler.Handle(
            new GetProfessionalsDetailsByIdsQuery
            {
                ProfessionalIds = professionalIds
            });

        return Ok(result);
    }
}
