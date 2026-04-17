using Conecti.Common.Exceptions;

namespace Branef.BRPlantao.Domain.DutySchedules.Services
{
    public interface IValidateDoctorCommitmentsService
    {
        Task ExecuteAsync(Guid institutionId, string userDoctorId);
    }

    public class ValidateDoctorCommitmentsService(
        IDutyScheduleRepository dutyScheduleRepository) : IValidateDoctorCommitmentsService
    {
        private readonly IDutyScheduleRepository _dutyScheduleRepository = dutyScheduleRepository;

        public async Task ExecuteAsync(Guid institutionId, string userDoctorId)
        {
            var searchStart = DateTime.Today.AddDays(-1);
            var searchEnd = DateTime.Today.AddYears(1);

            var duties = await _dutyScheduleRepository.GetAssignedDutiesByDoctorAsync(
                institutionId,
                userDoctorId,
                searchStart,
                searchEnd);

            var hasCommitments = duties.Any(d =>
            {
                var dutyEnd = d.ExecutionDate.Date.Add(d.Hours.End);

                if (d.Hours.End <= d.Hours.Start)
                    dutyEnd = dutyEnd.AddDays(1);

                return dutyEnd > DateTime.Now;
            });

            if (hasCommitments)
                throw new BusinessException("Doctor.HasCommitments", "Médico possui plantões em andamento ou futuros nesta instituição.");
        }
    }
}