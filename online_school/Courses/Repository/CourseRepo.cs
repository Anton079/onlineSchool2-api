using AutoMapper;
using Microsoft.EntityFrameworkCore;
using online_school.Courses.Dto;
using online_school.Courses.Models;
using online_school.Data;

namespace online_school.Courses.Repository
{
    public class CourseRepo : ICourseRepo
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;

        public CourseRepo(AppDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<List<CourseResponse>> GetAllAsync()
        {
            var courses = await _db.Courses.ToListAsync();
            return _mapper.Map<List<CourseResponse>>(courses);
        }

        public async Task<List<CourseResponse>> GetCourseByDepartmentAsync(string department)
        {
            var courses = await _db.Courses
                .Where(c => c.Department.ToLower() == department.ToLower())
                .ToListAsync();

            return _mapper.Map<List<CourseResponse>>(courses);
        }

        public async Task<CourseResponse?> GetCourseByIdAsync(int id)
        {
            var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == id);
            if (course == null) return null;

            return _mapper.Map<CourseResponse>(course);
        }

        public async Task<CourseResponse> AddCourseAsync(CourseRequest request)
        {
            var course = _mapper.Map<Course>(request);

            _db.Courses.Add(course);
            await _db.SaveChangesAsync();

            return _mapper.Map<CourseResponse>(course);
        }

        public async Task<CourseResponse?> UpdateCourseAsync(int id, CourseUpdateRequest request)
        {
            var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == id);
            if (course == null) return null;

            _mapper.Map(request, course);
            await _db.SaveChangesAsync();

            return _mapper.Map<CourseResponse>(course);
        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == id);
            if (course == null) return false;

            var enrolments = await _db.Enrolments.Where(e => e.CourseId == id).ToListAsync();
            _db.Enrolments.RemoveRange(enrolments);

            _db.Courses.Remove(course);
            await _db.SaveChangesAsync();

            return true;
        }
    }
}
