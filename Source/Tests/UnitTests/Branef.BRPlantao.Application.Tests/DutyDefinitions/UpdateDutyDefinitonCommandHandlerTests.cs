using Branef.BRPlantao.Application.DutyDefinitions.CommandHandlers;
using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Data;
using Moq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.Tests.DutyDefinitions
{
    public class UpdateDutyDefinitonCommandHandlerTests
    {
        private readonly Mock<IUnitOfWorkFactory> _unitOfWorkFactoryMock;
        private readonly Mock<IDutyDefinitionRepository> _dutyDefinitionRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly UpdateDutyDefinitionCommandHandler _handler;

        public UpdateDutyDefinitonCommandHandlerTests()
        {
            _unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();
            _dutyDefinitionRepositoryMock = new Mock<IDutyDefinitionRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();

            _unitOfWorkFactoryMock
                .Setup(x => x.Get(true, null))
                .Returns(_unitOfWorkMock.Object);

            _handler = new UpdateDutyDefinitionCommandHandler(
                _unitOfWorkFactoryMock.Object,
                _dutyDefinitionRepositoryMock.Object
            );
        }

        [Fact]
        public async Task HandleAsync_WithValidData_ShouldUpdateDutyDefinition()
        {
            // Arrange
            var dutyDefinitionId = Guid.NewGuid();
            var institutionId = Guid.NewGuid();
            var existingDutyDefinition = new DutyDefinition(
                "Plantão UTI Original",
                1500.00m,
                false,
                DutyDefinitionTypeEnum.Fixed,
                institutionId,
                1,
                Guid.NewGuid(),
                Guid.NewGuid(),
                "Descrição original",
                DayOfWeek.Monday,
                null
            );
            typeof(DutyDefinition).GetProperty("Id")!.SetValue(existingDutyDefinition, dutyDefinitionId);

            _dutyDefinitionRepositoryMock
                .Setup(r => r.GetAsyncBy(It.IsAny<Expression<Func<DutyDefinition, bool>>>()))
                .ReturnsAsync(existingDutyDefinition);

            var command = new UpdateDutyDefinitionCommand
            {
                Name = "Plantão UTI Atualizado",
                IsCriticalCare = true,
                Description = "Descrição atualizada"
            };
            command.SetId(dutyDefinitionId);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            Assert.Equal("Plantão UTI Atualizado", existingDutyDefinition.Name);
            Assert.True(existingDutyDefinition.IsCriticalCare);
            Assert.Equal("Descrição atualizada", existingDutyDefinition.Description);
            Assert.NotNull(existingDutyDefinition.UpdatedOn);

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

            var command = new UpdateDutyDefinitionCommand
            {
                Name = "Plantão Teste",
                IsCriticalCare = true,
                Description = "Descrição teste"
            };
            command.SetId(Guid.NewGuid());

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
            Assert.Equal("Plantão não encontrado ou inativo.", exception.Message);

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

            var command = new UpdateDutyDefinitionCommand
            {
                Name = "Plantão Atualizado",
                IsCriticalCare = true,
                Description = "Nova descrição"
            };
            command.SetId(dutyDefinitionId);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
        }
    }
}
