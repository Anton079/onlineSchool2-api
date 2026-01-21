using online_school.Books.Dto;
using online_school.Books.Exceptions;
using online_school.Courses.Exceptions;
using online_school.Enrolments.Dto;
using online_school.Enrolments.Exceptions;
using online_school.Students.Dto;
using online_school.Students.Exceptions;
using online_school.Students.Repository;
using online_school.System;

namespace online_school.Students.Service
{
    public class CommandServiceStudent : ICommandServiceStudent
    {
        private readonly IStudentRepo _repo;

        public CommandServiceStudent(IStudentRepo repo)
        {
            _repo = repo;
        }

        public async Task<StudentResponse> CreateAsync(StudentRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FirstName)) throw new Exception(ExceptionMessage.InvalidName);
            if (string.IsNullOrWhiteSpace(request.LastName)) throw new Exception(ExceptionMessage.InvalidName);
            if (string.IsNullOrWhiteSpace(request.Email)) throw new Exception(ExceptionMessage.InvalidEmail);
            if (string.IsNullOrWhiteSpace(request.Password)) throw new Exception(ExceptionMessage.InvalidPassword);

            return await _repo.CreateStudentAsync(request);
        }

        public async Task<StudentResponse> UpdateStudentAsync(int id, StudentUpdateRequest request)
        {
            if (request.FirstName != null && string.IsNullOrWhiteSpace(request.FirstName)) throw new Exception(ExceptionMessage.InvalidName);
            if (request.LastName != null && string.IsNullOrWhiteSpace(request.LastName)) throw new Exception(ExceptionMessage.InvalidName);
            if (request.Email != null && string.IsNullOrWhiteSpace(request.Email)) throw new Exception(ExceptionMessage.InvalidEmail);
            if (request.Password != null && string.IsNullOrWhiteSpace(request.Password)) throw new Exception(ExceptionMessage.InvalidPassword);

            var updated = await _repo.UpdateStudentAsync(id, request);
            if (updated == null) throw new StudentNotFoundException();

            return updated;
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            var ok = await _repo.DeleteStudentAsync(id);
            if (!ok) throw new StudentNotFoundException();
            return true;
        }

        // Books
        public async Task<BookResponse> AddBookAsync(BookRequest request)
        {
            if (request.StudentId <= 0) throw new StudentNotFoundException();
            if (string.IsNullOrWhiteSpace(request.BookName)) throw new Exception(ExceptionMessage.InvalidBookName);

            var student = await _repo.FindByIdAsync(request.StudentId);
            if (student == null) throw new StudentNotFoundException();

            return await _repo.AddBookAsync(request);
        }

        public async Task<BookResponse> UpdateBookAsync(int studentId, int bookId, BookUpdateRequest request)
        {
            if (request.BookName != null && string.IsNullOrWhiteSpace(request.BookName))
                throw new Exception(ExceptionMessage.InvalidBookName);

            var student = await _repo.FindByIdAsync(studentId);
            if (student == null) throw new StudentNotFoundException();

            var updated = await _repo.UpdateBookAsync(studentId, bookId, request);
            if (updated == null) throw new BookNotFoundException();

            return updated;
        }

        public async Task<bool> DeleteBookAsync(int studentId, int bookId)
        {
            var student = await _repo.FindByIdAsync(studentId);
            if (student == null) throw new StudentNotFoundException();

            var ok = await _repo.DeleteBookAsync(studentId, bookId);
            if (!ok) throw new BookNotFoundException();

            return true;
        }

        // Enrolments
        public async Task<EnrolmentResponse> CreateEnrolmentAsync(EnrolmentRequest request)
        {
            if (request.StudentId <= 0) throw new StudentNotFoundException();
            if (request.CourseId <= 0) throw new CourseNotFoundException();

            var student = await _repo.FindByIdAsync(request.StudentId);
            if (student == null) throw new StudentNotFoundException();

            var exists = await _repo.EnrolmentExistsAsync(request.StudentId, request.CourseId);
            if (exists) throw new EnrolmentAlreadyExistsException();

            return await _repo.CreateEnrolmentAsync(request);
        }

        public async Task<EnrolmentResponse> UpdateEnrolmentAsync(EnrolmentUpdateRequest request)
        {
            if (request.StudentId <= 0) throw new StudentNotFoundException();
            if (request.OldCourseId <= 0 || request.NewCourseId <= 0) throw new CourseNotFoundException();

            var student = await _repo.FindByIdAsync(request.StudentId);
            if (student == null) throw new StudentNotFoundException();

            var existing = await _repo.FindEnrolmentAsync(request.StudentId, request.OldCourseId);
            if (existing == null) throw new EnrolmentNotFoundException();

            var already = await _repo.EnrolmentExistsAsync(request.StudentId, request.NewCourseId);
            if (already) throw new EnrolmentAlreadyExistsException();

            return await _repo.UpdateEnrolmentAsync(request);
        }

        public async Task<bool> DeleteEnrolmentAsync(int studentId, int courseId)
        {
            var existing = await _repo.FindEnrolmentAsync(studentId, courseId);
            if (existing == null) throw new EnrolmentNotFoundException();

            var ok = await _repo.DeleteEnrolmentAsync(studentId, courseId);
            if (!ok) throw new EnrolmentNotFoundException();

            return true;
        }
    }
}
