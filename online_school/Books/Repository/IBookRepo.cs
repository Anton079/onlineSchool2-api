using online_school.Books.Dto;

namespace online_school.Books.Repository
{
    public interface IBookRepo
    {
        Task<List<BookResponse>> GetAllBooksAsync();
        Task<List<BookResponse>> GetBooksByStudentIdAsync(int studentId);
    }
}
