using Branef.BRPlantao.Domain.DutyAnnouncements.Events;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.Domain.DutySchedules.Entities.Services;
using Conecti.Cqrs.Events;
using Conecti.Data;

namespace Branef.BRPlantao.Application.Duties.Services;

public interface IAssignDutyByDayDoctorService
{
    Task ExecuteAsync(Guid scheduleId, Guid dutyId, string userDoctorId);
}

public class AssignDutyByDayDoctorService(
    IDutyScheduleRepository dutyScheduleRepository,
    IFetchDutyContextService fetchDutyContextService,
    IUnitOfWorkFactory unitOfWorkFactory,
    IHandleDutyConflictService handleDutyConflictService,
    IEventBus eventBus) : IAssignDutyByDayDoctorService
{
    private readonly IDutyScheduleRepository _dutyScheduleRepository = dutyScheduleRepository;
    private readonly IFetchDutyContextService _fetchDutyContextService = fetchDutyContextService;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly IHandleDutyConflictService _handleDutyConflictService = handleDutyConflictService;
    private readonly IEventBus _eventBus = eventBus;

    public async Task ExecuteAsync(Guid scheduleId, Guid dutyId, string userDoctorId)
    {
        var context = await _fetchDutyContextService.ExecuteAsync(scheduleId, dutyId, userDoctorId);

        var doctorSpecialtyIds = context.UserDoctor.ProfessionalRecords?.Select(dpr => dpr.SpecialtyId) ?? [];

        context.Duty.EnsureNotBlocked();

        context.Duty.EnsureNotStarted(context.Shift.Hours.Start);

        context.DutyDefinition.EnsureDoctorSpecialtyMatch(doctorSpecialtyIds);

        context.DutyDefinition.EnsureIsActive();

        await _handleDutyConflictService.ValidateDoctorAvailabilityAsync(
            context.DutyDefinition.InstitutionId,
            context.UserDoctor.Id,
            context.Duty.ExecutionDate,
            context.Shift.Hours,
            context.Duty.Id);

        using var unitOfWork = _unitOfWorkFactory.Get(true);

        context.Duty.AssignByDayDoctor(userDoctorId);
        await _dutyScheduleRepository.UpdateAsync(context.Schedule);

        unitOfWork.Complete();

        await _eventBus.PublishAsync(new DutyAnnoucentmentClosedEvent(context.Duty.Id));
    }
}
