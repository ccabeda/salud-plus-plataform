using Application.Interfaces.IHandler;
using Application.UseCases.Agendas.Commands;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/v1/clinics/{clinicId:int}")]
    [ApiController]
    public class AgendaController : ControllerBase
    {
        private readonly ICreateProfessionalAgendaHandler _createProfessionalAgendaHandler;
        private readonly IGetAgendaTotalHandler _getAgendaTotalHandler;
        private readonly IGetAgendaByProfessionalIdHandler _getAgendaByProfessionalIdHandler;

        public AgendaController(ICreateProfessionalAgendaHandler createProfessionalAgendaHandler, IGetAgendaTotalHandler getAgendaTotalHandler, IGetAgendaByProfessionalIdHandler getAgendaByProfessionalIdHandler)
        {
            _createProfessionalAgendaHandler = createProfessionalAgendaHandler;
            _getAgendaTotalHandler = getAgendaTotalHandler;
            _getAgendaByProfessionalIdHandler = getAgendaByProfessionalIdHandler;
        }

        [HttpPost("professionals/{professionalId}/agenda")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateProfessionalAgenda(int professionalId, [FromBody] List<CreateAgendaCommand> command, CancellationToken ct = default)
        {
            await _createProfessionalAgendaHandler.HandleAsync(professionalId, command, ct);
            return Created();
        }

        [HttpGet("professionals/{professionalId}/agenda")]
        [Authorize(Roles = "Admin,Secretary,Professional")]
        public async Task<IActionResult> GetByProfessionalId(int professionalId, CancellationToken ct = default)
        {
            var result = await _getAgendaByProfessionalIdHandler.GetByProfessionalIdAsync(professionalId, ct);
            return Ok(result);
        }

        [HttpGet("agendas")]
        [Authorize(Roles = "Admin,Secretary")]
        public async Task<IActionResult> GetAgendaTotal(CancellationToken ct = default)
        {
            var agendas = await _getAgendaTotalHandler.GetAgendaTotalAsync(ct);
            return Ok(agendas);
        }

    }
}
