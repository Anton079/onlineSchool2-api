using online_school.StudentIdCards.Dto;

namespace online_school.StudentIdCards.Service
{
    public interface ICommandServiceStudentIdCard
    {
        Task<StudentIdCardResponse> CreateAsync(StudentIdCardRequest request);
        Task<StudentIdCardResponse> UpdateAsync(int id, StudentIdCardUpdateRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
