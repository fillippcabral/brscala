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
    public class UpdateShiftCommandHandlerTests
    {
        private readonly Mock<IInstitutionRepository> _institutionRepositoryMock;
        private readonly Mock<IUnitOfWorkFactory> _unitOfWorkFactoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly UpdateShiftCommandHandler _handler;

        public UpdateShiftCommandHandlerTests()
        {
            _institutionRepositoryMock = new Mock<IInstitutionRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();

            _unitOfWorkFactoryMock
                .Setup(x => x.Get(true, null))
                .Returns(_unitOfWorkMock.Object);

            _handler = new UpdateShiftCommandHandler(
                _institutionRepositoryMock.Object,
                _unitOfWorkFactoryMock.Object
            );
        }

        [Fact]
        public async Task UpdateShift_WhenInstitutionExists_ShouldUpdateInstitutionShift()
        {
            var institution = new PrivateInstitution("Instituição Teste", "12345678000190") { Id = Guid.NewGuid() };
            var shift = new Shift(institution.Id, "Antigo", new TimeSpan(8, 0, 0), new TimeSpan(16, 0, 0), "#000000");
            institution.Shifts.Add(shift);

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<Institution, bool>>>(),
                                         It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(institution);

            var command = new UpdateShiftCommand
            {
                Name = "Novo",
                ColorHex = "#FFFFFF",
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(17, 0, 0)
            };
            command.SetInstitutionId(institution.Id);
            command.SetShiftId(shift.Id);

            await _handler.HandleAsync(command);

            Assert.Equal("Novo", shift.Name);
            Assert.Equal("#FFFFFF", shift.ColorHex);

            _institutionRepositoryMock.Verify(r => r.UpdateAsync(institution), Times.Once);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
        }

        [Fact]
        public async Task UpdateShift_WhenInstitutionDoesNotExist_ShouldThrowNotFoundException()
        {
            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<Institution, bool>>>(),
                                         It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(default(Institution));

            var command = new UpdateShiftCommand
            {
                Name = "Novo",
                ColorHex = "#FFFFFF",
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(17, 0, 0)
            };
            command.SetInstitutionId(Guid.NewGuid());
            command.SetShiftId(Guid.NewGuid());

            await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));

            _institutionRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Institution>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
        }

        [Fact]
        public async Task UpdateShift_WhenShiftDoesNotExist_ShouldThrowBusinessException()
        {
            var institution = new PrivateInstitution("Instituição Teste", "12345678000190") { Id = Guid.NewGuid() };

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<Institution, bool>>>(),
                                         It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(institution);

            var command = new UpdateShiftCommand
            {
                Name = "Novo",
                ColorHex = "#FFFFFF",
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(17, 0, 0)
            };
            command.SetInstitutionId(institution.Id);
            command.SetShiftId(Guid.NewGuid());

            await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));

            _institutionRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Institution>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
        }

        [Fact]
        public async Task UpdateShift_WhenColorHexIsNull_ShouldKeepPreviousColor()
        {
            var institution = new PrivateInstitution("Instituição Teste", "12345678000190") { Id = Guid.NewGuid() };
            var shift = new Shift(institution.Id, "Antigo", new TimeSpan(8, 0, 0), new TimeSpan(16, 0, 0), "#ABCDEF");
            institution.Shifts.Add(shift);

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<Institution, bool>>>(),
                                         It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(institution);

            var command = new UpdateShiftCommand
            {
                Name = "Novo",
                ColorHex = null!,
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(17, 0, 0)
            };
            command.SetInstitutionId(institution.Id);
            command.SetShiftId(shift.Id);

            await _handler.HandleAsync(command);

            Assert.Equal("#ABCDEF", shift.ColorHex);

            _institutionRepositoryMock.Verify(r => r.UpdateAsync(institution), Times.Once);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
        }
    }
}
