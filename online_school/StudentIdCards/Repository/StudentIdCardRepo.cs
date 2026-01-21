using AutoMapper;
using Microsoft.EntityFrameworkCore;
using online_school.Data;
using online_school.StudentIdCards.Dto;
using online_school.StudentIdCards.Models;

namespace online_school.StudentIdCards.Repository
{
    public class StudentIdCardRepo : IStudentIdCardRepo
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;

        public StudentIdCardRepo(AppDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<StudentIdCardResponse?> GetByStudentIdAsync(int studentId)
        {
            var card = await _db.StudentIdCards.FirstOrDefaultAsync(c => c.StundetId == studentId);
            if (card == null) return null;

            return _mapper.Map<StudentIdCardResponse>(card);
        }

        public async Task<StudentIdCardResponse?> GetByIdAsync(int id)
        {
            var card = await _db.StudentIdCards.FirstOrDefaultAsync(c => c.Id == id);
            if (card == null) return null;

            return _mapper.Map<StudentIdCardResponse>(card);
        }

        public async Task<bool> CardNumberExistsAsync(string cardNumber)
        {
            return await _db.StudentIdCards.AnyAsync(c => c.CardNumber.ToLower() == cardNumber.ToLower());
        }

        public async Task<bool> StudentHasCardAsync(int studentId)
        {
            return await _db.StudentIdCards.AnyAsync(c => c.StundetId == studentId);
        }

        public async Task<StudentIdCardResponse> CreateAsync(StudentIdCardRequest request)
        {
            var card = _mapper.Map<StudetIdCard>(request);
            _db.StudentIdCards.Add(card);
            await _db.SaveChangesAsync();

            return _mapper.Map<StudentIdCardResponse>(card);
        }

        public async Task<StudentIdCardResponse?> UpdateAsync(int id, StudentIdCardUpdateRequest request)
        {
            var card = await _db.StudentIdCards.FirstOrDefaultAsync(c => c.Id == id);
            if (card == null) return null;

            _mapper.Map(request, card);
            await _db.SaveChangesAsync();

            return _mapper.Map<StudentIdCardResponse>(card);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var card = await _db.StudentIdCards.FirstOrDefaultAsync(c => c.Id == id);
            if (card == null) return false;

            _db.StudentIdCards.Remove(card);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
