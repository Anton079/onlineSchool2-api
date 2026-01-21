using AutoMapper;
using Microsoft.EntityFrameworkCore;
using online_school.Books.Dto;
using online_school.Books.Models;
using online_school.Courses.Models;
using online_school.Data;
using online_school.Enrolments.Dto;
using online_school.Enrolments.Models;
using online_school.Students.Dto;
using online_school.Students.Models;

namespace online_school.Students.Repository
{
    public class StudentRepo : IStudentRepo
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;

        public StudentRepo(AppDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<List<StudentResponse>> GetAllAsync()
        {
            var students = await _db.Students.ToListAsync();
            return _mapper.Map<List<StudentResponse>>(students);
        }

        public async Task<StudentResponse?> FindByIdAsync(int id)
        {
            var student = await _db.Students.FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return null;

            return _mapper.Map<StudentResponse>(student);
        }

        public async Task<StudentResponse> CreateStudentAsync(StudentRequest request)
        {
            var student = _mapper.Map<Student>(request);
            student.CreatedAt = DateTime.UtcNow;

            _db.Students.Add(student);
            await _db.SaveChangesAsync();

            return _mapper.Map<StudentResponse>(student);
        }

        public async Task<StudentResponse?> UpdateStudentAsync(int id, StudentUpdateRequest request)
        {
            var student = await _db.Students.FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return null;

            _mapper.Map(request, student);
            await _db.SaveChangesAsync();

            return _mapper.Map<StudentResponse>(student);
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            var student = await _db.Students.FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return false;

            var books = await _db.Books.Where(b => b.StudentId == id).ToListAsync();
            _db.Books.RemoveRange(books);

            var enrolments = await _db.Enrolments.Where(e => e.StudentId == id).ToListAsync();
            _db.Enrolments.RemoveRange(enrolments);

            var card = await _db.StudentIdCards.FirstOrDefaultAsync(c => c.StundetId == id);
            if (card != null) _db.StudentIdCards.Remove(card);

            _db.Students.Remove(student);
            await _db.SaveChangesAsync();

            return true;
        }

        // Books
        public async Task<BookResponse> AddBookAsync(BookRequest request)
        {
            var studentExists = await _db.Students.AnyAsync(s => s.Id == request.StudentId);
            if (!studentExists)
                throw new Exception("Student not found");

            var book = _mapper.Map<Book>(request);
            book.CreatedAt = DateTime.UtcNow;

            _db.Books.Add(book);
            await _db.SaveChangesAsync();

            return _mapper.Map<BookResponse>(book);
        }

        public async Task<BookResponse?> UpdateBookAsync(int studentId, int bookId, BookUpdateRequest request)
        {
            var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == bookId && b.StudentId == studentId);
            if (book == null) return null;

            _mapper.Map(request, book);
            await _db.SaveChangesAsync();

            return _mapper.Map<BookResponse>(book);
        }

        public async Task<bool> DeleteBookAsync(int studentId, int bookId)
        {
            var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == bookId && b.StudentId == studentId);
            if (book == null) return false;

            _db.Books.Remove(book);
            await _db.SaveChangesAsync();

            return true;
        }

        // Enrolments
        public async Task<bool> EnrolmentExistsAsync(int studentId, int courseId)
        {
            return await _db.Enrolments.AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId);
        }

        public async Task<EnrolmentResponse> CreateEnrolmentAsync(EnrolmentRequest request)
        {
            var enrol = _mapper.Map<Enrolment>(request);
            enrol.CreatedAt = DateTime.UtcNow;

            _db.Enrolments.Add(enrol);
            await _db.SaveChangesAsync();

            return _mapper.Map<EnrolmentResponse>(enrol);
        }

        public async Task<EnrolmentResponse?> FindEnrolmentAsync(int studentId, int courseId)
        {
            var enrol = await _db.Enrolments.FirstOrDefaultAsync(e => e.StudentId == studentId && e.CourseId == courseId);
            if (enrol == null) return null;

            return _mapper.Map<EnrolmentResponse>(enrol);
        }

        public async Task<bool> DeleteEnrolmentAsync(int studentId, int courseId)
        {
            var enrol = await _db.Enrolments.FirstOrDefaultAsync(e => e.StudentId == studentId && e.CourseId == courseId);
            if (enrol == null) return false;

            _db.Enrolments.Remove(enrol);
            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<EnrolmentResponse> UpdateEnrolmentAsync(EnrolmentUpdateRequest request)
        {
            var existing = await _db.Enrolments
                .FirstOrDefaultAsync(e => e.StudentId == request.StudentId && e.CourseId == request.OldCourseId);

            if (existing == null)
                throw new Exception("Enrolment not found");

            var createdAt = existing.CreatedAt;

            _db.Enrolments.Remove(existing);

            var newEnrol = new Enrolment
            {
                StudentId = request.StudentId,
                CourseId = request.NewCourseId,
                CreatedAt = createdAt
            };

            _db.Enrolments.Add(newEnrol);
            await _db.SaveChangesAsync();

            return _mapper.Map<EnrolmentResponse>(newEnrol);
        }
    }
}
