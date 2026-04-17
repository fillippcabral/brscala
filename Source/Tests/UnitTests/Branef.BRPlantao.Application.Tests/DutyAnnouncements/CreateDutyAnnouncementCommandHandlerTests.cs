using Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;
using Branef.BRPlantao.Domain.DutyAnnouncements;
using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Branef.BRPlantao.Domain.DutyAnnouncements.Services;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.Domain.DutySchedules.Entities;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Entities;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Data;
using FluentAssertions;
using Moq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.Tests.DutyAnnouncements;

public class CreateDutyAnnouncementCommandHandlerTests
{
    private readonly Mock<IUnitOfWorkFactory> _unitOfWorkFactoryMock;
    private readonly Mock<IInstitutionRepository> _institutionRepositoryMock;
    private readonly Mock<IDutyAnnouncementRepository> _dutyAnnouncementRepositoryMock;
    private readonly Mock<ICreateDutyAnnouncementFactory> _createDutyAnnouncementFactoryMock;
    private readonly Mock<IDutyScheduleRepository> _dutyScheduleRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly CreateDutyAnnouncementCommandHandler _handler;

    public CreateDutyAnnouncementCommandHandlerTests()
    {
        _unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();
        _institutionRepositoryMock = new Mock<IInstitutionRepository>();
        _dutyAnnouncementRepositoryMock = new Mock<IDutyAnnouncementRepository>();
        _createDutyAnnouncementFactoryMock = new Mock<ICreateDutyAnnouncementFactory>();
        _dutyScheduleRepositoryMock = new Mock<IDutyScheduleRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        _unitOfWorkFactoryMock.Setup(x => x.Get(true, null)).Returns(_unitOfWorkMock.Object);

        _handler = new CreateDutyAnnouncementCommandHandler(
            _unitOfWorkFactoryMock.Object,
            _institutionRepositoryMock.Object,
            _dutyAnnouncementRepositoryMock.Object,
            _createDutyAnnouncementFactoryMock.Object,
            _dutyScheduleRepositoryMock.Object);
    }

    [Fact]
    public async Task HandleAsync_WithValidData_ShouldCreateDutyAnnouncement()
    {
        // Arrange
        var (institution, sector, duty, command) = CreateTestData();
        var announcement = CreateTestAnnouncement(institution.Id, sector.Id, duty.Id);

        SetupMocks(institution, duty, null, announcement);

        // Act
        await _handler.HandleAsync(command);

        // Assert
        command.Id.Should().Be(announcement.Id);
        _dutyAnnouncementRepositoryMock.Verify(r => r.AddAsync(announcement), Times.Once);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WhenInstitutionNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var command = CreateCommand();

        _institutionRepositoryMock
            .Setup(r => r.GetByAsync(
                It.IsAny<Expression<Func<Institution, bool>>>(),
                It.IsAny<List<Expression<Func<Institution, object>>>>()))
            .ReturnsAsync((Institution)null!);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Instituição não encontrada.");
    }

    [Fact]
    public async Task HandleAsync_WhenSectorNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var (institution, _, _, command) = CreateTestData();
        command.SectorId = Guid.NewGuid(); // Setor que não existe

        _institutionRepositoryMock
            .Setup(r => r.GetByAsync(
                It.IsAny<Expression<Func<Institution, bool>>>(),
                It.IsAny<List<Expression<Func<Institution, object>>>>()))
            .ReturnsAsync(institution);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Setor não encontrado nesta instituição.");
    }

    [Fact]
    public async Task HandleAsync_WhenDutyNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var (institution, sector, _, command) = CreateTestData();

        _institutionRepositoryMock
            .Setup(r => r.GetByAsync(
                It.IsAny<Expression<Func<Institution, bool>>>(),
                It.IsAny<List<Expression<Func<Institution, object>>>>()))
            .ReturnsAsync(institution);

        _institutionRepositoryMock
            .Setup(r => r.GetEntityAsync<Duty>(It.IsAny<Expression<Func<Duty, bool>>>()))
            .ReturnsAsync((Duty)null!);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Plantão não encontrado.");
    }

    [Fact]
    public async Task HandleAsync_WhenAnnouncementAlreadyExists_ShouldThrowBusinessException()
    {
        // Arrange
        var (institution, sector, duty, command) = CreateTestData();
        var existingAnnouncement = CreateTestAnnouncement(institution.Id, sector.Id, duty.Id);

        _institutionRepositoryMock
            .Setup(r => r.GetByAsync(
                It.IsAny<Expression<Func<Institution, bool>>>(),
                It.IsAny<List<Expression<Func<Institution, object>>>>()))
            .ReturnsAsync(institution);

        _institutionRepositoryMock
            .Setup(r => r.GetEntityAsync<Duty>(It.IsAny<Expression<Func<Duty, bool>>>()))
            .ReturnsAsync(duty);

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(), null))
            .ReturnsAsync(existingAnnouncement);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("Já existe um anúncio para este plantão.");
    }

    [Fact]
    public async Task HandleAsync_WhenDutyIsBlocked_ShouldThrowBusinessException()
    {
        // Arrange
        var (institution, sector, duty, command) = CreateTestData();
        duty.UpdateBlockedStatus(true);

        _institutionRepositoryMock
            .Setup(r => r.GetByAsync(
                It.IsAny<Expression<Func<Institution, bool>>>(),
                It.IsAny<List<Expression<Func<Institution, object>>>>()))
            .ReturnsAsync(institution);

        _institutionRepositoryMock
            .Setup(r => r.GetEntityAsync<Duty>(It.IsAny<Expression<Func<Duty, bool>>>()))
            .ReturnsAsync(duty);

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(), null))
            .ReturnsAsync((DutyAnnouncement)null!);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("O plantão está bloqueado e não pode ser alterado.");
    }

    [Fact]
    public async Task HandleAsync_WhenDutyIsAssigned_ShouldThrowBusinessException()
    {
        // Arrange
        var (institution, sector, duty, command) = CreateTestData();
        duty.AssignByDayDoctor("doctor-123");

        _institutionRepositoryMock
            .Setup(r => r.GetByAsync(
                It.IsAny<Expression<Func<Institution, bool>>>(),
                It.IsAny<List<Expression<Func<Institution, object>>>>()))
            .ReturnsAsync(institution);

        _institutionRepositoryMock
            .Setup(r => r.GetEntityAsync<Duty>(It.IsAny<Expression<Func<Duty, bool>>>()))
            .ReturnsAsync(duty);

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(), null))
            .ReturnsAsync((DutyAnnouncement)null!);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("O plantão já está alocado por um(a) médico(a) e não pode ser alterado.");
    }

    [Fact]
    public async Task HandleAsync_ShouldCallCreateDutyAnnouncementFactory()
    {
        // Arrange
        var (institution, sector, duty, command) = CreateTestData();
        var announcement = CreateTestAnnouncement(institution.Id, sector.Id, duty.Id);

        SetupMocks(institution, duty, null, announcement);

        // Act
        await _handler.HandleAsync(command);

        // Assert
        _createDutyAnnouncementFactoryMock.Verify(
            f => f.CreateAsync(It.IsAny<CreateDutyAnnouncemenDTO>(), institution, duty),
            Times.Once);
    }

    private static (Institution institution, Sector sector, Duty duty, CreateDutyAnnouncementCommand command) CreateTestData()
    {
        var institutionId = Guid.NewGuid();
        var sectorId = Guid.NewGuid();
        var dutyId = Guid.NewGuid();
        var scheduleId = Guid.NewGuid();

        var institution = new HeadInstitution("Hospital Teste", "12345678000100");
        SetPrivateProperty(institution, "Id", institutionId);

        var sector = new Sector(institutionId, "UTI", 1, true);
        SetPrivateProperty(sector, "Id", sectorId);
        institution.Sectors.Add(sector);

        var duty = new Duty(Guid.NewGuid(), scheduleId, DateTime.UtcNow.AddDays(7));
        SetPrivateProperty(duty, "Id", dutyId);

        var command = new CreateDutyAnnouncementCommand
        {
            SectorId = sectorId,
            DutyId = dutyId,
            TargetType = DutyAnnouncementTargetTypeEnum.Public,
            ClosesOn = DateTime.UtcNow.AddDays(5),
            Description = "Plantão disponível"
        };
        command.SetInstitutionId(institutionId);

        return (institution, sector, duty, command);
    }

    private static CreateDutyAnnouncementCommand CreateCommand()
    {
        var command = new CreateDutyAnnouncementCommand
        {
            SectorId = Guid.NewGuid(),
            DutyId = Guid.NewGuid(),
            TargetType = DutyAnnouncementTargetTypeEnum.Public,
            ClosesOn = DateTime.UtcNow.AddDays(5),
            Description = "Plantão disponível"
        };
        command.SetInstitutionId(Guid.NewGuid());
        return command;
    }

    private static DutyAnnouncement CreateTestAnnouncement(Guid institutionId, Guid sectorId, Guid dutyId)
    {
        return DutyAnnouncement.CreatePublic(
            institutionId,
            sectorId,
            dutyId,
            DateTime.UtcNow.AddDays(7),
            DateTime.UtcNow.AddDays(5),
            "Plantão disponível",
            false);
    }

    private void SetupMocks(Institution institution, Duty duty, DutyAnnouncement? existingAnnouncement, DutyAnnouncement newAnnouncement)
    {
        _institutionRepositoryMock
            .Setup(r => r.GetByAsync(
                It.IsAny<Expression<Func<Institution, bool>>>(),
                It.IsAny<List<Expression<Func<Institution, object>>>>()))
            .ReturnsAsync(institution);

        _institutionRepositoryMock
            .Setup(r => r.GetEntityAsync<Duty>(It.IsAny<Expression<Func<Duty, bool>>>()))
            .ReturnsAsync(duty);

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(), null))
            .ReturnsAsync(existingAnnouncement!);

        _createDutyAnnouncementFactoryMock
            .Setup(f => f.CreateAsync(It.IsAny<CreateDutyAnnouncemenDTO>(), institution, duty))
            .ReturnsAsync(newAnnouncement);
    }

    private static void SetPrivateProperty<T>(T obj, string propertyName, object value)
    {
        var property = typeof(T).GetProperty(propertyName);
        if (property != null && property.CanWrite)
        {
            property.SetValue(obj, value);
        }
        else
        {
            var baseType = typeof(T).BaseType;
            while (baseType != null)
            {
                property = baseType.GetProperty(propertyName);
                if (property != null)
                {
                    property.SetValue(obj, value);
                    break;
                }
                baseType = baseType.BaseType;
            }
        }
    }
}
