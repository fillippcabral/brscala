using Branef.BRPlantao.Application.Duties.CommandHandlers;
using Branef.BRPlantao.Application.Duties.Services;
using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Branef.BRPlantao.Domain.DutyRecurrences;
using Branef.BRPlantao.Domain.DutyRecurrences.Events;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.Domain.DutySchedules.Entities;
using Branef.BRPlantao.Domain.Institutions.Entities;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Events;
using Conecti.Data;
using Moq;

namespace Branef.BRPlantao.Application.Tests.Duties
{
    public class UnassignDutiesDoctorCommandHandlerTests
    {
        private readonly Mock<IDutyScheduleRepository> _scheduleRepoMock;
        private readonly Mock<IFetchDutyContextService> _fetchDutyContextMock;
        private readonly Mock<IDutyRecurrenceRepository> _recurrenceRepoMock;
        private readonly Mock<IUnitOfWorkFactory> _uowFactoryMock;
        private readonly Mock<IEventBus> _eventBusMock;
        private readonly Mock<IUnitOfWork> _uowMock;
        private readonly UnassignDutiesDoctorCommandHandler _handler;

        public UnassignDutiesDoctorCommandHandlerTests()
        {
            _scheduleRepoMock = new Mock<IDutyScheduleRepository>();
            _fetchDutyContextMock = new Mock<IFetchDutyContextService>();
            _recurrenceRepoMock = new Mock<IDutyRecurrenceRepository>();
            _uowFactoryMock = new Mock<IUnitOfWorkFactory>();
            _eventBusMock = new Mock<IEventBus>();
            _uowMock = new Mock<IUnitOfWork>();

            _uowFactoryMock.Setup(x => x.Get(true, null)).Returns(_uowMock.Object);

            _handler = new UnassignDutiesDoctorCommandHandler(
                _scheduleRepoMock.Object,
                _fetchDutyContextMock.Object,
                _recurrenceRepoMock.Object,
                _uowFactoryMock.Object,
                _eventBusMock.Object
            );
        }

        [Fact]
        public async Task HandleAsync_WithValidData_ShouldUnassignDoctorAndCancelRecurrence()
        {
            // Arrange
            var (schedule, duty, definition, shift) = CreateTestData();
            var doctor = CreateTestDoctor();
            var recurrence = CreateTestRecurrence(definition.SectorId);
            duty.AssignByDayDoctor(doctor.Id);

            SetupMocks(schedule, definition, shift, duty, recurrence);

            var command = new UnassignDutiesDoctorCommand { DutyRecurrenceId = recurrence.Id };
            command.SetIds(schedule.Id, duty.Id);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            Assert.Null(duty.UserDoctorId);
            Assert.True(recurrence.Canceled);

            _scheduleRepoMock.Verify(r => r.UpdateAsync(schedule), Times.Once);
            _recurrenceRepoMock.Verify(r => r.UpdateAsync(recurrence), Times.Once);
            _uowMock.Verify(u => u.Complete(), Times.Once);
            _eventBusMock.Verify(e => e.PublishAsync(
                It.Is<DutyRecurrenceCanceledEvent>(evt =>
                    evt.Id == recurrence.Id &&
                    evt.SectorId == recurrence.SectorId),
                default), Times.Once);
        }

        [Fact]
        public async Task HandleAsync_WhenScheduleNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            _fetchDutyContextMock
                .Setup(f => f.ExecuteAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<string>()))
                .ThrowsAsync(new NotFoundException("Duty.ScheduleNotFound", "Escala não encontrada."));

            var command = new UnassignDutiesDoctorCommand { DutyRecurrenceId = Guid.NewGuid() };
            command.SetIds(Guid.NewGuid(), Guid.NewGuid());

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
        }

        [Fact]
        public async Task HandleAsync_WhenDutyNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            _fetchDutyContextMock
                .Setup(f => f.ExecuteAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<string>()))
                .ThrowsAsync(new NotFoundException("Duty.NotFound", "Plantão não encontrado."));

            var command = new UnassignDutiesDoctorCommand { DutyRecurrenceId = Guid.NewGuid() };
            command.SetIds(Guid.NewGuid(), Guid.NewGuid());

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
        }

        [Fact]
        public async Task HandleAsync_WhenDutyDefinitionNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            _fetchDutyContextMock
                .Setup(f => f.ExecuteAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<string>()))
                .ThrowsAsync(new NotFoundException("Duty.DefinitionNotFound", "Definição de plantão não encontrada."));

            var command = new UnassignDutiesDoctorCommand { DutyRecurrenceId = Guid.NewGuid() };
            command.SetIds(Guid.NewGuid(), Guid.NewGuid());

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
        }

        [Fact]
        public async Task HandleAsync_WhenShiftNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            _fetchDutyContextMock
                .Setup(f => f.ExecuteAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<string>()))
                .ThrowsAsync(new NotFoundException("Shift.NotFound", "Turno não encontrado."));

            var command = new UnassignDutiesDoctorCommand { DutyRecurrenceId = Guid.NewGuid() };
            command.SetIds(Guid.NewGuid(), Guid.NewGuid());

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
        }

        [Fact]
        public async Task HandleAsync_WhenRecurrenceNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            var (schedule, duty, definition, shift) = CreateTestData();
            var doctor = CreateTestDoctor();
            duty.AssignByDayDoctor(doctor.Id);

            SetupMocks(schedule, definition, shift, duty, null);

            var command = new UnassignDutiesDoctorCommand { DutyRecurrenceId = Guid.NewGuid() };
            command.SetIds(schedule.Id, duty.Id);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
        }

        [Fact]
        public async Task HandleAsync_WhenDutyIsBlocked_ShouldThrowBusinessException()
        {
            // Arrange
            var (schedule, duty, definition, shift) = CreateTestData();
            var doctor = CreateTestDoctor();
            var recurrence = CreateTestRecurrence(definition.SectorId);
            duty.AssignByDayDoctor(doctor.Id);
            duty.UpdateBlockedStatus(true);

            SetupMocks(schedule, definition, shift, duty, recurrence);

            var command = new UnassignDutiesDoctorCommand { DutyRecurrenceId = recurrence.Id };
            command.SetIds(schedule.Id, duty.Id);

            // Act & Assert
            await Assert.ThrowsAsync<BusinessException>(() => _handler.HandleAsync(command));
        }

        [Fact]
        public async Task HandleAsync_WhenDutyAlreadyStarted_ShouldThrowBusinessException()
        {
            // Arrange
            var (schedule, duty, definition, shift) = CreateTestData(isStarted: true);
            var doctor = CreateTestDoctor();
            var recurrence = CreateTestRecurrence(definition.SectorId);
            duty.AssignByDayDoctor(doctor.Id);

            SetupMocks(schedule, definition, shift, duty, recurrence);

            var command = new UnassignDutiesDoctorCommand { DutyRecurrenceId = recurrence.Id };
            command.SetIds(schedule.Id, duty.Id);

            // Act & Assert
            await Assert.ThrowsAsync<BusinessException>(() => _handler.HandleAsync(command));
        }

        [Fact]
        public async Task HandleAsync_WhenDutyDefinitionIsNotActive_ShouldThrowBusinessException()
        {
            // Arrange
            var (schedule, duty, definition, shift) = CreateTestData();
            var doctor = CreateTestDoctor();
            var recurrence = CreateTestRecurrence(definition.SectorId);
            duty.AssignByDayDoctor(doctor.Id);
            definition.Deactivate();

            SetupMocks(schedule, definition, shift, duty, recurrence);

            var command = new UnassignDutiesDoctorCommand { DutyRecurrenceId = recurrence.Id };
            command.SetIds(schedule.Id, duty.Id);

            // Act & Assert
            await Assert.ThrowsAsync<BusinessException>(() => _handler.HandleAsync(command));
        }

        [Fact]
        public async Task HandleAsync_ShouldNotCallRepositories_WhenExceptionOccurs()
        {
            // Arrange
            var (schedule, duty, definition, shift) = CreateTestData();
            var recurrence = CreateTestRecurrence(definition.SectorId);
            duty.UpdateBlockedStatus(true);

            SetupMocks(schedule, definition, shift, duty, recurrence);

            var command = new UnassignDutiesDoctorCommand { DutyRecurrenceId = recurrence.Id };
            command.SetIds(schedule.Id, duty.Id);

            // Act & Assert
            await Assert.ThrowsAsync<BusinessException>(() => _handler.HandleAsync(command));

            _scheduleRepoMock.Verify(r => r.UpdateAsync(It.IsAny<DutySchedule>()), Times.Never);
            _recurrenceRepoMock.Verify(r => r.UpdateAsync(It.IsAny<DutyRecurrence>()), Times.Never);
            _uowMock.Verify(u => u.Complete(), Times.Never);
            _eventBusMock.Verify(e => e.PublishAsync(It.IsAny<DutyRecurrenceCanceledEvent>(), default), Times.Never);
        }

        [Fact]
        public async Task HandleAsync_ShouldPublishEventAfterCommit()
        {
            // Arrange
            var (schedule, duty, definition, shift) = CreateTestData();
            var doctor = CreateTestDoctor();
            var recurrence = CreateTestRecurrence(definition.SectorId);
            duty.AssignByDayDoctor(doctor.Id);

            SetupMocks(schedule, definition, shift, duty, recurrence);

            var command = new UnassignDutiesDoctorCommand { DutyRecurrenceId = recurrence.Id };
            command.SetIds(schedule.Id, duty.Id);

            var eventPublishOrder = 0;
            var commitOrder = 0;

            _uowMock.Setup(u => u.Complete()).Callback(() => commitOrder = ++eventPublishOrder);
            _eventBusMock.Setup(e => e.PublishAsync(It.IsAny<DutyRecurrenceCanceledEvent>(), default))
                .Callback(() => eventPublishOrder++)
                .Returns(Task.CompletedTask);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            Assert.True(commitOrder < eventPublishOrder);
        }

        private static (DutySchedule schedule, Duty duty, DutyDefinition definition, Shift shift) CreateTestData(bool isStarted = false)
        {
            var institutionId = Guid.NewGuid();
            var sectorId = Guid.NewGuid();
            var definitionId = Guid.NewGuid();
            var shiftId = Guid.NewGuid();

            var futureDate = isStarted ? DateTime.Today.AddDays(-1) : DateTime.Today.AddDays(30);
            var schedule = new DutySchedule(institutionId, sectorId, futureDate.Month, futureDate.Year);
            var duty = new Duty(definitionId, schedule.Id, futureDate);
            schedule.AddDuty(duty);

            var definition = CreateTestDefinition(definitionId, institutionId, shiftId, sectorId);
            var shift = CreateTestShift(shiftId, institutionId);

            return (schedule, duty, definition, shift);
        }

        private static DutyDefinition CreateTestDefinition(Guid id, Guid institutionId, Guid shiftId, Guid sectorId)
        {
            var definition = new DutyDefinition(
                "Plantão Teste",
                1000m,
                false,
                DutyDefinitionTypeEnum.Fixed,
                sectorId,
                1,
                shiftId,
                Guid.NewGuid(),
                "Descrição",
                DayOfWeek.Monday,
                null
            );
            definition.GetType().GetProperty("Id")!.SetValue(definition, id);
            definition.GetType().GetProperty("InstitutionId")!.SetValue(definition, institutionId);
            return definition;
        }

        private static Shift CreateTestShift(Guid id, Guid institutionId)
        {
            var shift = new Shift(institutionId, "Dia", new TimeSpan(8, 0, 0), new TimeSpan(18, 0, 0), "#000000");
            shift.GetType().GetProperty("Id")!.SetValue(shift, id);
            return shift;
        }

        private static UserDoctor CreateTestDoctor()
        {
            var doctor = new UserDoctor { Id = "doctor123" };

            var record = new DoctorProfessionalRecord(
                doctor.Id,
                ProfessionalRecordTypeEnum.HigherEducation,
                "Medicina",
                "Universidade Federal",
                null,
                true,
                null,
                1,
                2020,
                null
            );
            doctor.AddProfessionalRecord(record);

            return doctor;
        }

        private static DutyRecurrence CreateTestRecurrence(Guid sectorId)
        {
            var recurrence = new DutyRecurrence(
                "doctor123",
                Guid.NewGuid(),
                sectorId,
                DateTime.Today.AddMonths(1),
                DateTime.Today.AddMonths(6),
                RecurrenceTypeEnum.Weekly
            );
            recurrence.GetType().GetProperty("Id")!.SetValue(recurrence, Guid.NewGuid());
            return recurrence;
        }

        private void SetupMocks(DutySchedule schedule, DutyDefinition definition, Shift shift, Duty duty, DutyRecurrence? recurrence)
        {
            _fetchDutyContextMock
                .Setup(f => f.ExecuteAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<string>()))
                .ReturnsAsync(new FetchedDutyContextDto(schedule, duty, definition, shift, null));

            _recurrenceRepoMock
                .Setup(r => r.GetAsyncById(It.IsAny<Guid>()))
                .ReturnsAsync(recurrence!);

            _eventBusMock
                .Setup(e => e.PublishAsync(It.IsAny<DutyRecurrenceCanceledEvent>(), default))
                .Returns(Task.CompletedTask);
        }
    }
}
