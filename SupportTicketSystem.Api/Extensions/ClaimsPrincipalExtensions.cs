using SupportTicketSystem.Domain.Enums;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace SupportTicketSystem.Api.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static Guid GetUserId(this ClaimsPrincipal user)
        {
            var sub = user.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (!Guid.TryParse(sub, out var userId))
                throw new UnauthorizedAccessException("Invalid user identity.");

            return Guid.Parse(sub!);
        }

        public static UserRole GetUserRole(this ClaimsPrincipal user)
        {
            var role = user.FindFirstValue(ClaimTypes.Role);

            if (!Enum.TryParse<UserRole>(role, true, out var userRole) || !Enum.IsDefined(typeof(UserRole), userRole))
            {
                throw new UnauthorizedAccessException("Invalid user role.");
            }

            return userRole;
        }
    }
}
