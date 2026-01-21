namespace online_school.Auth.Models
{
    public class RolePermissionsOptions
    {
        public Dictionary<string, string[]> Permissions { get; set; } = new();
    }
}
