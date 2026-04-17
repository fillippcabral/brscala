using Branef.BRPlantao.Application.DutyDefinitions.CommandHandlers;
using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Data;
using Moq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.Tests.DutyDefinitions
{
    public class DeactivateDutyDefinitionCommandHandlerTests
    {
        private readonly Mock<IUnitOfWorkFactory> _unitOfWorkFactoryMock;
        private readonly Mock<IDutyDefinitionRepository> _dutyDefinitionRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly DeactivateDutyDefinitionCommandHandler _handler;

        public DeactivateDutyDefinitionCommandHandlerTests()
        {
            _unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();
            _dutyDefinitionRepositoryMock = new Mock<IDutyDefinitionRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();

            _unitOfWorkFactoryMock
                .Setup(x => x.Get(true, null))
                .Returns(_unitOfWorkMock.Object);

            _handler = new DeactivateDutyDefinitionCommandHandler(
                _unitOfWorkFactoryMock.Object,
                _dutyDefinitionRepositoryMock.Object
            );
        }

        [Fact]
        public async Task HandleAsync_WithValidData_ShouldDeactivateDutyDefinition()
        {
            // Arrange
            var dutyDefinitionId = Guid.NewGuid();
            var institutionId = Guid.NewGuid();
            var existingDutyDefinition = new DutyDefinition(
                "Plantão UTI",
                1500.00m,
                false,
                DutyDefinitionTypeEnum.Fixed,
                institutionId,
                1,
                Guid.NewGuid(),
                Guid.NewGuid(),
                "Descrição",
                DayOfWeek.Monday,
                null
            );
            typeof(DutyDefinition).GetProperty("Id")!.SetValue(existingDutyDefinition, dutyDefinitionId);

            _dutyDefinitionRepositoryMock
                .Setup(r => r.GetAsyncBy(It.IsAny<Expression<Func<DutyDefinition, bool>>>()))
                .ReturnsAsync(existingDutyDefinition);

            var command = new DeactivateDutyDefinitionCommand { Id = dutyDefinitionId };

            // Act
            await _handler.HandleAsync(command);

            // Assert
            Assert.False(existingDutyDefinition.Active);

            _dutyDefinitionRepositoryMock.Verify(r => r.UpdateAsync(existingDutyDefinition), Times.Once);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
        }

        [Fact]
        public async Task HandleAsync_WhenDutyDefinitionNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            _dutyDefinitionRepositoryMock
                .Setup(r => r.GetAsyncBy(It.IsAny<Expression<Func<DutyDefinition, bool>>>()))
                .ReturnsAsync(default(DutyDefinition)!);

            var command = new DeactivateDutyDefinitionCommand { Id = Guid.NewGuid() };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
            Assert.Equal("Plantão não encontrado ou já inativado.", exception.Message);

            _dutyDefinitionRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<DutyDefinition>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
        }

        [Fact]
        public async Task HandleAsync_WhenDutyDefinitionAlreadyDeactivated_ShouldThrowNotFoundException()
        {
            // Arrange
            var dutyDefinitionId = Guid.NewGuid();

            _dutyDefinitionRepositoryMock
                .Setup(r => r.GetAsyncBy(It.IsAny<Expression<Func<DutyDefinition, bool>>>()))
                .ReturnsAsync(default(DutyDefinition)!);

            var command = new DeactivateDutyDefinitionCommand { Id = dutyDefinitionId };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
            Assert.Equal("Plantão não encontrado ou já inativado.", exception.Message);

            _dutyDefinitionRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<DutyDefinition>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
        }

        [Fact]
        public async Task HandleAsync_ShouldCallUnitOfWorkCompleteOnlyOnce()
        {
            // Arrange
            var dutyDefinitionId = Guid.NewGuid();
            var institutionId = Guid.NewGuid();
            var existingDutyDefinition = new DutyDefinition(
                "Plantão Teste",
                1000.00m,
                false,
                DutyDefinitionTypeEnum.Fixed,
                institutionId,
                1,
                Guid.NewGuid(),
                Guid.NewGuid(),
                null,
                DayOfWeek.Monday,
                null
            );
            typeof(DutyDefinition).GetProperty("Id")!.SetValue(existingDutyDefinition, dutyDefinitionId);

            _dutyDefinitionRepositoryMock
                .Setup(r => r.GetAsyncBy(It.IsAny<Expression<Func<DutyDefinition, bool>>>()))
                .ReturnsAsync(existingDutyDefinition);

            var command = new DeactivateDutyDefinitionCommand { Id = dutyDefinitionId };

            // Act
            await _handler.HandleAsync(command);

            // Assert
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
        }
    }
}
