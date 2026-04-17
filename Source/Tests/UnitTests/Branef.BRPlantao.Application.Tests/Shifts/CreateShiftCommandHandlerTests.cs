using Branef.BRPlantao.Application.Shifts.CommandHandlers;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Data;
using Moq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.Tests.Shifts
{
    public class CreateShiftCommandHandlerTests
    {
        private readonly Mock<IInstitutionRepository> _institutionRepositoryMock;
        private readonly Mock<IUnitOfWorkFactory> _unitOfWorkFactoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly CreateShiftCommandHandler _handler;

        public CreateShiftCommandHandlerTests()
        {
            _institutionRepositoryMock = new Mock<IInstitutionRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();

            _unitOfWorkFactoryMock
                .Setup(x => x.Get(true, null))
                .Returns(_unitOfWorkMock.Object);

            _handler = new CreateShiftCommandHandler(
                _institutionRepositoryMock.Object,
                _unitOfWorkFactoryMock.Object
            );
        }

        [Fact]
        public async Task CreateShift_WhenInstitutionExists_ShouldCreateShiftInInstitution()
        {
            var institution = new PrivateInstitution("Instituição Teste", "12345678000190") { Id = Guid.NewGuid() };

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<Institution, bool>>>(),
                                         It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(institution);

            var command = new CreateShiftCommand
            {
                ColorHex = "#000000",
                Name = "Plantão Dia",
                StartTime = new TimeSpan(8, 0, 0),
                EndTime = new TimeSpan(16, 0, 0)
            };
            command.SetInstitutionId(institution.Id);

            await _handler.HandleAsync(command);

            Assert.Equal("Plantão Dia", institution.Shifts.Last().Name);

            _institutionRepositoryMock.Verify(r => r.UpdateAsync(institution), Times.Once);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
        }

        [Fact]
        public async Task CreateShift_WhenInstitutionDoesNotExist_ShouldThrowNotFoundException()
        {
            var institutionId = Guid.NewGuid();

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<Institution, bool>>>(),
                                         It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(default(Institution));

            var command = new CreateShiftCommand
            {
                ColorHex = "#123456",
                Name = "Plantão",
                StartTime = new TimeSpan(8, 0, 0),
                EndTime = new TimeSpan(16, 0, 0)
            };
            command.SetInstitutionId(institutionId);

            await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));

            _institutionRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Institution>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
        }

        [Fact]
        public async Task CreateShift_WhenColorHexIsInvalid_ShouldThrowBusinessException()
        {
            var institution = new PrivateInstitution("Instituição Teste", "12345678000190") { Id = Guid.NewGuid() };

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<Institution, bool>>>(),
                                         It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(institution);

            var command = new CreateShiftCommand
            {
                ColorHex = "INVALID",
                Name = "Plantão",
                StartTime = new TimeSpan(8, 0, 0),
                EndTime = new TimeSpan(16, 0, 0)
            };
            command.SetInstitutionId(institution.Id);

            await Assert.ThrowsAsync<BusinessException>(() => _handler.HandleAsync(command));

            _institutionRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Institution>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
        }
    }
}
