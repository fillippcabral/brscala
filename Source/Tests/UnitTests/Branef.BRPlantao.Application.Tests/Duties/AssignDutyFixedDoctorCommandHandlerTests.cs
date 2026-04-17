using Branef.BRPlantao.Application.Duties.CommandHandlers;
using Branef.BRPlantao.Application.Duties.Services;
using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Branef.BRPlantao.Domain.DutyRecurrences;
using Branef.BRPlantao.Domain.DutyRecurrences.Events;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.Domain.DutySchedules.Entities;
using Branef.BRPlantao.Domain.DutySchedules.Entities.Services;
using Branef.BRPlantao.Domain.Institutions;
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
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.Tests.Duties
{
    public class AssignDutyFixedDoctorCommandHandlerTests
    {
        private readonly Mock<IDutyScheduleRepository> _scheduleRepoMock;
        private readonly Mock<IInstitutionRepository> _institutionRepoMock;
        private readonly Mock<IDutyRecurrenceRepository> _recurrenceRepoMock;
        private readonly Mock<IUnitOfWorkFactory> _uowFactoryMock;
        private readonly Mock<IHandleDutyConflictService> _conflictServiceMock;
        private readonly Mock<IFetchDutyContextService> _fetchDutyContextMock;
        private readonly Mock<IEventBus> _eventBusMock;
        private readonly Mock<IUnitOfWork> _uowMock;
        private readonly AssignDutyFixedDoctorCommandHandler _handler;

        public AssignDutyFixedDoctorCommandHandlerTests()
        {
            _scheduleRepoMock = new Mock<IDutyScheduleRepository>();
            _institutionRepoMock = new Mock<IInstitutionRepository>();
            _recurrenceRepoMock = new Mock<IDutyRecurrenceRepository>();
            _uowFactoryMock = new Mock<IUnitOfWorkFactory>();
            _conflictServiceMock = new Mock<IHandleDutyConflictService>();
            _fetchDutyContextMock = new Mock<IFetchDutyContextService>();
            _eventBusMock = new Mock<IEventBus>();
            _uowMock = new Mock<IUnitOfWork>();

            _uowFactoryMock.Setup(x => x.Get(true, null)).Returns(_uowMock.Object);

            _handler = new AssignDutyFixedDoctorCommandHandler(
                _scheduleRepoMock.Object,
                _institutionRepoMock.Object,
                _recurrenceRepoMock.Object,
                _uowFactoryMock.Object,
                _conflictServiceMock.Object,
                _fetchDutyContextMock.Object,
                _eventBusMock.Object
            );
        }

        [Fact]
        public async Task HandleAsync_WithValidData_ShouldAssignDoctorWithRecurrence()
        {
            // Arrange
            var (schedule, duty, definition, shift, sector, institution, doctor) = CreateTestData();
            var endRecurrenceDate = new DateTime(2026, 12, 31);

            SetupMocks(schedule, doctor, institution, definition, shift, duty);

            var command = new AssignDutyFixedDoctorCommand
            {
                UserDoctorId = doctor.Id,
                RecurrenceEndDate = endRecurrenceDate,
                RecurrenceType = RecurrenceTypeEnum.Weekly
            };
            command.SetIds(schedule.Id, duty.Id);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            Assert.Equal(doctor.Id, duty.UserDoctorId);

            _recurrenceRepoMock.Verify(r => r.AddAsync(It.Is<DutyRecurrence>(rec =>
                rec.UserDoctorId == doctor.Id &&
                rec.DutyDefinitionId == definition.Id &&
                rec.SectorId == sector.Id &&
                rec.StartDate == duty.ExecutionDate &&
                rec.EndDate == endRecurrenceDate &&
                rec.RecurrenceType == RecurrenceTypeEnum.Weekly
            )), Times.Once);

            _scheduleRepoMock.Verify(r => r.UpdateAsync(schedule), Times.Once);
            _uowMock.Verify(u => u.Complete(), Times.Once);
        }

        [Fact]
        public async Task HandleAsync_ShouldPublishRecurrenceCreatedEvent()
        {
            // Arrange
            var (schedule, duty, definition, shift, sector, institution, doctor) = CreateTestData();

            SetupMocks(schedule, doctor, institution, definition, shift, duty);

            var command = new AssignDutyFixedDoctorCommand
            {
                UserDoctorId = doctor.Id,
                RecurrenceEndDate = new DateTime(2026, 12, 31),
                RecurrenceType = RecurrenceTypeEnum.Weekly
            };
            command.SetIds(schedule.Id, duty.Id);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            _eventBusMock.Verify(e => e.PublishAsync(It.IsAny<DutyRecurrenceCreatedEvent>(), default), Times.Once);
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

            var command = new AssignDutyFixedDoctorCommand
            {
                UserDoctorId = "doctor123",
                RecurrenceEndDate = DateTime.Today.AddDays(30),
                RecurrenceType = RecurrenceTypeEnum.Weekly
            };
            command.SetIds(Guid.NewGuid(), Guid.NewGuid());

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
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

            var command = new AssignDutyFixedDoctorCommand
            {
                UserDoctorId = "doctor123",
                RecurrenceEndDate = DateTime.Today.AddDays(30),
                RecurrenceType = RecurrenceTypeEnum.Weekly
            };
            command.SetIds(Guid.NewGuid(), Guid.NewGuid());

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
        }

        [Fact]
        public async Task HandleAsync_WhenInstitutionNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            var (schedule, duty, definition, shift, sector, institution, doctor) = CreateTestData();

            _fetchDutyContextMock
                .Setup(f => f.ExecuteAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<string>()))
                .ReturnsAsync(new FetchedDutyContextDto(schedule, duty, definition, shift, doctor));

            _institutionRepoMock
                .Setup(r => r.GetEntityAsync<Sector>(It.IsAny<Expression<Func<Sector, bool>>>()))
                .ReturnsAsync((Sector)null!);

            var command = new AssignDutyFixedDoctorCommand
            {
                UserDoctorId = "doctor123",
                RecurrenceEndDate = DateTime.Today.AddDays(30),
                RecurrenceType = RecurrenceTypeEnum.Weekly
            };
            command.SetIds(Guid.NewGuid(), duty.Id);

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

            var command = new AssignDutyFixedDoctorCommand
            {
                UserDoctorId = "doctor123",
                RecurrenceEndDate = DateTime.Today.AddDays(30),
                RecurrenceType = RecurrenceTypeEnum.Weekly
            };
            command.SetIds(Guid.NewGuid(), Guid.NewGuid());

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
        }

        [Fact]
        public async Task HandleAsync_WhenDutyIsBlocked_ShouldThrowBusinessException()
        {
            // Arrange
            var (schedule, duty, definition, shift, sector, institution, doctor) = CreateTestData();
            duty.UpdateBlockedStatus(true);

            SetupMocks(schedule, doctor, institution, definition, shift, duty);

            var command = new AssignDutyFixedDoctorCommand
            {
                UserDoctorId = doctor.Id,
                RecurrenceEndDate = DateTime.Today.AddDays(30),
                RecurrenceType = RecurrenceTypeEnum.Weekly
            };
            command.SetIds(Guid.NewGuid(), duty.Id);

            // Act & Assert
            await Assert.ThrowsAsync<BusinessException>(() => _handler.HandleAsync(command));
        }

        [Fact]
        public async Task HandleAsync_ShouldValidateDoctorAvailability()
        {
            // Arrange
            var (schedule, duty, definition, shift, sector, institution, doctor) = CreateTestData();

            SetupMocks(schedule, doctor, institution, definition, shift, duty);

            var command = new AssignDutyFixedDoctorCommand
            {
                UserDoctorId = doctor.Id,
                RecurrenceEndDate = new DateTime(2026, 12, 31),
                RecurrenceType = RecurrenceTypeEnum.Weekly
            };
            command.SetIds(schedule.Id, duty.Id);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            _conflictServiceMock.Verify(s => s.ValidateDoctorAvailabilityAsync(
                schedule.InstitutionId,
                doctor.Id,
                duty.ExecutionDate,
                shift.Hours,
                duty.Id), Times.Once);
        }

        private static (DutySchedule schedule, Duty duty, DutyDefinition definition, Shift shift, Sector sector, Institution institution, UserDoctor doctor) CreateTestData()
        {
            var institutionId = Guid.NewGuid();
            var sectorId = Guid.NewGuid();
            var definitionId = Guid.NewGuid();
            var shiftId = Guid.NewGuid();
            var specialtyId = 1;

            var futureDate = DateTime.Today.AddDays(30);
            var schedule = new DutySchedule(institutionId, sectorId, futureDate.Month, futureDate.Year);
            var duty = new Duty(definitionId, schedule.Id, futureDate);
            schedule.AddDuty(duty);

            var definition = CreateTestDefinition(definitionId, institutionId, sectorId, shiftId, specialtyId);
            var shift = CreateTestShift(shiftId, institutionId);
            var sector = CreateTestSector(sectorId, institutionId);
            var institution = CreateTestInstitution(institutionId, shift, sector);
            var doctor = CreateTestDoctor(specialtyId);

            return (schedule, duty, definition, shift, sector, institution, doctor);
        }

        private static DutyDefinition CreateTestDefinition(Guid id, Guid institutionId, Guid sectorId, Guid shiftId, int specialtyId)
        {
            var definition = new DutyDefinition(
                "Plantão Teste",
                1000m,
                false,
                DutyDefinitionTypeEnum.Fixed,
                Guid.NewGuid(),
                specialtyId,
                shiftId,
                sectorId,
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

        private static Sector CreateTestSector(Guid id, Guid institutionId)
        {
            var sector = new Sector(institutionId, "UTI", 1, true);
            sector.GetType().GetProperty("Id")!.SetValue(sector, id);
            return sector;
        }

        private static Institution CreateTestInstitution(Guid id, Shift shift, Sector sector)
        {
            var institution = new Institution { Id = id };
            institution.Shifts.Add(shift);
            institution.Sectors.Add(sector);
            return institution;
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

        private void SetupMocks(DutySchedule schedule, UserDoctor doctor, Institution institution, DutyDefinition definition, Shift shift, Duty duty)
        {
            var sector = institution.Sectors.First();

            _fetchDutyContextMock
                .Setup(f => f.ExecuteAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<string>()))
                .ReturnsAsync(new FetchedDutyContextDto(schedule, duty, definition, shift, doctor));

            _institutionRepoMock
                .Setup(r => r.GetEntityAsync<Sector>(It.IsAny<Expression<Func<Sector, bool>>>()))
                .ReturnsAsync(sector);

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
