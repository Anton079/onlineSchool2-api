namespace online_school.Students.Dto
{
    public class StudentResponse
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;

        public int Age { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
