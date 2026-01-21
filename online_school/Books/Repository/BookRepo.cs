using AutoMapper;
using Microsoft.EntityFrameworkCore;
using online_school.Books.Dto;
using online_school.Data;

namespace online_school.Books.Repository
{
    public class BookRepo : IBookRepo
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;

        public BookRepo(AppDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<List<BookResponse>> GetAllBooksAsync()
        {
            var books = await _db.Books.ToListAsync();
            return _mapper.Map<List<BookResponse>>(books);
        }

        public async Task<List<BookResponse>> GetBooksByStudentIdAsync(int studentId)
        {
            var books = await _db.Books.Where(b => b.StudentId == studentId).ToListAsync();
            return _mapper.Map<List<BookResponse>>(books);
        }
    }
}
