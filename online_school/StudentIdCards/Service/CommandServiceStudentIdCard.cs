using online_school.Students.Exceptions;
using online_school.Students.Repository;
using online_school.StudentIdCards.Dto;
using online_school.StudentIdCards.Exceptions;
using online_school.StudentIdCards.Repository;
using online_school.System;

namespace online_school.StudentIdCards.Service
{
    public class CommandServiceStudentIdCard : ICommandServiceStudentIdCard
    {
        private readonly IStudentIdCardRepo _repo;
        private readonly IStudentRepo _studentRepo;

        public CommandServiceStudentIdCard(IStudentIdCardRepo repo, IStudentRepo studentRepo)
        {
            _repo = repo;
            _studentRepo = studentRepo;
        }

        public async Task<StudentIdCardResponse> CreateAsync(StudentIdCardRequest request)
        {
            if (request.StudentId <= 0) throw new StudentNotFoundException();
            if (string.IsNullOrWhiteSpace(request.CardNumber)) throw new Exception(ExceptionMessage.CardNumberAlreadyExists);

            var student = await _studentRepo.FindByIdAsync(request.StudentId);
            if (student == null) throw new StudentNotFoundException();

            if (await _repo.StudentHasCardAsync(request.StudentId))
                throw new StudentIdCardAlreadyExistsException();

            if (await _repo.CardNumberExistsAsync(request.CardNumber))
                throw new CardNumberAlreadyExistsException();

            return await _repo.CreateAsync(request);
        }

        public async Task<StudentIdCardResponse> UpdateAsync(int id, StudentIdCardUpdateRequest request)
        {
            if (request.StudentId.HasValue && request.StudentId.Value <= 0) throw new StudentNotFoundException();
            if (request.CardNumber != null && string.IsNullOrWhiteSpace(request.CardNumber))
                throw new Exception(ExceptionMessage.CardNumberAlreadyExists);

            if (request.StudentId.HasValue)
            {
                var student = await _studentRepo.FindByIdAsync(request.StudentId.Value);
                if (student == null) throw new StudentNotFoundException();
            }

            if (request.CardNumber != null && await _repo.CardNumberExistsAsync(request.CardNumber))
                throw new CardNumberAlreadyExistsException();

            var updated = await _repo.UpdateAsync(id, request);
            if (updated == null) throw new StudentIdCardNotFoundException();

            return updated;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var ok = await _repo.DeleteAsync(id);
            if (!ok) throw new StudentIdCardNotFoundException();

            return true;
        }
    }
}
