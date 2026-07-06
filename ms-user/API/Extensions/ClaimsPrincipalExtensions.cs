using System.Security.Claims;
using Domain.Constants;

namespace MS_User.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetClinicIdOrDefault(this ClaimsPrincipal user)
    {
        var clinicIdClaim = user.FindFirstValue("clinicId");
        return int.TryParse(clinicIdClaim, out var clinicId) ? clinicId : -1;
    }

    public static bool IsClinicService(this ClaimsPrincipal user)
    {
        return user.IsInRole(UserRoles.ClinicService);
    }

    public static bool IsClinicWorker(this ClaimsPrincipal user)
    {
        return user.IsInRole(UserRoles.ClinicWorker);
    }

    public static bool IsInternalService(this ClaimsPrincipal user)
    {
        return user.IsClinicService() || user.IsClinicWorker();
    }
}
