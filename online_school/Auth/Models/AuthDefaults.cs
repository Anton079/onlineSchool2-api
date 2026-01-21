namespace online_school.Auth.Models
{
    public class AuthDefaults
    {
        public IList<DefaultUser> Users { get; set; } = new List<DefaultUser>();
    }

    public class DefaultUser
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = SystemRoles.Student;
        public string? DisplayName { get; set; }
    }
}
