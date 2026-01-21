namespace online_school.StudentIdCards.Dto
{
    public class StudentIdCardRequest
    {
        public int StudentId { get; set; }
        public string CardNumber { get; set; } = default!;
    }
}
