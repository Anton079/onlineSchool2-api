using online_school.Courses.Dto;

namespace online_school.Courses.Service
{
    public interface IQueryServiceCourse
    {
        Task<List<CourseResponse>> GetAllAsync();
        Task<CourseResponse> GetByIdAsync(int id);
        Task<List<CourseResponse>> GetByDepartmentAsync(string department);
    }
}
