using online_school.Books.Dto;
using online_school.Books.Repository;

namespace online_school.Books.Service
{
    public class QueryServiceBook : IQueryServiceBook
    {
        private readonly IBookRepo _repo;

        public QueryServiceBook(IBookRepo repo)
        {
            _repo = repo;
        }

        public Task<List<BookResponse>> GetAllBooksAsync() => _repo.GetAllBooksAsync();

        public Task<List<BookResponse>> GetBooksByStudentIdAsync(int studentId)
            => _repo.GetBooksByStudentIdAsync(studentId);
    }
}
