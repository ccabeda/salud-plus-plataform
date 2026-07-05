using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Patients.Commands;
using Application.UseCases.Patients.Handlers;
using Application.UseCases.Patients.Queries;
using Application.UseCases.Specialities.Handlers;
using Application.UseCases.Specialities.Queries;
using Application.UseCases.Users.Commands;
using Application.UseCases.Users.Queries;
using Domain.Constants;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MS_User.Controllers;

[Route("api/v1/users")]
[ApiController]
[Tags("Users")]
public class UsersController : ControllerBase
{
    private readonly ICreateAdminCommandHandler _createAdminCommandHandler;
    private readonly ICreateSecretaryCommandHandler _createSecretaryCommandHandler;
    private readonly ICreatePatientCommandHandler _createPatientCommandHandler;
    private readonly IDeleteUserCommandHandler _deleteUserCommandHandler;
    private readonly IDeletePatientCommandHandler _deletePatientCommandHandler;
    private readonly IGetUsersQueryHandler _getUsersQueryHandler;
    private readonly IUpdateUserByAdminHandler _updateUserByAdminHandler;
    private readonly IUpdateCurrentUserHandler _updateCurrentUserHandler;
    private readonly IUpdatePatientHandler _updatePatientHandler;
    private readonly IGetUserByIdQueryHandler _getUserByIdQueryHandler;
    private readonly IUpdatePasswordCommandHandler _updatePasswordCommandHandler;
    private readonly IGetPatientsByIdQueryHandler _getPatientsByIdQueryHandler;
    private readonly IGetSecretariesQueryHandler _getSecretariesQueryHandler;

    public UsersController(
        ICreateAdminCommandHandler createAdminCommandHandler,
        ICreateSecretaryCommandHandler createSecretaryCommandHandler,
        ICreatePatientCommandHandler createPatientCommandHandler,
        IDeleteUserCommandHandler deleteUserCommandHandler,
        IDeletePatientCommandHandler deletePatientCommandHandler,
        IGetUsersQueryHandler getUsersQueryHandler,
        IUpdateUserByAdminHandler updateUserByAdminHandler,
        IUpdateCurrentUserHandler updateCurrentUserHandler,
        IUpdatePatientHandler updatePatientHandler,
        IGetUserByIdQueryHandler getUserByIdQueryHandler,
        IUpdatePasswordCommandHandler updatePasswordCommandHandler,
        IGetPatientsByIdQueryHandler getPatientsByIdQueryHandler,
        IGetSecretariesQueryHandler getSecretariesQueryHandler)
    {
        _createAdminCommandHandler = createAdminCommandHandler;
        _createSecretaryCommandHandler = createSecretaryCommandHandler;
        _createPatientCommandHandler = createPatientCommandHandler;
        _deleteUserCommandHandler = deleteUserCommandHandler;
        _deletePatientCommandHandler = deletePatientCommandHandler;
        _getUsersQueryHandler = getUsersQueryHandler;
        _updateUserByAdminHandler = updateUserByAdminHandler;
        _updateCurrentUserHandler = updateCurrentUserHandler;
        _updatePatientHandler = updatePatientHandler;
        _getUserByIdQueryHandler = getUserByIdQueryHandler;
        _updatePasswordCommandHandler = updatePasswordCommandHandler;
        _getPatientsByIdQueryHandler = getPatientsByIdQueryHandler;
        _getSecretariesQueryHandler = getSecretariesQueryHandler;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResultResponse<UserListItemResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Secretary},{UserRoles.Professional},{UserRoles.ClinicService},{UserRoles.ClinicWorker}")]
    public async Task<IActionResult> GetUsers(
        [FromQuery] string? name,
        [FromQuery] string? email,
        [FromQuery] string? role,
        [FromQuery] int? specialityId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var requesterRole = User.FindFirstValue(ClaimTypes.Role);
        int? clinicId = null;

        if (requesterRole != UserRoles.ClinicService)
        {
            clinicId = GetClinicId();
            if (clinicId == -1)
            {
                return Unauthorized(new { message = "No se pudo identificar la clínica del usuario autenticado." });
            }
        }

        var result = await _getUsersQueryHandler.Handle(new GetUsersQuery
        {
            Name = name,
            Email = email,
            Role = role,
            SpecialityId = specialityId,
            ClinicId = clinicId,
            IncludeServiceAccounts = requesterRole == UserRoles.ClinicService,
            Page = page,
            PageSize = pageSize
        });
        return Ok(result);
    }

    [HttpGet("secretaries")]
    [ProducesResponseType(typeof(List<UserDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Secretary},{UserRoles.ClinicService},{UserRoles.ClinicWorker}")]
    public async Task<IActionResult> GetSecretaries([FromQuery] int clinicId)
    {
        var jwtClinicId = GetClinicId();
        if (jwtClinicId == -1)
        {
            return Unauthorized(new { message = "No se pudo identificar la clinica del usuario autenticado." });
        }

        var result = await _getSecretariesQueryHandler.HandleAsync(clinicId);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(UserDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Secretary + "," + UserRoles.ClinicService + "," + UserRoles.ClinicWorker)]
    public async Task<IActionResult> GetUserById([FromRoute] int id)
    {
        var role = User.FindFirstValue(ClaimTypes.Role);
        int? requesterClinicId = null;

        if (role != UserRoles.ClinicService)
        {
            requesterClinicId = GetClinicId();
            if (requesterClinicId == -1)
            {
                return Unauthorized(new { message = "No se pudo identificar la clínica del usuario autenticado." });
            }
        }

        var result = await _getUserByIdQueryHandler.Handle(new GetUserByIdQuery
        {
            Id = id,
            RequesterClinicId = requesterClinicId
        });
        return Ok(result);
    }

    [HttpGet("me")]
    [ProducesResponseType(typeof(UserDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [Authorize]
    public async Task<IActionResult> GetCurrentUser()
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(new { message = "No estas autenticado." });
        }
        var result = await _getUserByIdQueryHandler.Handle(new GetUserByIdQuery { Id = userId });
        return Ok(result);
    }

    [HttpPut("me")]
    [ProducesResponseType(typeof(UserDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [Authorize]
    public async Task<IActionResult> UpdateCurrentUser([FromBody] UpdateCurrentUserRequest request)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(new { message = "No estas autenticado." });
        }

        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Surname))
        {
            return BadRequest(new { message = "Nombre y apellido son obligatorios." });
        }

        var result = await _updateCurrentUserHandler.Handle(new UpdateCurrentUserCommand
        {
            Id = userId,
            Name = request.Name,
            Surname = request.Surname,
            PhoneNumber = request.PhoneNumber
        });

        return Ok(result);
    }

    [HttpDelete("me")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [Authorize]
    public async Task<IActionResult> DeleteCurrentUser()
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(new { message = "No estas autenticado." });
        }

        await _deleteUserCommandHandler.Handle(new DeleteUserCommand { Id = userId });
        return NoContent();
    }

    [HttpPost("admins")]
    [ProducesResponseType(typeof(UserCreatedByAdminResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(void), StatusCodes.Status500InternalServerError)]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> CreateAdmin([FromBody] CreateAdminRequest request)
    {
        var clinicId = GetClinicId();
        if (clinicId == -1)
            return Unauthorized(new { message = "No se pudo identificar la clínica del usuario autenticado." });
        var result = await _createAdminCommandHandler.Handle(new CreateAdminCommand
        {
            Email = request.Email,
            Password = request.Password,
            Name = request.Name,
            Surname = request.Surname,
            PhoneNumber = request.PhoneNumber,
            ClinicId = clinicId
        });
        return CreatedAtAction(nameof(GetUserById), new { id = result.Id }, result);
    }

    [HttpPost("secretaries")]
    [ProducesResponseType(typeof(UserCreatedByAdminResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(void), StatusCodes.Status500InternalServerError)]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> CreateSecretary([FromBody] CreateSecretaryRequest request)
    {
        var clinicId = GetClinicId();
        if (clinicId == -1)
            return Unauthorized(new { message = "No se pudo identificar la clínica del usuario autenticado." });
        var result = await _createSecretaryCommandHandler.Handle(new CreateSecretaryCommand
        {
            Email = request.Email,
            Password = request.Password,
            Name = request.Name,
            Surname = request.Surname,
            PhoneNumber = request.PhoneNumber,
            ClinicId = clinicId
        });
        return CreatedAtAction(nameof(GetUserById), new { id = result.Id }, result);
    }

    [HttpPost("patients")]
    [ProducesResponseType(typeof(UserCreatedByAdminResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    [Authorize(Roles = UserRoles.Secretary + "," + UserRoles.Admin)]
    public async Task<IActionResult> CreatePatient([FromBody] CreatePatientRequest request)
    {
        var clinicId = GetClinicId();
        if (clinicId == -1)
        {
            return Unauthorized(new { message = "No se pudo identificar la clínica del usuario autenticado." });
        }

        var result = await _createPatientCommandHandler.Handle(new CreatePatientCommand
        {
            Email = request.Email,
            Name = request.Name,
            Surname = request.Surname,
            PhoneNumber = request.PhoneNumber,
            ClinicId = clinicId,
            BirthDate = request.BirthDate,
            HealthInsurance = request.HealthInsurance,
            Password = request.Password
        });

        return CreatedAtAction(nameof(GetUserById), new { id = result.Id }, result);
    }

    [HttpDelete("{id}/DeleteUser")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> DeleteUser([FromRoute] int id)
    {
        var clinicId = GetClinicId();
        if (clinicId == -1)
            return Unauthorized(new { message = "No se pudo identificar la clínica del usuario autenticado." });
        await _deleteUserCommandHandler.Handle(new DeleteUserCommand { Id = id, RequesterClinicId = clinicId });
        return NoContent();
    }


    [HttpDelete("patients/{id}/DeletePatient")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> DeletePatient([FromRoute] int id)
    {
        await _deletePatientCommandHandler.Handle(new DeletePatientCommand { Id = id });
        return NoContent();
    }


    [HttpPut("patients/UpdatePatient{id}")]
    [ProducesResponseType(typeof(PatientUpdatedResponse), 200)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    [ProducesResponseType(typeof(void), StatusCodes.Status500InternalServerError)]
    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Secretary)]
    public async Task<IActionResult> UpdatePatient([FromRoute] int id, [FromBody] UpdatePatientRequest request)
    {
        var result = await _updatePatientHandler.Handle(new UpdatePatientCommand
        {
            Id = id,
            DateOfBirth = request.BirthDate,
            HealthInsurance = request.HealthInsurance,
            Points = request.Points,
            PatientLevel = request.PatientLevel

        });

        return Ok(result);
    }


    [HttpPut("admins/UpdateUser{id}")]
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(UserUpdatedByAdminResponse), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    [ProducesResponseType(typeof(void), StatusCodes.Status500InternalServerError)]
    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Secretary)]
    public async Task<IActionResult> UpdateUserByAdmin([FromRoute] int id, [FromBody] UpdateUserByAdminRequest request)
    {
        var clinicId = GetClinicId();
        if (clinicId == -1)
            return Unauthorized(new { message = "No se pudo identificar la clínica del usuario autenticado." });
        var result = await _updateUserByAdminHandler.Handle(new UpdateUserByAdminCommand
        {
            Id = id,
            Email = request.Email,
            Name = request.Name,
            Surname = request.Surname,
            PhoneNumber = request.PhoneNumber,
            ClinicId = clinicId,
            Role = request.Role,
            SpecialityId = request.SpecialityId,
            Licence = request.Licence,
        });

        return Ok(result);
    }

    [HttpPut("admins/UpdateUserPassword")]
    [ProducesResponseType(typeof(UserUpdatedByAdminResponse), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    [ProducesResponseType(typeof(void), StatusCodes.Status500InternalServerError)]
    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Secretary)]
    public async Task<IActionResult> UpdateUserPassword([FromBody] UpdatePasswordRequest request)
    {
        var result = await _updatePasswordCommandHandler.Handle(new UpdatePasswordCommand
        { Mail = request.Mail, CurrentPassword = request.CurrentPassword, NewPassword = request.NewPassword });

        return NoContent();
    }


    [HttpGet("admins/{id}/GetPatients")]
    [ProducesResponseType(typeof(List<PatientDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(void), StatusCodes.Status409Conflict)]
    [Authorize(Roles = $"{UserRoles.Admin}")]
    public async Task<IActionResult> GetPatients([FromRoute] int id)
    {

        var result   = await _getPatientsByIdQueryHandler.Handle(new GetPatientsByIdQuery { ClinicId = id });
        if (result == null || !result.Any())
        {
            return NotFound();
        }

        var totalCount = result.Count;
        return Ok(new { Data = result, TotalCount = totalCount });
    }


    private bool TryGetCurrentUserId(out int userId)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return int.TryParse(userIdClaim, out userId);
    }

    private int GetClinicId()
    {
        var clinicIdClaim = User.FindFirstValue("clinicId");
        return int.TryParse(clinicIdClaim, out var clinicId) ? clinicId : -1;
    }


}
