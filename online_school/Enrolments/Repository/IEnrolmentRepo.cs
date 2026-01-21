using online_school.Enrolments.Dto;

namespace online_school.Enrolments.Repository
{
    public interface IEnrolmentRepo
    {
        Task<List<EnrolmentResponse>> GetAllEnrolmentsAsync();
        Task<List<EnrolmentResponse>> GetEnrolmentsByStudentIdAsync(int studentId);
    }
}
