using online_school.Students.Dto;

namespace online_school.Students.Service
{
    public interface IQueryServiceStudent
    {
        Task<List<StudentResponse>> GetAllAsync();
        Task<StudentResponse> GetByIdAsync(int id);
    }
}
