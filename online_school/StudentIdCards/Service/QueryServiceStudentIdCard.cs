using online_school.StudentIdCards.Dto;
using online_school.StudentIdCards.Exceptions;
using online_school.StudentIdCards.Repository;

namespace online_school.StudentIdCards.Service
{
    public class QueryServiceStudentIdCard : IQueryServiceStudentIdCard
    {
        private readonly IStudentIdCardRepo _repo;

        public QueryServiceStudentIdCard(IStudentIdCardRepo repo)
        {
            _repo = repo;
        }

        public async Task<StudentIdCardResponse> GetByIdAsync(int id)
        {
            var card = await _repo.GetByIdAsync(id);
            if (card == null) throw new StudentIdCardNotFoundException();
            return card;
        }

        public async Task<StudentIdCardResponse> GetByStudentIdAsync(int studentId)
        {
            var card = await _repo.GetByStudentIdAsync(studentId);
            if (card == null) throw new StudentIdCardNotFoundException();
            return card;
        }
    }
}
