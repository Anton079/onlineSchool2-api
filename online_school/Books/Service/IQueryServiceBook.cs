using online_school.Books.Dto;

namespace online_school.Books.Service
{
    public interface IQueryServiceBook
    {
        Task<List<BookResponse>> GetAllBooksAsync();
        Task<List<BookResponse>> GetBooksByStudentIdAsync(int studentId);
    }
}
