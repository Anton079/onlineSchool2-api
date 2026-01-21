using online_school.Books.Dto;
using online_school.Enrolments.Dto;
using online_school.Students.Dto;

namespace online_school.Students.Repository
{
    public interface IStudentRepo
    {
        Task<List<StudentResponse>> GetAllAsync();
        Task<StudentResponse?> FindByIdAsync(int id);

        Task<StudentResponse> CreateStudentAsync(StudentRequest request);
        Task<StudentResponse?> UpdateStudentAsync(int id, StudentUpdateRequest request);
        Task<bool> DeleteStudentAsync(int id);

        Task<BookResponse> AddBookAsync(BookRequest request);
        Task<BookResponse?> UpdateBookAsync(int studentId, int bookId, BookUpdateRequest request);
        Task<bool> DeleteBookAsync(int studentId, int bookId);

        Task<bool> EnrolmentExistsAsync(int studentId, int courseId);
        Task<EnrolmentResponse> CreateEnrolmentAsync(EnrolmentRequest request);
        Task<EnrolmentResponse?> FindEnrolmentAsync(int studentId, int courseId);
        Task<bool> DeleteEnrolmentAsync(int studentId, int courseId);
        Task<EnrolmentResponse> UpdateEnrolmentAsync(EnrolmentUpdateRequest request);
    }
}
