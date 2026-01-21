using online_school.Students.Dto;
using online_school.Students.Exceptions;
using online_school.Students.Repository;

namespace online_school.Students.Service
{
    public class QueryServiceStudent : IQueryServiceStudent
    {
        private readonly IStudentRepo _repo;

        public QueryServiceStudent(IStudentRepo repo)
        {
            _repo = repo;
        }

        public Task<List<StudentResponse>> GetAllAsync()
        {
            return _repo.GetAllAsync();
        }

        public async Task<StudentResponse> GetByIdAsync(int id)
        {
            var student = await _repo.FindByIdAsync(id);
            if (student == null) throw new StudentNotFoundException();

            return student;
        }
    }
}
