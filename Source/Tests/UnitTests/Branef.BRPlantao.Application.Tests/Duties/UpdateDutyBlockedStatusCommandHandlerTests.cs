using Branef.BRPlantao.Application.Duties.CommandHandlers;
using Branef.BRPlantao.Application.Duties.Services;
using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.Domain.DutySchedules.Entities;
using Branef.BRPlantao.Domain.Institutions.Entities;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Data;
using Moq;

namespace Branef.BRPlantao.Application.Tests.Duties
{
    public class UpdateDutyBlockedStatusCommandHandlerTests
    {
        private readonly Mock<IDutyScheduleRepository> _scheduleRepoMock;
        private readonly Mock<IFetchDutyContextService> _fetchDutyContextMock;
        private readonly Mock<IUnitOfWorkFactory> _uowFactoryMock;
        private readonly Mock<IUnitOfWork> _uowMock;
        private readonly UpdateDutyBlockedStatusCommandHandler _handler;

        public UpdateDutyBlockedStatusCommandHandlerTests()
        {
            _scheduleRepoMock = new Mock<IDutyScheduleRepository>();
            _fetchDutyContextMock = new Mock<IFetchDutyContextService>();
            _uowFactoryMock = new Mock<IUnitOfWorkFactory>();
            _uowMock = new Mock<IUnitOfWork>();

            _uowFactoryMock.Setup(x => x.Get(true, null)).Returns(_uowMock.Object);

            _handler = new UpdateDutyBlockedStatusCommandHandler(
                _scheduleRepoMock.Object,
                _fetchDutyContextMock.Object,
                _uowFactoryMock.Object
            );
        }

        [Fact]
        public async Task HandleAsync_WithValidData_ShouldBlockDuty()
        {
            // Arrange
            var (schedule, duty, definition, shift) = CreateTestData();

            SetupMocks(schedule, definition, shift, duty);

            var command = new UpdateDutyBlockedStatusCommand { Blocked = true };
            command.SetIds(schedule.Id, duty.Id);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            Assert.True(duty.Blocked);

            _scheduleRepoMock.Verify(r => r.UpdateAsync(schedule), Times.Once);
            _uowMock.Verify(u => u.Complete(), Times.Once);
        }

        [Fact]
        public async Task HandleAsync_WithValidData_ShouldUnblockDuty()
        {
            // Arrange
            var (schedule, duty, definition, shift) = CreateTestData();
            duty.UpdateBlockedStatus(true);

            SetupMocks(schedule, definition, shift, duty);

            var command = new UpdateDutyBlockedStatusCommand { Blocked = false };
            command.SetIds(schedule.Id, duty.Id);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            Assert.False(duty.Blocked);

            _scheduleRepoMock.Verify(r => r.UpdateAsync(schedule), Times.Once);
            _uowMock.Verify(u => u.Complete(), Times.Once);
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

            var command = new UpdateDutyBlockedStatusCommand { Blocked = true };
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

            var command = new UpdateDutyBlockedStatusCommand { Blocked = true };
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

            var command = new UpdateDutyBlockedStatusCommand { Blocked = true };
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

            var command = new UpdateDutyBlockedStatusCommand { Blocked = true };
            command.SetIds(Guid.NewGuid(), Guid.NewGuid());

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
        }

        [Fact]
        public async Task HandleAsync_WhenDutyAlreadyStarted_ShouldThrowBusinessException()
        {
            // Arrange
            var (schedule, duty, definition, shift) = CreateTestData(isStarted: true);

            SetupMocks(schedule, definition, shift, duty);

            var command = new UpdateDutyBlockedStatusCommand { Blocked = true };
            command.SetIds(schedule.Id, duty.Id);

            // Act & Assert
            await Assert.ThrowsAsync<BusinessException>(() => _handler.HandleAsync(command));
        }

        [Fact]
        public async Task HandleAsync_ShouldNotCallRepository_WhenExceptionOccurs()
        {
            // Arrange
            var (schedule, duty, definition, shift) = CreateTestData(isStarted: true);

            SetupMocks(schedule, definition, shift, duty);

            var command = new UpdateDutyBlockedStatusCommand { Blocked = true };
            command.SetIds(schedule.Id, duty.Id);

            // Act & Assert
            await Assert.ThrowsAsync<BusinessException>(() => _handler.HandleAsync(command));

            _scheduleRepoMock.Verify(r => r.UpdateAsync(It.IsAny<DutySchedule>()), Times.Never);
            _uowMock.Verify(u => u.Complete(), Times.Never);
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

            var definition = CreateTestDefinition(definitionId, institutionId, shiftId);
            var shift = CreateTestShift(shiftId, institutionId);

            return (schedule, duty, definition, shift);
        }

        private static DutyDefinition CreateTestDefinition(Guid id, Guid institutionId, Guid shiftId)
        {
            var definition = new DutyDefinition(
                "Plantão Teste",
                1000m,
                false,
                DutyDefinitionTypeEnum.Fixed,
                Guid.NewGuid(),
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

        private void SetupMocks(DutySchedule schedule, DutyDefinition definition, Shift shift, Duty duty)
        {
            _fetchDutyContextMock
                .Setup(f => f.ExecuteAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<string>()))
                .ReturnsAsync(new FetchedDutyContextDto(schedule, duty, definition, shift, null));
        }
    }
}
