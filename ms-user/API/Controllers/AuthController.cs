using Application.Interfaces.IHandlers;
using Application.UseCases.Patients.Commands;
using Application.UseCases.Users.Commands;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MS_User.Controllers;

[Route("api/v1/auth")]
[ApiController]
[Tags("Authentication")]
public class AuthController : ControllerBase
{
    private readonly IRegisterPatientCommandHandler _registerPatientCommandHandler;
    private readonly ILoginCommandHandler _loginCommandHandler;

    public AuthController(
        IRegisterPatientCommandHandler registerPatientCommandHandler,
        ILoginCommandHandler loginCommandHandler)
    {
        _registerPatientCommandHandler = registerPatientCommandHandler;
        _loginCommandHandler = loginCommandHandler;
    }

    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    [Authorize(Roles = UserRoles.Secretary)]
    public async Task<IActionResult> Register([FromBody] RegisterPatientCommand command)
    {
        var clinicId = GetClinicId();
        if (clinicId == -1)
        {
            return Unauthorized(new { message = "No se pudo identificar la clínica de la secretaria." });
        }

        command.ClinicId = clinicId;
        await _registerPatientCommandHandler.HandleAsync(command);
        return StatusCode(StatusCodes.Status201Created, new { message = "Paciente registrado correctamente" });
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(Application.DTOs.LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Login([FromBody] LoginCommand command)
    {
        var result = await _loginCommandHandler.HandleAsync(command);
        return Ok(result);
    }

    private int GetClinicId()
    {
        var clinicIdClaim = User.FindFirstValue("clinicId");
        return int.TryParse(clinicIdClaim, out var clinicId) ? clinicId : -1;
    }
}
