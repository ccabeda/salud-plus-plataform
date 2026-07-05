using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.UseCases.Patients.Commands;
using Application.UseCases.Patients.Handlers;
using Application.UseCases.Specialities.Commands;
using Application.UseCases.Specialities.Queries;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MS_User.Controllers;

[Route("api/v1/specialities")]
[ApiController]
[Tags("Specialities")]
public class SpecialitiesController : ControllerBase
{
    private readonly ICreateSpecialityCommandHandler _createSpecialityCommandHandler;
    private readonly IGetSpecialityByIdQueryHandler _getSpecialityByIdQueryHandler;
    private readonly IDeleteSpecialityCommandHandler _deleteSpecialityCommandHandler;
    private readonly IUpdateSpecialityCommandHandler _updateSpecialityCommandHandler;
    private readonly IGetSpecialitiesQueryHandler _getSpecialitiesQueryHandler;
    private readonly IUpdateSpecialityPriceByIdCommandHandler _updateSpecialityPriceByIdCommandHandler;

    public SpecialitiesController(
        ICreateSpecialityCommandHandler createSpecialityCommandHandler,
        IGetSpecialityByIdQueryHandler getSpecialityByIdQueryHandler,
        IDeleteSpecialityCommandHandler deleteSpecialityCommandHandler,
        IUpdateSpecialityCommandHandler updateSpecialityCommandHandler,
        IGetSpecialitiesQueryHandler getSpecialitiesQueryHandler,
        IUpdateSpecialityPriceByIdCommandHandler updateSpecialityPriceByIdCommandHandler)
        
    {
        _createSpecialityCommandHandler = createSpecialityCommandHandler;
        _getSpecialityByIdQueryHandler = getSpecialityByIdQueryHandler;
        _deleteSpecialityCommandHandler = deleteSpecialityCommandHandler;
        _updateSpecialityCommandHandler = updateSpecialityCommandHandler;
        _getSpecialitiesQueryHandler = getSpecialitiesQueryHandler;
        _updateSpecialityPriceByIdCommandHandler = updateSpecialityPriceByIdCommandHandler;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResultResponse<SpecialityResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Secretary}")]
    public async Task<IActionResult> GetSpecialities(
        [FromQuery] string? name,
        [FromQuery] string? description,
        [FromQuery] int? disciplineId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _getSpecialitiesQueryHandler.Handle(new GetSpecialitiesQuery
        {
            Name = name,
            Description = description,
            DisciplineId = disciplineId,
            Page = page,
            PageSize = pageSize
        });

        return Ok(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(SpecialityResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Secretary}")]
    public async Task<IActionResult> GetSpecialityById([FromRoute] int id)
    {
        var result = await _getSpecialityByIdQueryHandler.Handle(new GetSpecialityByIdQuery { Id = id });
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(SpecialityResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> CreateSpeciality([FromBody] CreateSpecialityRequest request)
    {
        var result = await _createSpecialityCommandHandler.Handle(new CreateSpecialityCommand
        {
            DisciplineId = request.DisciplineId,
            Name = request.Name,
            Description = request.Description
            
        });

        return CreatedAtAction(nameof(GetSpecialityById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(SpecialityResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> UpdateSpeciality([FromRoute] int id, [FromBody] UpdateSpecialityRequest request)
    {
        var result = await _updateSpecialityCommandHandler.Handle(new UpdateSpecialityCommand
        {
            Id = id,
            DisciplineId = request.DisciplineId,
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
    public async Task<IActionResult> DeleteSpeciality([FromRoute] int id)
    {
        await _deleteSpecialityCommandHandler.Handle(new DeleteSpecialityCommand { Id = id });
        return NoContent();
    }

    [HttpPatch("{id}/price")]
    [ProducesResponseType(typeof(SpecialityResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Secretary}")]
    public async Task<IActionResult> UpdateSpecialityPriceById([FromRoute] int id, [FromBody] UpdateSpecialityPriceByIdRequest request)
    {

      var result = await _updateSpecialityPriceByIdCommandHandler.Handle(new UpdateSpecialityPriceByIdCommand
      {
          Id = id,
          Price = request.Price
      });
    
      return Ok(result);
    }

}
