using online_school.StudentIdCards.Dto;

namespace online_school.StudentIdCards.Repository
{
    public interface IStudentIdCardRepo
    {
        Task<StudentIdCardResponse?> GetByStudentIdAsync(int studentId);
        Task<StudentIdCardResponse?> GetByIdAsync(int id);

        Task<StudentIdCardResponse> CreateAsync(StudentIdCardRequest request);
        Task<StudentIdCardResponse?> UpdateAsync(int id, StudentIdCardUpdateRequest request);
        Task<bool> DeleteAsync(int id);

        Task<bool> CardNumberExistsAsync(string cardNumber);
        Task<bool> StudentHasCardAsync(int studentId);
    }
}
