using Application.Services;
using Application.UseCases.Users.Commands;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MS_User.Extensions;

namespace MS_User.Controllers;

[Route("api/v1/service-accounts")]
[ApiController]
[Tags("Service Accounts")]
public class ServiceAccountsController : ControllerBase
{
    private readonly UserCreationService _userCreationService;

    public ServiceAccountsController(UserCreationService userCreationService)
    {
        _userCreationService = userCreationService;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(void), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.ClinicService}")]
    public async Task<IActionResult> CreateServiceAccount([FromBody] CreateServiceAccountRequest request)
    {
        if (request.Role != UserRoles.ClinicService && request.Role != UserRoles.ClinicWorker)
        {
            return BadRequest(new { message = "El rol debe ser 'ClinicService' o 'ClinicWorker'." });
        }

        var clinicId = User.IsClinicService()
            ? request.ClinicId
            : User.GetClinicIdOrDefault();

        if (clinicId == -1)
        {
            return Unauthorized(new { message = "No se pudo identificar la clínica del usuario autenticado." });
        }

        var result = await _userCreationService.CreateUser(new CreateServiceAccountCommand
        {
            Email = request.Email,
            Password = request.Password,
            Name = "Service Account",
            Surname = request.Role,
            PhoneNumber = null,
            ClinicId = clinicId
        }, request.Role);

        return Created(string.Empty, new
        {
            id = result.Id,
            email = result.Email,
            role = request.Role,
            clinicId = result.ClinicId
        });
    }
}

public class CreateServiceAccountRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int ClinicId { get; set; }
}
