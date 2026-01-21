using online_school.Courses.Dto;

namespace online_school.Courses.Service
{
    public interface ICommandServiceCourse
    {
        Task<CourseResponse> AddCourseAsync(CourseRequest request);
        Task<CourseResponse> UpdateCourseAsync(int id, CourseUpdateRequest request);
        Task<bool> DeleteCourseAsync(int id);
    }
}
