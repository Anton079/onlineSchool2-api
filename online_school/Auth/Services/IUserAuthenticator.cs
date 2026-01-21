using online_school.Auth.Models;

namespace online_school.Auth.Services
{
    public interface IUserAuthenticator
    {
        Task<AuthenticatedUser?> AuthenticateAsync(string username, string password, CancellationToken cancellationToken = default);
    }
}
