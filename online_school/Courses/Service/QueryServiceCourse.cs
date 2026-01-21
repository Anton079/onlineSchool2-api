using online_school.Courses.Dto;
using online_school.Courses.Exceptions;
using online_school.Courses.Repository;

namespace online_school.Courses.Service
{
    public class QueryServiceCourse : IQueryServiceCourse
    {
        private readonly ICourseRepo _repo;

        public QueryServiceCourse(ICourseRepo repo)
        {
            _repo = repo;
        }

        public Task<List<CourseResponse>> GetAllAsync() => _repo.GetAllAsync();

        public async Task<CourseResponse> GetByIdAsync(int id)
        {
            var course = await _repo.GetCourseByIdAsync(id);
            if (course == null) throw new CourseNotFoundException();
            return course;
        }

        public Task<List<CourseResponse>> GetByDepartmentAsync(string department)
            => _repo.GetCourseByDepartmentAsync(department);
    }
}
