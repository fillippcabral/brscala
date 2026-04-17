using Branef.BRPlantao.Application.Groups.CommandHandlers;
using Branef.BRPlantao.Domain.DoctorAffiliations;
using Branef.BRPlantao.Domain.DoctorAffiliations.Repositories;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Entities;
using Branef.BRPlantao.Domain.Institutions.Enums;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Data;
using FluentAssertions;
using Moq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.Tests.Groups;

public class SelfRemoveGroupMemberCommandHandlerTests
{
    private readonly Mock<IInstitutionRepository> _institutionRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IDoctorAffiliationRepository> _doctorAffiliationRepositoryMock;
    private readonly Mock<IUnitOfWorkFactory> _unitOfWorkFactoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly SelfRemoveGroupMemberCommandHandler _handler;

    public SelfRemoveGroupMemberCommandHandlerTests()
    {
        _institutionRepositoryMock = new Mock<IInstitutionRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _doctorAffiliationRepositoryMock = new Mock<IDoctorAffiliationRepository>();
        _unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        _unitOfWorkFactoryMock
            .Setup(x => x.Get(true, null))
            .Returns(_unitOfWorkMock.Object);

        _handler = new SelfRemoveGroupMemberCommandHandler(
            _institutionRepositoryMock.Object,
            _userRepositoryMock.Object,
            _doctorAffiliationRepositoryMock.Object,
            _unitOfWorkFactoryMock.Object);
    }

    [Fact]
    public async Task HandleAsync_WithValidData_ShouldRemoveMemberFromGroup()
    {
        // Arrange
        var autenticatorId = "auth123";
        var userId = Guid.NewGuid().ToString();
        var institutionId = Guid.NewGuid();
        var doctorAffiliationId = Guid.NewGuid();

        var user = CreateUser(userId, autenticatorId);
        var institution = CreateInstitution(institutionId);
        var group = CreateGroup(institutionId);
        var member = new GroupMember(group.Id, doctorAffiliationId);
        group.Members.Add(member);
        institution.Groups.Add(group);

        var doctorAffiliation = new DoctorAffiliation(institutionId, userId, null) { Id = doctorAffiliationId };

        var command = new SelfRemoveGroupMemberCommand(autenticatorId, group.Id, institutionId);

        _userRepositoryMock
            .Setup(r => r.GetUserByAutenticatorId(autenticatorId))
            .ReturnsAsync(user);

        _institutionRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<Institution, bool>>>(),
                                     It.IsAny<List<Expression<Func<Institution, object>>>>()))
            .ReturnsAsync(institution);

        _doctorAffiliationRepositoryMock
            .Setup(r => r.GetByInstitutionAndDoctorIdAsync(institutionId, userId))
            .ReturnsAsync(doctorAffiliation);

        // Act
        await _handler.HandleAsync(command);

        // Assert
        member.DeletedOn.Should().NotBeNull();
        member.DeletedOn.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(5));
        _institutionRepositoryMock.Verify(r => r.UpdateAsync(institution), Times.Once);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
        command.Id.Should().Be(member.Id);
    }

    [Fact]
    public async Task HandleAsync_WhenUserNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var command = new SelfRemoveGroupMemberCommand("nonexistent", Guid.NewGuid(), Guid.NewGuid());

        _userRepositoryMock
            .Setup(r => r.GetUserByAutenticatorId(It.IsAny<string>()))
            .ReturnsAsync((User)null!);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Usuário não encontrado.");

        _institutionRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Institution>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_WhenInstitutionNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var autenticatorId = "auth123";
        var userId = Guid.NewGuid().ToString();
        var user = CreateUser(userId, autenticatorId);

        var command = new SelfRemoveGroupMemberCommand(autenticatorId, Guid.NewGuid(), Guid.NewGuid());

        _userRepositoryMock
            .Setup(r => r.GetUserByAutenticatorId(autenticatorId))
            .ReturnsAsync(user);

        _institutionRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<Institution, bool>>>(),
                                     It.IsAny<List<Expression<Func<Institution, object>>>>()))
            .ReturnsAsync((Institution)null!);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Instituição não encontrada.");

        _institutionRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Institution>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_WhenDoctorAffiliationNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var autenticatorId = "auth123";
        var userId = Guid.NewGuid().ToString();
        var institutionId = Guid.NewGuid();
        var user = CreateUser(userId, autenticatorId);
        var institution = CreateInstitution(institutionId);

        var command = new SelfRemoveGroupMemberCommand(autenticatorId, Guid.NewGuid(), institutionId);

        _userRepositoryMock
            .Setup(r => r.GetUserByAutenticatorId(autenticatorId))
            .ReturnsAsync(user);

        _institutionRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<Institution, bool>>>(),
                                     It.IsAny<List<Expression<Func<Institution, object>>>>()))
            .ReturnsAsync(institution);

        _doctorAffiliationRepositoryMock
            .Setup(r => r.GetByInstitutionAndDoctorIdAsync(institutionId, userId))
            .ReturnsAsync((DoctorAffiliation)null!);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Vínculo do médico com instituição não encontrado.");

        _institutionRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Institution>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_WhenGroupNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var autenticatorId = "auth123";
        var userId = Guid.NewGuid().ToString();
        var institutionId = Guid.NewGuid();
        var nonExistentGroupId = Guid.NewGuid();
        var doctorAffiliationId = Guid.NewGuid();

        var user = CreateUser(userId, autenticatorId);
        var institution = CreateInstitution(institutionId);
        var doctorAffiliation = new DoctorAffiliation(institutionId, userId, null) { Id = doctorAffiliationId };

        var command = new SelfRemoveGroupMemberCommand(autenticatorId, nonExistentGroupId, institutionId);

        _userRepositoryMock
            .Setup(r => r.GetUserByAutenticatorId(autenticatorId))
            .ReturnsAsync(user);

        _institutionRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<Institution, bool>>>(),
                                     It.IsAny<List<Expression<Func<Institution, object>>>>()))
            .ReturnsAsync(institution);

        _doctorAffiliationRepositoryMock
            .Setup(r => r.GetByInstitutionAndDoctorIdAsync(institutionId, userId))
            .ReturnsAsync(doctorAffiliation);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Grupo não encontrado nesta instituição.");

        _institutionRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Institution>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_WhenMemberNotFoundInGroup_ShouldThrowNotFoundException()
    {
        // Arrange
        var autenticatorId = "auth123";
        var userId = Guid.NewGuid().ToString();
        var institutionId = Guid.NewGuid();
        var doctorAffiliationId = Guid.NewGuid();

        var user = CreateUser(userId, autenticatorId);
        var institution = CreateInstitution(institutionId);
        var group = CreateGroup(institutionId);
        institution.Groups.Add(group);

        var doctorAffiliation = new DoctorAffiliation(institutionId, userId, null) { Id = doctorAffiliationId };

        var command = new SelfRemoveGroupMemberCommand(autenticatorId, group.Id, institutionId);

        _userRepositoryMock
            .Setup(r => r.GetUserByAutenticatorId(autenticatorId))
            .ReturnsAsync(user);

        _institutionRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<Institution, bool>>>(),
                                     It.IsAny<List<Expression<Func<Institution, object>>>>()))
            .ReturnsAsync(institution);

        _doctorAffiliationRepositoryMock
            .Setup(r => r.GetByInstitutionAndDoctorIdAsync(institutionId, userId))
            .ReturnsAsync(doctorAffiliation);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Membro não encontrado.");

        _institutionRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Institution>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_WhenMemberAlreadyRemoved_ShouldThrowNotFoundException()
    {
        // Arrange
        var autenticatorId = "auth123";
        var userId = Guid.NewGuid().ToString();
        var institutionId = Guid.NewGuid();
        var doctorAffiliationId = Guid.NewGuid();

        var user = CreateUser(userId, autenticatorId);
        var institution = CreateInstitution(institutionId);
        var group = CreateGroup(institutionId);
        var member = new GroupMember(group.Id, doctorAffiliationId);
        member.Remove(); // Already removed
        group.Members.Add(member);
        institution.Groups.Add(group);

        var doctorAffiliation = new DoctorAffiliation(institutionId, userId, null) { Id = doctorAffiliationId };

        var command = new SelfRemoveGroupMemberCommand(autenticatorId, group.Id, institutionId);

        _userRepositoryMock
            .Setup(r => r.GetUserByAutenticatorId(autenticatorId))
            .ReturnsAsync(user);

        _institutionRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<Institution, bool>>>(),
                                     It.IsAny<List<Expression<Func<Institution, object>>>>()))
            .ReturnsAsync(institution);

        _doctorAffiliationRepositoryMock
            .Setup(r => r.GetByInstitutionAndDoctorIdAsync(institutionId, userId))
            .ReturnsAsync(doctorAffiliation);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Membro não encontrado.");

        _institutionRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Institution>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldSetAuditLogId()
    {
        // Arrange
        var autenticatorId = "auth123";
        var userId = Guid.NewGuid().ToString();
        var institutionId = Guid.NewGuid();
        var doctorAffiliationId = Guid.NewGuid();

        var user = CreateUser(userId, autenticatorId);
        var institution = CreateInstitution(institutionId);
        var group = CreateGroup(institutionId);
        var member = new GroupMember(group.Id, doctorAffiliationId);
        group.Members.Add(member);
        institution.Groups.Add(group);

        var doctorAffiliation = new DoctorAffiliation(institutionId, userId, null) { Id = doctorAffiliationId };

        var command = new SelfRemoveGroupMemberCommand(autenticatorId, group.Id, institutionId);

        _userRepositoryMock
            .Setup(r => r.GetUserByAutenticatorId(autenticatorId))
            .ReturnsAsync(user);

        _institutionRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<Institution, bool>>>(),
                                     It.IsAny<List<Expression<Func<Institution, object>>>>()))
            .ReturnsAsync(institution);

        _doctorAffiliationRepositoryMock
            .Setup(r => r.GetByInstitutionAndDoctorIdAsync(institutionId, userId))
            .ReturnsAsync(doctorAffiliation);

        // Act
        await _handler.HandleAsync(command);

        // Assert
        command.Id.Should().NotBeNull();
        command.Id.Should().Be(member.Id);
    }

    private static User CreateUser(string userId, string autenticatorId)
    {
        return new User("Test User", "test@example.com", autenticatorId, UserTypeEnum.Doctor, "1234567890", "12345678900")
        {
            Id = userId
        };
    }

    private static PrivateInstitution CreateInstitution(Guid institutionId)
    {
        return new PrivateInstitution("Test Institution", "12345678000190")
        {
            Id = institutionId
        };
    }

    private static Group CreateGroup(Guid institutionId)
    {
        var group = new Group(institutionId, "Test Group", GroupTypeEnum.Generalist, null, null, "Test Description");
        return group;
    }
}
