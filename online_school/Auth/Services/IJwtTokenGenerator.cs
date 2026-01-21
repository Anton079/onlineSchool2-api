using online_school.Auth.Models;
using System.Security.Claims;

namespace online_school.Auth.Services
{
    public interface IJwtTokenGenerator
    {
        GeneratedJwt GenerateToken(AuthenticatedUser user, IEnumerable<Claim>? customClaims = null);
    }
}
