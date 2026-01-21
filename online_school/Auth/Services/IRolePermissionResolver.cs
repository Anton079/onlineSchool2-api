namespace online_school.Auth.Services
{
    public interface IRolePermissionResolver
    {
        IReadOnlyCollection<string> GetPermissions(string role);
    }
}
