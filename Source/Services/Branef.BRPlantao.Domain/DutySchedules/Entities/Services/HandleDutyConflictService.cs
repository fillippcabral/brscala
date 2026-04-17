using Branef.BRPlantao.Domain.Institutions.ValueObjects;
using Conecti.Common.Exceptions;

namespace Branef.BRPlantao.Domain.DutySchedules.Entities.Services
{
    public interface IHandleDutyConflictService
    {
        Task ValidateDoctorAvailabilityAsync(
            Guid institutionId,
            string userDoctorId,
            DateTime targetDate,
            HourRange candidateShiftHours,
            Guid? ignoreDutyId = null);
    }

    public class HandleDutyConflictService(IDutyScheduleRepository dutyScheduleRepository) : IHandleDutyConflictService
    {
        private readonly IDutyScheduleRepository _dutyScheduleRepository = dutyScheduleRepository;

        public async Task ValidateDoctorAvailabilityAsync(
            Guid institutionId,
            string userDoctorId,
            DateTime targetDate,
            HourRange candidateShiftHours,
            Guid? ignoreDutyId = null)
        {
            var searchStart = targetDate.AddDays(-1);
            var searchEnd = targetDate.AddDays(1);

            var assignedDuties = await _dutyScheduleRepository.GetAssignedDutiesByDoctorAsync(
                institutionId, userDoctorId, searchStart, searchEnd);

            var candidateStart = targetDate.Date.Add(candidateShiftHours.Start);
            var candidateEnd = targetDate.Date.Add(candidateShiftHours.End);

            if (candidateShiftHours.End <= candidateShiftHours.Start)
                candidateEnd = candidateEnd.AddDays(1);

            foreach (var assignment in assignedDuties)
            {
                if (assignment.DutyId == ignoreDutyId)
                    continue;

                var existingStart = assignment.ExecutionDate.Date.Add(assignment.Hours.Start);
                var existingEnd = assignment.ExecutionDate.Date.Add(assignment.Hours.End);

                if (assignment.Hours.End <= assignment.Hours.Start)
                    existingEnd = existingEnd.AddDays(1);

                if (candidateStart < existingEnd && existingStart < candidateEnd)
                    throw new BusinessException("Duty.DoctorConflict",
                        "Choque de horário! O médico já está escalado em outro setor desta unidade.");
            }
        }
    }
}
