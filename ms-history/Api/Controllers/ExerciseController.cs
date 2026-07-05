using Application.Interfaces.Handlers._IExercises;
using Microsoft.AspNetCore.Authorization;
using Application.UseCases._Exercises.Commands;
using Application.UseCases._Exercises.Queries;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/clinics/1")]
    [Authorize(Roles = "Admin,Professional")]
    public class ExerciseController : ControllerBase
    {
        private readonly ICreateExerciseCommandHandler _createExerciseHandler;
        private readonly IDeleteExerciseCommandHandler _deleteExerciseHandler;
        private readonly IGetAllExerciseQueryHandler _getAllExerciseQueryHandler;
        private readonly IGetExerciseByIdQueryHandler _getExerciseByIdQueryHandler;
        private readonly IUpdateExerciseCommandHandler _updateExerciseHandler;

        public ExerciseController(
            ICreateExerciseCommandHandler createExerciseHandler,
            IDeleteExerciseCommandHandler deleteExerciseHandler,
            IGetAllExerciseQueryHandler getAllExerciseQueryHandler,
            IGetExerciseByIdQueryHandler getExerciseByIdQueryHandler,
            IUpdateExerciseCommandHandler updateExerciseHandler
            ) 
        {
            _createExerciseHandler = createExerciseHandler;
            _deleteExerciseHandler = deleteExerciseHandler;
            _getAllExerciseQueryHandler = getAllExerciseQueryHandler;
            _getExerciseByIdQueryHandler = getExerciseByIdQueryHandler;
            _updateExerciseHandler = updateExerciseHandler;

        }

        [HttpPost("exercises")]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> CreateExercise([FromBody] CreateExerciseCommand command)
        {
            var id = await _createExerciseHandler.HandleAsync(command);
            return CreatedAtAction(nameof(GetById), new { id = id }, id);
        }

        [HttpGet("exercises")]
        [ProducesResponseType(typeof(Application.DTOs.PagedResultDto<Exercise>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAllExercise([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var query = new GetAllExerciseQuery { PageNumber = pageNumber, PageSize = pageSize };
            var result = await _getAllExerciseQueryHandler.HandleAsync(query);
            return Ok(result);
        }

        [HttpGet("exercises/{id:int}")]
        [ProducesResponseType(typeof(Exercise), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetById(int id)
        {
            var query = new GetExerciseByIdQuery { Id = id };
            var result = await _getExerciseByIdQueryHandler.HandleAsync(query);

            if (result == null)
                return NotFound(new { Message = $"No se encontró el ejercicio con ID {id}." });

            return Ok(result);
        }

        [HttpPut("exercises/{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateExerciseCommand command)
        {
            command.Id = id;
            await _updateExerciseHandler.HandleAsync(command);
            return NoContent();
        }

        [HttpDelete("exercises/{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeleteExerciseCommand { Id = id };
            await _deleteExerciseHandler.HandleAsync(command);
            return NoContent();
        }
    }
}