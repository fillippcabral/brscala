using Branef.BRPlantao.Application.Sectors.CommandHandlers;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Data;
using Moq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.Tests
{
    public class CreateSectorCommandHandlerTests
    {
        private readonly Mock<IInstitutionRepository> _institutionRepositoryMock;
        private readonly Mock<IUnitOfWorkFactory> _unitOfWorkFactoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly CreateSectorCommandHandler _handler;

        public CreateSectorCommandHandlerTests()
        {
            _institutionRepositoryMock = new Mock<IInstitutionRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();

            _unitOfWorkFactoryMock
                .Setup(x => x.Get(true, null))
                .Returns(_unitOfWorkMock.Object);

            _handler = new CreateSectorCommandHandler(
                _institutionRepositoryMock.Object,
                _unitOfWorkFactoryMock.Object
            );
        }

        [Fact]
        public async Task CreateSector_WhenInstitutionExists_ShouldCreateSectorInInstitution()
        {
            // Arrange
            var institution = new PrivateInstitution("Instituição Teste", "12345678000190");
            institution.Id = Guid.NewGuid();

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(
                    It.IsAny<Expression<Func<Institution, bool>>>(),
                    It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(institution);

            var command = new CreateSectorCommand
            {
                InstitutionId = institution.Id,
                Name = "UTI",
                CategoryId = 1,
                IsCriticalCare = true
            };

            // Act
            await _handler.HandleAsync(command);

            // Assert
            Assert.Single(institution.Sectors);
            Assert.Equal("UTI", institution.Sectors.First().Name);

            _institutionRepositoryMock.Verify(r => r.UpdateAsync(institution), Times.Once);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
        }

        [Fact]
        public async Task CreateSector_WhenInstitutionDoesNotExist_ShouldThrowNotFoundException()
        {
            // Arrange
            var institutionId = Guid.NewGuid();

            _ = _institutionRepositoryMock
                .Setup(r => r.GetAsyncById(institutionId))
                .ReturnsAsync(default(Institution));

            var command = new CreateSectorCommand
            {
                InstitutionId = institutionId,
                Name = "UTI",
                CategoryId = 1,
                IsCriticalCare = true
            };

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));

            _institutionRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Institution>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
        }
    }
}
