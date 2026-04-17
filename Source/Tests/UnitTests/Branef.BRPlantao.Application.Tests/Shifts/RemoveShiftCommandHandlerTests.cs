using Branef.BRPlantao.Application.Shifts.CommandHandlers;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Entities;
using Branef.BRPlantao.Domain.Institutions.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Data;
using Moq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.Tests.Shifts
{
    public class RemoveShiftCommandHandlerTests
    {
        private readonly Mock<IInstitutionRepository> _institutionRepositoryMock;
        private readonly Mock<IUnitOfWorkFactory> _unitOfWorkFactoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly RemoveShiftCommandHandler _handler;

        public RemoveShiftCommandHandlerTests()
        {
            _institutionRepositoryMock = new Mock<IInstitutionRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();

            _unitOfWorkFactoryMock
                .Setup(x => x.Get(true, null))
                .Returns(_unitOfWorkMock.Object);

            _handler = new RemoveShiftCommandHandler(
                _institutionRepositoryMock.Object,
                _unitOfWorkFactoryMock.Object
            );
        }

        [Fact]
        public async Task RemoveShift_WhenInstitutionExists_ShouldMarkShiftAsRemoved()
        {
            var institution = new PrivateInstitution("Instituição Teste", "12345678000190") { Id = Guid.NewGuid() };
            var shift = new Shift(institution.Id, "Dia", new TimeSpan(8, 0, 0), new TimeSpan(16, 0, 0), "#000000");
            institution.Shifts.Add(shift);

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<Institution, bool>>>(),
                                         It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(institution);

            var command = new RemoveShiftCommand(shift.Id, institution.Id);

            await _handler.HandleAsync(command);

            Assert.NotNull(shift.DeletedOn);

            _institutionRepositoryMock.Verify(r => r.UpdateAsync(institution), Times.Once);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
        }

        [Fact]
        public async Task RemoveShift_WhenInstitutionDoesNotExist_ShouldThrowNotFoundException()
        {
            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<Institution, bool>>>(),
                                         It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(default(Institution));

            var command = new RemoveShiftCommand(Guid.NewGuid(), Guid.NewGuid());

            await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));

            _institutionRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Institution>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
        }

        [Fact]
        public async Task RemoveShift_WhenShiftDoesNotExist_ShouldThrowBusinessException()
        {
            var institution = new PrivateInstitution("Instituição Teste", "12345678000190") { Id = Guid.NewGuid() };

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<Institution, bool>>>(),
                                         It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(institution);

            var command = new RemoveShiftCommand(Guid.NewGuid(), institution.Id);

            await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));

            _institutionRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Institution>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
        }
    }
}
