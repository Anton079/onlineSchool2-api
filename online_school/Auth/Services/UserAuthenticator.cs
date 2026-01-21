using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using online_school.Auth.Models;
using online_school.Data;

namespace online_school.Auth.Services
{
    public class UserAuthenticator : IUserAuthenticator
    {
        private readonly AppDbContext? _db;
        private readonly IReadOnlyDictionary<string, DefaultUser> _defaults;
        private readonly ILogger<UserAuthenticator> _logger;

        public UserAuthenticator(
            AppDbContext? db,
            IOptions<AuthDefaults> defaults,
            ILogger<UserAuthenticator> logger)
        {
            _db = db;
            _logger = logger;
            _defaults = InitializeDefaults(defaults.Value);
        }

        public async Task<AuthenticatedUser?> AuthenticateAsync(string username, string password, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            var normalized = username.Trim();

            if (_defaults.TryGetValue(normalized, out var def))
            {
                if (string.Equals(def.Password, password, StringComparison.Ordinal))
                {
                    var resolveRole = string.IsNullOrWhiteSpace(def.Role) ? SystemRoles.Student : SystemRoles.Normalize(def.Role);
                    var display = string.IsNullOrWhiteSpace(def.DisplayName) ? def.Username : def.DisplayName!;
                    return new AuthenticatedUser(def.Id, def.Username, display, resolveRole);
                }

                _logger.LogInformation("Failed password for default user {Username}", normalized);
                return null;
            }

            if (_db == null)
                return null;

            var student = await _db.Students.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Email.ToLower() == normalized.ToLower(), cancellationToken);

            if (student == null)
                return null;

            var ok = VerifyStudentPassword(student, password);
            if (!ok)
            {
                _logger.LogInformation("Failed password verification for student {Email}", normalized);
                return null;
            }

            var roleValue = GetStringProp(student, "Role");
            var role = string.IsNullOrWhiteSpace(roleValue) ? SystemRoles.Student : SystemRoles.Normalize(roleValue);

            var firstName = GetStringProp(student, "firstName") ?? string.Empty;
            var lastName = GetStringProp(student, "lastName") ?? string.Empty;

            var displayName = $"{firstName} {lastName}".Trim();
            if (string.IsNullOrWhiteSpace(displayName))
                displayName = student.Email;

            return new AuthenticatedUser(student.Id.ToString(), student.Email, displayName, role);
        }

        private static IReadOnlyDictionary<string, DefaultUser> InitializeDefaults(AuthDefaults defaults)
        {
            if (defaults.Users != null && defaults.Users.Count > 0)
            {
                return defaults.Users
                    .Where(u => !string.IsNullOrWhiteSpace(u.Username) && !string.IsNullOrWhiteSpace(u.Password))
                    .ToDictionary(u => u.Username, u => u, StringComparer.OrdinalIgnoreCase);
            }

            return new Dictionary<string, DefaultUser>(StringComparer.OrdinalIgnoreCase)
            {
                ["admin"] = new DefaultUser { Username = "admin", Password = "admin", Role = SystemRoles.Admin, DisplayName = "Admin" }
            };
        }

        private static bool VerifyStudentPassword(object student, string password)
        {
            var hash = GetStringProp(student, "PasswordHash");
            var salt = GetStringProp(student, "PasswordSalt");

            if (!string.IsNullOrWhiteSpace(hash) && !string.IsNullOrWhiteSpace(salt))
            {
                return PasswordHasher.Verify(password, hash, salt);
            }

            var plain = GetStringProp(student, "Password");
            if (!string.IsNullOrWhiteSpace(plain))
            {
                return string.Equals(plain, password, StringComparison.Ordinal);
            }

            return false;
        }

        private static string? GetStringProp(object obj, string propName)
        {
            var p = obj.GetType().GetProperty(propName);
            if (p == null) return null;
            return p.GetValue(obj) as string;
        }
    }
}
