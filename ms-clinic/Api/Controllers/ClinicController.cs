using Application.Interfaces;
using Application.UseCases.Clinics.Commands;
using Application.UseCases.Clinics.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MS_Clinic.Controllers
{
    [ApiController]
    [Route("api/v1/clinics")]
    public class ClinicController : ControllerBase
    {
        private readonly ICreateClinicHandler _createClinicHandler;
        private readonly IGetAllClinicsHandler _getAllClinicsHandler;
        private readonly IGetClinicByIdHandler _getClinicByIdHandler;

        public ClinicController(
            ICreateClinicHandler createClinicHandler,
            IGetAllClinicsHandler getAllClinicsHandler,
            IGetClinicByIdHandler getClinicByIdHandler)
        {
            _createClinicHandler = createClinicHandler;
            _getAllClinicsHandler = getAllClinicsHandler;
            _getClinicByIdHandler = getClinicByIdHandler;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateClinic([FromBody] CreateClinicCommand command, CancellationToken ct)
        {
            var clinicId = await _createClinicHandler.HandleAsync(command, ct);

            return CreatedAtAction(nameof(GetById), new { id = clinicId }, new
            {
                Id = clinicId,
                command.Name,
                command.Venue,
                command.PhoneNumber,
                command.AdminIds
            });
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll([FromQuery] GetAllClinicsQuery query, CancellationToken ct)
        {
            var response = await _getAllClinicsHandler.HandleAsync(query, ct);
            return Ok(response);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,ClinicService")]
        public async Task<IActionResult> GetById([FromRoute] int id, CancellationToken ct)
        {
            var query = new GetClinicByIdQuery { Id = id };
            var clinic = await _getClinicByIdHandler.HandleAsync(query, ct);
            return Ok(clinic);
        }
    }
}
