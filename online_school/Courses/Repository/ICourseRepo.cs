using online_school.Courses.Dto;
using online_school.Courses.Models;

namespace online_school.Courses.Repository
{
    public interface ICourseRepo
    {
        Task<List<CourseResponse>> GetAllAsync();
        Task<List<CourseResponse>> GetCourseByDepartmentAsync(string department);
        Task<CourseResponse?> GetCourseByIdAsync(int id);

        Task<CourseResponse> AddCourseAsync(CourseRequest request);
        Task<CourseResponse?> UpdateCourseAsync(int id, CourseUpdateRequest request);
        Task<bool> DeleteCourseAsync(int id);
    }
}
