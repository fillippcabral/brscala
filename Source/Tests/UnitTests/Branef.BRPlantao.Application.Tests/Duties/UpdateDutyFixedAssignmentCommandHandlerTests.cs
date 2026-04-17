using Branef.BRPlantao.Application.Duties.CommandHandlers;
using Branef.BRPlantao.Application.Duties.Services;
using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Branef.BRPlantao.Domain.DutyRecurrences;
using Branef.BRPlantao.Domain.DutyRecurrences.Events;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.Domain.DutySchedules.Entities;
using Branef.BRPlantao.Domain.DutySchedules.Entities.Services;
using Branef.BRPlantao.Domain.Institutions.Entities;
using Branef.BRPlantao.Domain.Institutions.ValueObjects;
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
    public class UpdateDutyFixedAssignmentCommandHandlerTests
    {
        private readonly Mock<IDutyScheduleRepository> _scheduleRepoMock;
        private readonly Mock<IDutyRecurrenceRepository> _recurrenceRepoMock;
        private readonly Mock<IUnitOfWorkFactory> _uowFactoryMock;
        private readonly Mock<IHandleDutyConflictService> _conflictServiceMock;
        private readonly Mock<IFetchDutyContextService> _fetchDutyContextMock;
        private readonly Mock<IEventBus> _eventBusMock;
        private readonly Mock<IUnitOfWork> _uowMock;
        private readonly UpdateDutyFixedAssignmentCommandHandler _handler;

        public UpdateDutyFixedAssignmentCommandHandlerTests()
        {
            _scheduleRepoMock = new Mock<IDutyScheduleRepository>();
            _recurrenceRepoMock = new Mock<IDutyRecurrenceRepository>();
            _uowFactoryMock = new Mock<IUnitOfWorkFactory>();
            _conflictServiceMock = new Mock<IHandleDutyConflictService>();
            _fetchDutyContextMock = new Mock<IFetchDutyContextService>();
            _eventBusMock = new Mock<IEventBus>();
            _uowMock = new Mock<IUnitOfWork>();

            _uowFactoryMock.Setup(x => x.Get(true, null)).Returns(_uowMock.Object);

            _handler = new UpdateDutyFixedAssignmentCommandHandler(
                _scheduleRepoMock.Object,
                _recurrenceRepoMock.Object,
                _uowFactoryMock.Object,
                _conflictServiceMock.Object,
                _fetchDutyContextMock.Object,
                _eventBusMock.Object
            );
        }

        [Fact]
        public async Task HandleAsync_WithValidData_ShouldUpdateDutyAssignment()
        {
            // Arrange
            var (schedule, duty, definition, shift, doctor, recurrence) = CreateTestData();
            var endRecurrenceDate = new DateTime(2026, 12, 31);

            SetupMocks(schedule, doctor, definition, shift, recurrence, duty);

            var command = new UpdateDutyFixedAssignmentCommand
            {
                UserDoctorId = doctor.Id,
                RecurrenceEndDate = endRecurrenceDate,
                RecurrenceType = RecurrenceTypeEnum.Weekly,
                RecurrenceId = recurrence.Id
            };
            command.SetIds(schedule.Id, duty.Id);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            Assert.Equal(doctor.Id, duty.UserDoctorId);
            Assert.Equal(recurrence.Id, duty.DutyRecurrenceId);
            Assert.Equal(endRecurrenceDate, recurrence.EndDate);
            Assert.Equal(RecurrenceTypeEnum.Weekly, recurrence.RecurrenceType);

            _recurrenceRepoMock.Verify(r => r.UpdateAsync(recurrence), Times.Once);
            _scheduleRepoMock.Verify(r => r.UpdateAsync(schedule), Times.Once);
            _uowMock.Verify(u => u.Complete(), Times.Once);
        }

        [Fact]
        public async Task HandleAsync_ShouldPublishRecurrenceUpdatedEvent()
        {
            // Arrange
            var (schedule, duty, definition, shift, doctor, recurrence) = CreateTestData();

            SetupMocks(schedule, doctor, definition, shift, recurrence, duty);

            var command = new UpdateDutyFixedAssignmentCommand
            {
                UserDoctorId = doctor.Id,
                RecurrenceEndDate = new DateTime(2026, 12, 31),
                RecurrenceType = RecurrenceTypeEnum.Weekly,
                RecurrenceId = recurrence.Id
            };
            command.SetIds(schedule.Id, duty.Id);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            _eventBusMock.Verify(e => e.PublishAsync(
                It.Is<DutyRecurrenceUpdatedEvent>(evt =>
                    evt.Id == recurrence.Id &&
                    evt.SectorId == recurrence.SectorId),
                default), Times.Once);
        }

        [Fact]
        public async Task HandleAsync_WhenRecurrenceNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            var (schedule, duty, definition, shift, doctor, _) = CreateTestData();

            _fetchDutyContextMock
                .Setup(f => f.ExecuteAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<string>()))
                .ReturnsAsync(new FetchedDutyContextDto(schedule, duty, definition, shift, doctor));

            _recurrenceRepoMock
                .Setup(r => r.GetAsyncById(It.IsAny<Guid>()))
                .ReturnsAsync((DutyRecurrence)null!);

            var command = new UpdateDutyFixedAssignmentCommand
            {
                UserDoctorId = "doctor123",
                RecurrenceEndDate = DateTime.Today.AddDays(30),
                RecurrenceType = RecurrenceTypeEnum.Weekly,
                RecurrenceId = Guid.NewGuid()
            };
            command.SetIds(Guid.NewGuid(), Guid.NewGuid());

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
            Assert.Equal("Duty.RecurrenceNotFound", exception.Key);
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

            var command = new UpdateDutyFixedAssignmentCommand
            {
                UserDoctorId = "doctor123",
                RecurrenceEndDate = DateTime.Today.AddDays(30),
                RecurrenceType = RecurrenceTypeEnum.Weekly,
                RecurrenceId = Guid.NewGuid()
            };
            command.SetIds(Guid.NewGuid(), Guid.NewGuid());

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
            Assert.Equal("Duty.ScheduleNotFound", exception.Key);
        }

        [Fact]
        public async Task HandleAsync_WhenDoctorNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            _fetchDutyContextMock
                .Setup(f => f.ExecuteAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<string>()))
                .ThrowsAsync(new NotFoundException("User.DoctorNotFound", "Médico não encontrado."));

            var command = new UpdateDutyFixedAssignmentCommand
            {
                UserDoctorId = "doctor123",
                RecurrenceEndDate = DateTime.Today.AddDays(30),
                RecurrenceType = RecurrenceTypeEnum.Weekly,
                RecurrenceId = Guid.NewGuid()
            };
            command.SetIds(Guid.NewGuid(), Guid.NewGuid());

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
            Assert.Equal("User.DoctorNotFound", exception.Key);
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

            var command = new UpdateDutyFixedAssignmentCommand
            {
                UserDoctorId = "doctor123",
                RecurrenceEndDate = DateTime.Today.AddDays(30),
                RecurrenceType = RecurrenceTypeEnum.Weekly,
                RecurrenceId = Guid.NewGuid()
            };
            command.SetIds(Guid.NewGuid(), Guid.NewGuid());

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
            Assert.Equal("Duty.DefinitionNotFound", exception.Key);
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

            var command = new UpdateDutyFixedAssignmentCommand
            {
                UserDoctorId = "doctor123",
                RecurrenceEndDate = DateTime.Today.AddDays(30),
                RecurrenceType = RecurrenceTypeEnum.Weekly,
                RecurrenceId = Guid.NewGuid()
            };
            command.SetIds(Guid.NewGuid(), Guid.NewGuid());

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
            Assert.Equal("Shift.NotFound", exception.Key);
        }

        [Fact]
        public async Task HandleAsync_WhenDutyIsBlocked_ShouldThrowBusinessException()
        {
            // Arrange
            var (schedule, duty, definition, shift, doctor, recurrence) = CreateTestData();
            duty.UpdateBlockedStatus(true);

            SetupMocks(schedule, doctor, definition, shift, recurrence, duty);

            var command = new UpdateDutyFixedAssignmentCommand
            {
                UserDoctorId = doctor.Id,
                RecurrenceEndDate = DateTime.Today.AddDays(30),
                RecurrenceType = RecurrenceTypeEnum.Weekly,
                RecurrenceId = recurrence.Id
            };
            command.SetIds(schedule.Id, duty.Id);

            // Act & Assert
            await Assert.ThrowsAsync<BusinessException>(() => _handler.HandleAsync(command));
        }

        [Fact]
        public async Task HandleAsync_WhenDutyHasStarted_ShouldThrowBusinessException()
        {
            // Arrange
            var institutionId = Guid.NewGuid();
            var pastDate = DateTime.Today.AddDays(-5);
            var schedule = new DutySchedule(institutionId, Guid.NewGuid(), pastDate.Month, pastDate.Year);
            var duty = new Duty(Guid.NewGuid(), schedule.Id, pastDate);
            schedule.AddDuty(duty);

            var definition = CreateTestDefinition(duty.DutyDefinitionId, institutionId);
            var shift = CreateTestShift(definition.ShiftId, institutionId);
            var doctor = CreateTestDoctor(definition.SpecialtyId);
            var recurrence = CreateTestRecurrence();

            SetupMocks(schedule, doctor, definition, shift, recurrence, duty);

            var command = new UpdateDutyFixedAssignmentCommand
            {
                UserDoctorId = doctor.Id,
                RecurrenceEndDate = DateTime.Today.AddDays(30),
                RecurrenceType = RecurrenceTypeEnum.Weekly,
                RecurrenceId = recurrence.Id
            };
            command.SetIds(schedule.Id, duty.Id);

            // Act & Assert
            await Assert.ThrowsAsync<BusinessException>(() => _handler.HandleAsync(command));
        }

        [Fact]
        public async Task HandleAsync_WhenDoctorSpecialtyDoesNotMatch_ShouldThrowBusinessException()
        {
            // Arrange
            var (schedule, duty, definition, shift, doctor, recurrence) = CreateTestData();
            var doctorWithDifferentSpecialty = CreateTestDoctor(999);

            SetupMocksWithCustomDoctor(schedule, doctorWithDifferentSpecialty, definition, shift, recurrence, duty);

            var command = new UpdateDutyFixedAssignmentCommand
            {
                UserDoctorId = doctorWithDifferentSpecialty.Id,
                RecurrenceEndDate = DateTime.Today.AddDays(30),
                RecurrenceType = RecurrenceTypeEnum.Weekly,
                RecurrenceId = recurrence.Id
            };
            command.SetIds(schedule.Id, duty.Id);

            // Act & Assert
            await Assert.ThrowsAsync<BusinessException>(() => _handler.HandleAsync(command));
        }

        [Fact]
        public async Task HandleAsync_WhenDutyDefinitionIsNotActive_ShouldThrowBusinessException()
        {
            // Arrange
            var (schedule, duty, definition, shift, doctor, recurrence) = CreateTestData();
            definition.Deactivate();

            SetupMocks(schedule, doctor, definition, shift, recurrence, duty);

            var command = new UpdateDutyFixedAssignmentCommand
            {
                UserDoctorId = doctor.Id,
                RecurrenceEndDate = DateTime.Today.AddDays(30),
                RecurrenceType = RecurrenceTypeEnum.Weekly,
                RecurrenceId = recurrence.Id
            };
            command.SetIds(schedule.Id, duty.Id);

            // Act & Assert
            await Assert.ThrowsAsync<BusinessException>(() => _handler.HandleAsync(command));
        }

        [Fact]
        public async Task HandleAsync_WhenRecurrenceIsCanceled_ShouldThrowBusinessException()
        {
            // Arrange
            var (schedule, duty, definition, shift, doctor, recurrence) = CreateTestData();
            recurrence.Cancel();

            SetupMocks(schedule, doctor, definition, shift, recurrence, duty);

            var command = new UpdateDutyFixedAssignmentCommand
            {
                UserDoctorId = doctor.Id,
                RecurrenceEndDate = DateTime.Today.AddDays(30),
                RecurrenceType = RecurrenceTypeEnum.Weekly,
                RecurrenceId = recurrence.Id
            };
            command.SetIds(schedule.Id, duty.Id);

            // Act & Assert
            await Assert.ThrowsAsync<BusinessException>(() => _handler.HandleAsync(command));
        }

        [Fact]
        public async Task HandleAsync_ShouldValidateDoctorAvailability()
        {
            // Arrange
            var (schedule, duty, definition, shift, doctor, recurrence) = CreateTestData();

            SetupMocks(schedule, doctor, definition, shift, recurrence, duty);

            var command = new UpdateDutyFixedAssignmentCommand
            {
                UserDoctorId = doctor.Id,
                RecurrenceEndDate = new DateTime(2026, 12, 31),
                RecurrenceType = RecurrenceTypeEnum.Weekly,
                RecurrenceId = recurrence.Id
            };
            command.SetIds(schedule.Id, duty.Id);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            _conflictServiceMock.Verify(s => s.ValidateDoctorAvailabilityAsync(
                definition.InstitutionId,
                doctor.Id,
                duty.ExecutionDate,
                shift.Hours,
                duty.Id), Times.Once);
        }

        [Fact]
        public async Task HandleAsync_WhenDoctorIsNotAvailable_ShouldThrowBusinessException()
        {
            // Arrange
            var (schedule, duty, definition, shift, doctor, recurrence) = CreateTestData();

            SetupMocks(schedule, doctor, definition, shift, recurrence, duty);

            _conflictServiceMock
                .Setup(s => s.ValidateDoctorAvailabilityAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<string>(),
                    It.IsAny<DateTime>(),
                    It.IsAny<HourRange>(),
                    It.IsAny<Guid>()))
                .ThrowsAsync(new BusinessException("Duty.DoctorConflict", "Médico já possui outro plantão no mesmo horário."));

            var command = new UpdateDutyFixedAssignmentCommand
            {
                UserDoctorId = doctor.Id,
                RecurrenceEndDate = DateTime.Today.AddDays(30),
                RecurrenceType = RecurrenceTypeEnum.Weekly,
                RecurrenceId = recurrence.Id
            };
            command.SetIds(schedule.Id, duty.Id);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<BusinessException>(() => _handler.HandleAsync(command));
            Assert.Equal("Duty.DoctorConflict", exception.Key);
        }

        [Fact]
        public async Task HandleAsync_WithDifferentRecurrenceType_ShouldUpdateCorrectly()
        {
            // Arrange
            var (schedule, duty, definition, shift, doctor, recurrence) = CreateTestData();
            var endRecurrenceDate = new DateTime(2026, 12, 31);

            SetupMocks(schedule, doctor, definition, shift, recurrence, duty);

            var command = new UpdateDutyFixedAssignmentCommand
            {
                UserDoctorId = doctor.Id,
                RecurrenceEndDate = endRecurrenceDate,
                RecurrenceType = RecurrenceTypeEnum.Monthly,
                RecurrenceId = recurrence.Id
            };
            command.SetIds(schedule.Id, duty.Id);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            Assert.Equal(RecurrenceTypeEnum.Monthly, recurrence.RecurrenceType);
            _recurrenceRepoMock.Verify(r => r.UpdateAsync(It.Is<DutyRecurrence>(
                rec => rec.RecurrenceType == RecurrenceTypeEnum.Monthly)), Times.Once);
        }

        private static (DutySchedule schedule, Duty duty, DutyDefinition definition, Shift shift, UserDoctor doctor, DutyRecurrence recurrence) CreateTestData()
        {
            var institutionId = Guid.NewGuid();
            var sectorId = Guid.NewGuid();
            var definitionId = Guid.NewGuid();
            var shiftId = Guid.NewGuid();
            var specialtyId = 1;
            var recurrenceId = Guid.NewGuid();

            var futureDate = DateTime.Today.AddDays(30);
            var schedule = new DutySchedule(institutionId, sectorId, futureDate.Month, futureDate.Year);
            var duty = new Duty(definitionId, schedule.Id, futureDate);
            schedule.AddDuty(duty);

            var definition = CreateTestDefinition(definitionId, institutionId, sectorId, shiftId, specialtyId);
            var shift = CreateTestShift(shiftId, institutionId);
            var doctor = CreateTestDoctor(specialtyId);
            var recurrence = CreateTestRecurrence(recurrenceId, "doctor123", definitionId, sectorId, futureDate);

            return (schedule, duty, definition, shift, doctor, recurrence);
        }

        private static DutyRecurrence CreateTestRecurrence(Guid? id = null, string? userDoctorId = null, Guid? definitionId = null, Guid? sectorId = null, DateTime? startDate = null)
        {
            var recurrenceId = id ?? Guid.NewGuid();
            var recurrence = new DutyRecurrence(
                userDoctorId ?? "doctor123",
                definitionId ?? Guid.NewGuid(),
                sectorId ?? Guid.NewGuid(),
                startDate ?? DateTime.Today.AddDays(30),
                DateTime.Today.AddDays(90),
                RecurrenceTypeEnum.Weekly
            );
            recurrence.GetType().GetProperty("Id")!.SetValue(recurrence, recurrenceId);
            return recurrence;
        }

        private static DutyDefinition CreateTestDefinition(Guid id, Guid institutionId, Guid? sectorId = null, Guid? shiftId = null, int? specialtyId = null)
        {
            var definition = new DutyDefinition(
                "Plantão Teste",
                1000m,
                false,
                DutyDefinitionTypeEnum.Fixed,
                Guid.NewGuid(),
                specialtyId ?? 1,
                shiftId ?? Guid.NewGuid(),
                sectorId ?? Guid.NewGuid(),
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

        private static UserDoctor CreateTestDoctor(int? specialtyId = null)
        {
            var doctor = new UserDoctor { Id = "doctor123" };

            if (specialtyId.HasValue)
            {
                var record = new DoctorProfessionalRecord(
                    doctor.Id,
                    ProfessionalRecordTypeEnum.HigherEducation,
                    "Medicina",
                    "Universidade Federal",
                    null,
                    true,
                    null,
                    specialtyId.Value,
                    2020,
                    null
                );
                doctor.AddProfessionalRecord(record);
            }

            return doctor;
        }

        private void SetupMocks(DutySchedule schedule, UserDoctor doctor, DutyDefinition definition, Shift shift, DutyRecurrence recurrence, Duty duty)
        {
            _recurrenceRepoMock
                .Setup(r => r.GetAsyncById(It.IsAny<Guid>()))
                .ReturnsAsync(recurrence);

            _fetchDutyContextMock
                .Setup(f => f.ExecuteAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<string>()))
                .ReturnsAsync(new FetchedDutyContextDto(schedule, duty, definition, shift, doctor));

            _conflictServiceMock
                .Setup(s => s.ValidateDoctorAvailabilityAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<string>(),
                    It.IsAny<DateTime>(),
                    It.IsAny<HourRange>(),
                    It.IsAny<Guid>()))
                .Returns(Task.CompletedTask);
        }

        private void SetupMocksWithCustomDoctor(DutySchedule schedule, UserDoctor doctor, DutyDefinition definition, Shift shift, DutyRecurrence recurrence, Duty duty)
        {
            _recurrenceRepoMock
                .Setup(r => r.GetAsyncById(It.IsAny<Guid>()))
                .ReturnsAsync(recurrence);

            _fetchDutyContextMock
                .Setup(f => f.ExecuteAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<string>()))
                .ReturnsAsync(new FetchedDutyContextDto(schedule, duty, definition, shift, doctor));

            _conflictServiceMock
                .Setup(s => s.ValidateDoctorAvailabilityAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<string>(),
                    It.IsAny<DateTime>(),
                    It.IsAny<HourRange>(),
                    It.IsAny<Guid>()))
                .Returns(Task.CompletedTask);
        }
    }
}
