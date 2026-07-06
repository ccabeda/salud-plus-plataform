using Application.Interfaces.Services;
using System.Security.Claims;

namespace Api.Services;

public class PatientAccessValidator : IPatientAccessValidator
{
    private readonly IPatientService _patientService;

    public PatientAccessValidator(IPatientService patientService)
    {
        _patientService = patientService;
    }

    public async Task EnsureCurrentPatientCanAccessAsync(ClaimsPrincipal user, int patientId)
    {
        if (!user.IsInRole("Patient"))
        {
            return;
        }

        var userIdValue = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdValue, out var currentUserId))
        {
            throw new UnauthorizedAccessException("No tenés permisos para acceder a este recurso.");
        }

        var patientData = await _patientService.GetPatientDataFromPatientsIdsAsync(new List<int> { patientId });
        var patient = patientData.FirstOrDefault();

        if (patient == null || patient.UserId == patientId || patient.UserId != currentUserId)
        {
            throw new UnauthorizedAccessException("No tenés permisos para acceder a este recurso.");
        }
    }
}
