using online_school.Enrolments.Dto;

namespace online_school.Enrolments.Service
{
    public interface IQueryServiceEnrolment
    {
        Task<List<EnrolmentResponse>> GetAllAsync();
        Task<List<EnrolmentResponse>> GetByStudentIdAsync(int studentId);
    }
}
