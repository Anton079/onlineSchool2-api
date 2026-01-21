using Microsoft.Extensions.Options;
using online_school.Auth.Models;

namespace online_school.Auth.Services
{
    public class RolePermissionResolver : IRolePermissionResolver
    {
        private readonly IOptionsMonitor<RolePermissionsOptions> _options;

        public RolePermissionResolver(IOptionsMonitor<RolePermissionsOptions> options)
        {
            _options = options;
        }

        public IReadOnlyCollection<string> GetPermissions(string role)
        {
            var normalizedRole = SystemRoles.Normalize(role);
            if (string.IsNullOrWhiteSpace(normalizedRole))
                return Array.Empty<string>();

            var permsMap = _options.CurrentValue?.Permissions;
            if (permsMap == null || permsMap.Count == 0)
                return Array.Empty<string>();

            if (!permsMap.TryGetValue(normalizedRole, out var perms) || perms == null)
                return Array.Empty<string>();

            return perms
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Select(p => p.Trim().ToLowerInvariant())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }
    }
}
