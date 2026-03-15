using System.Security.Claims;

namespace unusual_backend.Api.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static Guid GetUserId(this ClaimsPrincipal principal)
        {
            var claim = principal.FindFirst("userId")
                ?? principal.FindFirst(ClaimTypes.NameIdentifier);

            if (claim is null || !Guid.TryParse(claim.Value, out var userId))
                throw new UnauthorizedAccessException("User ID not found in token");

            return userId;
        }
    }
}
