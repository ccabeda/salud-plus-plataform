using System.Security.Claims;

namespace MS_Clinic.Helpers;

public static class ClinicIdHelper
{
    public static int GetClinicId(this ClaimsPrincipal user)
    {
        var clinicIdClaim = user.FindFirstValue("clinicId");
        return int.TryParse(clinicIdClaim, out var clinicId) ? clinicId : -1;
    }

    public static bool CanAccessClinic(this ClaimsPrincipal user, int clinicId)
    {
        var requesterRole = user.FindFirstValue(ClaimTypes.Role);
        var isAdmin = string.Equals(requesterRole, "Admin", StringComparison.OrdinalIgnoreCase);

        return isAdmin || user.GetClinicId() == clinicId;
    }

    public static void EnsureCanAccessClinic(this ClaimsPrincipal user, int clinicId)
    {
        if (!user.CanAccessClinic(clinicId))
        {
            throw new UnauthorizedAccessException("No tenés permisos para acceder a esta clínica.");
        }
    }
}
