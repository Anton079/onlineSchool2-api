using online_school.Courses.Dto;
using online_school.Courses.Exceptions;
using online_school.Courses.Repository;
using online_school.System;

namespace online_school.Courses.Service
{
    public class CommandServiceCourse : ICommandServiceCourse
    {
        private readonly ICourseRepo _repo;

        public CommandServiceCourse(ICourseRepo repo)
        {
            _repo = repo;
        }

        public async Task<CourseResponse> AddCourseAsync(CourseRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name)) throw new Exception(ExceptionMessage.InvalidCourseName);
            if (string.IsNullOrWhiteSpace(request.Department)) throw new Exception(ExceptionMessage.InvalidDepartment);

            return await _repo.AddCourseAsync(request);
        }

        public async Task<CourseResponse> UpdateCourseAsync(int id, CourseUpdateRequest request)
        {
            if (request.Name != null && string.IsNullOrWhiteSpace(request.Name)) throw new Exception(ExceptionMessage.InvalidCourseName);
            if (request.Department != null && string.IsNullOrWhiteSpace(request.Department)) throw new Exception(ExceptionMessage.InvalidDepartment);

            var updated = await _repo.UpdateCourseAsync(id, request);
            if (updated == null) throw new CourseNotFoundException();

            return updated;
        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            var ok = await _repo.DeleteCourseAsync(id);
            if (!ok) throw new CourseNotFoundException();

            return true;
        }
    }
}
