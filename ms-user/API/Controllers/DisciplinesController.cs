using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.UseCases.Disciplines.Commands;
using Application.UseCases.Disciplines.Queries;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MS_User.Controllers;

[Route("api/v1/disciplines")]
[ApiController]
[Tags("Disciplines")]
public class DisciplinesController : ControllerBase
{
    private readonly ICreateDisciplineCommandHandler _createDisciplineCommandHandler;
    private readonly IGetDisciplineByIdQueryHandler _getDisciplineByIdQueryHandler;
    private readonly IDeleteDisciplineCommandHandler _deleteDisciplineCommandHandler;
    private readonly IUpdateDisciplineCommandHandler _updateDisciplineCommandHandler;
    private readonly IGetDisciplinesQueryHandler _getDisciplinesQueryHandler;

    public DisciplinesController(
        ICreateDisciplineCommandHandler createDisciplineCommandHandler,
        IGetDisciplineByIdQueryHandler getDisciplineByIdQueryHandler,
        IDeleteDisciplineCommandHandler deleteDisciplineCommandHandler,
        IUpdateDisciplineCommandHandler updateDisciplineCommandHandler,
        IGetDisciplinesQueryHandler getDisciplinesQueryHandler)
    {
        _createDisciplineCommandHandler = createDisciplineCommandHandler;
        _getDisciplineByIdQueryHandler = getDisciplineByIdQueryHandler;
        _deleteDisciplineCommandHandler = deleteDisciplineCommandHandler;
        _updateDisciplineCommandHandler = updateDisciplineCommandHandler;
        _getDisciplinesQueryHandler = getDisciplinesQueryHandler;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResultResponse<DisciplineResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Secretary}")]
    public async Task<IActionResult> GetDisciplines(
        [FromQuery] string? name,
        [FromQuery] string? description,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _getDisciplinesQueryHandler.Handle(new GetDisciplinesQuery
        {
            Name = name,
            Description = description,
            Page = page,
            PageSize = pageSize
        });

        return Ok(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(DisciplineResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> GetDisciplineById([FromRoute] int id)
    {
        var result = await _getDisciplineByIdQueryHandler.Handle(new GetDisciplineByIdQuery { Id = id });
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(DisciplineResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> CreateDiscipline([FromBody] CreateDisciplineRequest request)
    {
        var result = await _createDisciplineCommandHandler.Handle(new CreateDisciplineCommand
        {
            Name = request.Name,
            Description = request.Description
        });

        return CreatedAtAction(nameof(GetDisciplineById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(DisciplineResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> UpdateDiscipline([FromRoute] int id, [FromBody] UpdateDisciplineRequest request)
    {
        var result = await _updateDisciplineCommandHandler.Handle(new UpdateDisciplineCommand
        {
            Id = id,
            Name = request.Name,
            Description = request.Description
        });

        return Ok(result);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> DeleteDiscipline([FromRoute] int id)
    {
        await _deleteDisciplineCommandHandler.Handle(new DeleteDisciplineCommand { Id = id });
        return NoContent();
    }
}
