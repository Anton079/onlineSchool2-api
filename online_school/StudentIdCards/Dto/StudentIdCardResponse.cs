namespace online_school.StudentIdCards.Dto
{
    public class StudentIdCardResponse
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string CardNumber { get; set; } = default!;
    }
}
