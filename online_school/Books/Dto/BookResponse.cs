namespace online_school.Books.Dto
{
    public class BookResponse
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string BookName { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
    }
}
