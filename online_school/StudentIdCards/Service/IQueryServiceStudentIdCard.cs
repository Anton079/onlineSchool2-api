using online_school.StudentIdCards.Dto;

namespace online_school.StudentIdCards.Service
{
    public interface IQueryServiceStudentIdCard
    {
        Task<StudentIdCardResponse> GetByIdAsync(int id);
        Task<StudentIdCardResponse> GetByStudentIdAsync(int studentId);
    }
}
