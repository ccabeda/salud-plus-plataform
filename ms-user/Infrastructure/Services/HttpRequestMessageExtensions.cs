using Microsoft.AspNetCore.Http;

namespace Infrastructure.Services;

internal static class HttpRequestMessageExtensions
{
    public static void ForwardAuthorizationHeader(this HttpRequestMessage request, IHttpContextAccessor httpContextAccessor)
    {
        var authorization = httpContextAccessor.HttpContext?
            .Request
            .Headers
            .Authorization
            .ToString();

        if (!string.IsNullOrWhiteSpace(authorization))
        {
            request.Headers.TryAddWithoutValidation("Authorization", authorization);
        }
    }
}
