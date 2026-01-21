using AutoMapper;
using Microsoft.EntityFrameworkCore;
using online_school.Data;
using online_school.Enrolments.Dto;

namespace online_school.Enrolments.Repository
{
    public class EnrolmentRepo : IEnrolmentRepo
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;

        public EnrolmentRepo(AppDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<List<EnrolmentResponse>> GetAllEnrolmentsAsync()
        {
            var enrolments = await _db.Enrolments.ToListAsync();
            return _mapper.Map<List<EnrolmentResponse>>(enrolments);
        }

        public async Task<List<EnrolmentResponse>> GetEnrolmentsByStudentIdAsync(int studentId)
        {
            var enrolments = await _db.Enrolments.Where(e => e.StudentId == studentId).ToListAsync();
            return _mapper.Map<List<EnrolmentResponse>>(enrolments);
        }
    }
}
