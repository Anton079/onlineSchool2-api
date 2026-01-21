using online_school.Enrolments.Dto;
using online_school.Enrolments.Repository;

namespace online_school.Enrolments.Service
{
    public class QueryServiceEnrolment : IQueryServiceEnrolment
    {
        private readonly IEnrolmentRepo _repo;

        public QueryServiceEnrolment(IEnrolmentRepo repo)
        {
            _repo = repo;
        }

        public Task<List<EnrolmentResponse>> GetAllAsync() => _repo.GetAllEnrolmentsAsync();

        public Task<List<EnrolmentResponse>> GetByStudentIdAsync(int studentId)
            => _repo.GetEnrolmentsByStudentIdAsync(studentId);
    }
}
