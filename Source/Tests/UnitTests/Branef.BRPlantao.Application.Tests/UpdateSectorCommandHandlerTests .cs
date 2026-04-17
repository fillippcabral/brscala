using Branef.BRPlantao.Application.Sectors.CommandHandlers;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Entities;
using Branef.BRPlantao.Domain.Institutions.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Data;
using Moq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.Tests
{
    public class UpdateSectorCommandHandlerTests
    {
        private readonly Mock<IInstitutionRepository> _institutionRepositoryMock;
        private readonly Mock<IUnitOfWorkFactory> _unitOfWorkFactoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly UpdateSectorCommandHandler _handler;

        public UpdateSectorCommandHandlerTests()
        {
            _institutionRepositoryMock = new Mock<IInstitutionRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();

            _unitOfWorkFactoryMock
                .Setup(x => x.Get(true, null))
                .Returns(_unitOfWorkMock.Object);

            _handler = new UpdateSectorCommandHandler(
                _institutionRepositoryMock.Object,
                _unitOfWorkFactoryMock.Object
            );
        }

        [Fact]
        public async Task UpdateSector_WhenInstitutionExists_ShouldUpdateInstitutionSector()
        {
            // Arrange
            var institution = new PrivateInstitution("Instituição Teste", "12345678000190")
            {
                Id = Guid.NewGuid(),
            };

            var sector = new Sector(institution.Id, "Setor Antigo", 1, false);
            institution.Sectors.Add(sector);

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<Institution, bool>>>(),
                                         It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(institution);

            var command = new UpdateSectorCommand
            {
                Name = "Setor Atualizado",
                CategoryId = 99,
                IsCriticalCare = true
            };
            command.SetSectorId(sector.Id);
            command.SetInstitutionId(institution.Id);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            Assert.Equal("Setor Atualizado", sector.Name);
            Assert.Equal(99, sector.CategoryId);
            Assert.True(sector.IsCriticalCare);

            _institutionRepositoryMock.Verify(r => r.UpdateAsync(institution), Times.Once);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
        }

        [Fact]
        public async Task UpdateSector_WhenInstitutionDoesNotExist_ShouldThrowNotFoundException()
        {
            // Arrange
            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<Institution, bool>>>(),
                                         It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(default(Institution));

            var command = new UpdateSectorCommand();
            command.SetInstitutionId(Guid.NewGuid());
            command.SetSectorId(Guid.NewGuid());

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));

            _institutionRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Institution>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
        }

        [Fact]
        public async Task UpdateSector_WhenSectorDoesNotExist_ShouldThrowBusinessException()
        {
            // Arrange
            var institution = new PrivateInstitution("Instituição Teste", "12345678000190") { Id = Guid.NewGuid() };

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<Institution, bool>>>(),
                                         It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(institution);

            var command = new UpdateSectorCommand
            {
                Name = "Novo",
                CategoryId = 1,
                IsCriticalCare = true
            };

            command.SetSectorId(Guid.NewGuid());
            command.SetInstitutionId(institution.Id);

            await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));

            _institutionRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Institution>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
        }
    }
}
