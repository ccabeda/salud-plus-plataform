using System.Security.Claims;

namespace Api.Services;

public interface IPatientAccessValidator
{
    Task EnsureCurrentPatientCanAccessAsync(ClaimsPrincipal user, int patientId);
}
