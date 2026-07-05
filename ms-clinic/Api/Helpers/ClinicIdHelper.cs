using System.Security.Claims;

namespace MS_User.Helpers;

public static class ClinicIdHelper
{
    public static int GetClinicId(this ClaimsPrincipal user)
    {
        var clinicIdClaim = user.FindFirstValue("clinicId");
        return int.TryParse(clinicIdClaim, out var clinicId) ? clinicId : -1;
    }
}
