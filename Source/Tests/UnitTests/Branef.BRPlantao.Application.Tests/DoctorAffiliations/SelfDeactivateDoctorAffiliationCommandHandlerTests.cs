using Branef.BRPlantao.Application.DoctorAffiliations.CommandHandlers;
using Branef.BRPlantao.Domain.DoctorAffiliations;
using Branef.BRPlantao.Domain.DoctorAffiliations.Repositories;
using Branef.BRPlantao.Domain.DutySchedules.Services;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Data;
using Moq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.Tests.DoctorAffiliations
{
    public class SelfDeactivateDoctorAffiliationCommandHandlerTests
    {
        private readonly Mock<IDoctorAffiliationRepository> _doctorAffiliationRepositoryMock;
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IValidateDoctorCommitmentsService> _validateDoctorCommitmentsServiceMock;
        private readonly Mock<IUnitOfWorkFactory> _unitOfWorkFactoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly SelfDeactivateDoctorAffiliationCommandHandler _handler;

        public SelfDeactivateDoctorAffiliationCommandHandlerTests()
        {
            _doctorAffiliationRepositoryMock = new Mock<IDoctorAffiliationRepository>();
            _userRepositoryMock = new Mock<IUserRepository>();
            _validateDoctorCommitmentsServiceMock = new Mock<IValidateDoctorCommitmentsService>();
            _unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();

            _unitOfWorkFactoryMock
                .Setup(x => x.Get(true, null))
                .Returns(_unitOfWorkMock.Object);

            _handler = new SelfDeactivateDoctorAffiliationCommandHandler(
                _doctorAffiliationRepositoryMock.Object,
                _userRepositoryMock.Object,
                _validateDoctorCommitmentsServiceMock.Object,
                _unitOfWorkFactoryMock.Object
            );
        }

        [Fact]
        public async Task HandleAsync_WithValidData_ShouldDeactivateDoctorAffiliation()
        {
            // Arrange
            var autenticatorId = "auth-123";
            var userId = "user-123";
            var institutionId = Guid.NewGuid();

            var user = new User("Dr. John", "john@example.com", autenticatorId, UserTypeEnum.Doctor, null, null);
            typeof(User).GetProperty("Id")!.SetValue(user, userId);

            var doctorAffiliation = new DoctorAffiliation(institutionId, userId, null);

            _userRepositoryMock
                .Setup(r => r.GetAsyncBy(It.IsAny<Expression<Func<User, bool>>>(), null))
                .ReturnsAsync(user);

            _doctorAffiliationRepositoryMock
                .Setup(r => r.GetByInstitutionAndDoctorIdAsync(institutionId, userId))
                .ReturnsAsync(doctorAffiliation);

            _validateDoctorCommitmentsServiceMock
                .Setup(s => s.ExecuteAsync(institutionId, userId))
                .Returns(Task.CompletedTask);

            var command = new SelfDeactivateDoctorAffiliationCommand(institutionId, autenticatorId);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            Assert.False(doctorAffiliation.Active);

            _doctorAffiliationRepositoryMock.Verify(
                r => r.UpdateAsync(doctorAffiliation),
                Times.Once
            );

            _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
        }

        [Fact]
        public async Task HandleAsync_WhenUserNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            var autenticatorId = "auth-123";
            var institutionId = Guid.NewGuid();

            _userRepositoryMock
                .Setup(r => r.GetAsyncBy(It.IsAny<Expression<Func<User, bool>>>(), null))
                .ReturnsAsync(default(User)!);

            var command = new SelfDeactivateDoctorAffiliationCommand(institutionId, autenticatorId);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(
                () => _handler.HandleAsync(command)
            );

            Assert.Equal("Médico não encontrado.", exception.Message);

            _doctorAffiliationRepositoryMock.Verify(
                r => r.GetByInstitutionAndDoctorIdAsync(It.IsAny<Guid>(), It.IsAny<string>()),
                Times.Never
            );

            _doctorAffiliationRepositoryMock.Verify(
                r => r.UpdateAsync(It.IsAny<DoctorAffiliation>()),
                Times.Never
            );

            _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
        }

        [Fact]
        public async Task HandleAsync_WhenDoctorAffiliationNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            var autenticatorId = "auth-123";
            var userId = "user-123";
            var institutionId = Guid.NewGuid();

            var user = new User("Dr. John", "john@example.com", autenticatorId, UserTypeEnum.Doctor, null, null);
            typeof(User).GetProperty("Id")!.SetValue(user, userId);

            _userRepositoryMock
                .Setup(r => r.GetAsyncBy(It.IsAny<Expression<Func<User, bool>>>(), null))
                .ReturnsAsync(user);

            _doctorAffiliationRepositoryMock
                .Setup(r => r.GetByInstitutionAndDoctorIdAsync(institutionId, userId))
                .ReturnsAsync(default(DoctorAffiliation)!);

            var command = new SelfDeactivateDoctorAffiliationCommand(institutionId, autenticatorId);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(
                () => _handler.HandleAsync(command)
            );

            Assert.Equal("Vínculo do médico com instituição não encontrado.", exception.Message);

            _validateDoctorCommitmentsServiceMock.Verify(
                s => s.ExecuteAsync(It.IsAny<Guid>(), It.IsAny<string>()),
                Times.Never
            );

            _doctorAffiliationRepositoryMock.Verify(
                r => r.UpdateAsync(It.IsAny<DoctorAffiliation>()),
                Times.Never
            );

            _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
        }

        [Fact]
        public async Task HandleAsync_WhenDoctorHasCommitments_ShouldThrowBusinessException()
        {
            // Arrange
            var autenticatorId = "auth-123";
            var userId = "user-123";
            var institutionId = Guid.NewGuid();

            var user = new User("Dr. John", "john@example.com", autenticatorId, UserTypeEnum.Doctor, null, null);
            typeof(User).GetProperty("Id")!.SetValue(user, userId);

            var doctorAffiliation = new DoctorAffiliation(institutionId, userId, null);

            _userRepositoryMock
                .Setup(r => r.GetAsyncBy(It.IsAny<Expression<Func<User, bool>>>(), null))
                .ReturnsAsync(user);

            _doctorAffiliationRepositoryMock
                .Setup(r => r.GetByInstitutionAndDoctorIdAsync(institutionId, userId))
                .ReturnsAsync(doctorAffiliation);

            _validateDoctorCommitmentsServiceMock
                .Setup(s => s.ExecuteAsync(institutionId, userId))
                .ThrowsAsync(new BusinessException(
                    "Doctor.HasCommitments",
                    "Médico possui plantões em andamento ou futuros nesta instituição."
                ));

            var command = new SelfDeactivateDoctorAffiliationCommand(institutionId, autenticatorId);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<BusinessException>(
                () => _handler.HandleAsync(command)
            );

            Assert.Equal("Médico possui plantões em andamento ou futuros nesta instituição.", exception.Message);

            _doctorAffiliationRepositoryMock.Verify(
                r => r.UpdateAsync(It.IsAny<DoctorAffiliation>()),
                Times.Never
            );

            _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
        }

        [Fact]
        public async Task HandleAsync_ShouldValidateCommitmentsBeforeDeactivating()
        {
            // Arrange
            var autenticatorId = "auth-123";
            var userId = "user-123";
            var institutionId = Guid.NewGuid();

            var user = new User("Dr. John", "john@example.com", autenticatorId, UserTypeEnum.Doctor, null, null);
            typeof(User).GetProperty("Id")!.SetValue(user, userId);

            var doctorAffiliation = new DoctorAffiliation(institutionId, userId, null);

            _userRepositoryMock
                .Setup(r => r.GetAsyncBy(It.IsAny<Expression<Func<User, bool>>>(), null))
                .ReturnsAsync(user);

            _doctorAffiliationRepositoryMock
                .Setup(r => r.GetByInstitutionAndDoctorIdAsync(institutionId, userId))
                .ReturnsAsync(doctorAffiliation);

            _validateDoctorCommitmentsServiceMock
                .Setup(s => s.ExecuteAsync(institutionId, userId))
                .Returns(Task.CompletedTask);

            var command = new SelfDeactivateDoctorAffiliationCommand(institutionId, autenticatorId);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            _validateDoctorCommitmentsServiceMock.Verify(
                s => s.ExecuteAsync(institutionId, userId),
                Times.Once
            );
        }
    }
}
