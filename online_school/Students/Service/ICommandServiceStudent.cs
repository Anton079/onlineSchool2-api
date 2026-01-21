using online_school.Books.Dto;
using online_school.Enrolments.Dto;
using online_school.Students.Dto;

namespace online_school.Students.Service
{
    public interface ICommandServiceStudent
    {
        Task<StudentResponse> CreateAsync(StudentRequest request);
        Task<StudentResponse> UpdateStudentAsync(int id, StudentUpdateRequest request);
        Task<bool> DeleteStudentAsync(int id);

        Task<BookResponse> AddBookAsync(BookRequest request);
        Task<BookResponse> UpdateBookAsync(int studentId, int bookId, BookUpdateRequest request);
        Task<bool> DeleteBookAsync(int studentId, int bookId);

        Task<EnrolmentResponse> CreateEnrolmentAsync(EnrolmentRequest request);
        Task<EnrolmentResponse> UpdateEnrolmentAsync(EnrolmentUpdateRequest request);
        Task<bool> DeleteEnrolmentAsync(int studentId, int courseId);
    }
}
