using Branef.BRPlantao.Application.DutyAnnouncements.QueryHandlers;
using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Data;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.DutyAnnouncements;

public class GetDutyAnnouncementsByInstitutionQueryHandlerTests
{
    #region Query Tests

    [Fact]
    public void Query_WhenInstitutionIdIsSet_ShouldStoreInstitutionId()
    {
        // Arrange
        var institutionId = Guid.NewGuid();

        // Act
        var query = new GetDutyAnnouncementsByInstitutionQuery
        {
            InstitutionId = institutionId
        };

        // Assert
        query.InstitutionId.Should().Be(institutionId);
    }

    [Fact]
    public void Query_WhenPaginationNotSet_ShouldUseDefaults()
    {
        // Arrange & Act
        var query = new GetDutyAnnouncementsByInstitutionQuery
        {
            InstitutionId = Guid.NewGuid()
        };

        // Assert
        query.Page.Should().Be(1);
        query.PageSize.Should().Be(20);
    }

    [Fact]
    public void Query_WhenPaginationIsSet_ShouldStoreValues()
    {
        // Arrange & Act
        var query = new GetDutyAnnouncementsByInstitutionQuery
        {
            InstitutionId = Guid.NewGuid(),
            Page = 3,
            PageSize = 50
        };

        // Assert
        query.Page.Should().Be(3);
        query.PageSize.Should().Be(50);
    }

    [Fact]
    public void Query_WhenMonthIsSet_ShouldStoreValue()
    {
        // Arrange & Act
        var query = new GetDutyAnnouncementsByInstitutionQuery
        {
            InstitutionId = Guid.NewGuid(),
            Month = 6
        };

        // Assert
        query.Month.Should().Be(6);
    }

    [Fact]
    public void Query_WhenYearIsSet_ShouldStoreValue()
    {
        // Arrange & Act
        var query = new GetDutyAnnouncementsByInstitutionQuery
        {
            InstitutionId = Guid.NewGuid(),
            Year = 2024
        };

        // Assert
        query.Year.Should().Be(2024);
    }

    [Fact]
    public void Query_WhenShiftIdIsSet_ShouldStoreValue()
    {
        // Arrange
        var shiftId = Guid.NewGuid();

        // Act
        var query = new GetDutyAnnouncementsByInstitutionQuery
        {
            InstitutionId = Guid.NewGuid(),
            ShiftId = shiftId
        };

        // Assert
        query.ShiftId.Should().Be(shiftId);
    }

    [Fact]
    public void Query_WhenSpecialtyIdIsSet_ShouldStoreValue()
    {
        // Arrange & Act
        var query = new GetDutyAnnouncementsByInstitutionQuery
        {
            InstitutionId = Guid.NewGuid(),
            SpecialtyId = 5
        };

        // Assert
        query.SpecialtyId.Should().Be(5);
    }

    [Fact]
    public void Query_WhenSectorIdIsSet_ShouldStoreValue()
    {
        // Arrange
        var sectorId = Guid.NewGuid();

        // Act
        var query = new GetDutyAnnouncementsByInstitutionQuery
        {
            InstitutionId = Guid.NewGuid(),
            SectorId = sectorId
        };

        // Assert
        query.SectorId.Should().Be(sectorId);
    }

    [Fact]
    public void Query_WhenStatusIsSet_ShouldStoreValue()
    {
        // Arrange & Act
        var query = new GetDutyAnnouncementsByInstitutionQuery
        {
            InstitutionId = Guid.NewGuid(),
            Status = DutyAnnouncementStatusEnum.Open
        };

        // Assert
        query.Status.Should().Be(DutyAnnouncementStatusEnum.Open);
    }

    [Fact]
    public void Query_WhenOrderByNotSet_ShouldDefaultToDutyExecutionDate()
    {
        // Arrange & Act
        var query = new GetDutyAnnouncementsByInstitutionQuery
        {
            InstitutionId = Guid.NewGuid()
        };

        // Assert
        query.OrderBy.Should().Be(GetDutyAnnouncementsByInstitutionQueryOrderBy.DutyExecutionDate);
    }

    [Fact]
    public void Query_WhenOrderByDirectionNotSet_ShouldDefaultToDesc()
    {
        // Arrange & Act
        var query = new GetDutyAnnouncementsByInstitutionQuery
        {
            InstitutionId = Guid.NewGuid()
        };

        // Assert
        query.OrderByDirection.Should().Be(SortDirection.Desc);
    }

    [Fact]
    public void Query_WhenOrderByIsSet_ShouldStoreValue()
    {
        // Arrange & Act
        var query = new GetDutyAnnouncementsByInstitutionQuery
        {
            InstitutionId = Guid.NewGuid(),
            OrderBy = GetDutyAnnouncementsByInstitutionQueryOrderBy.Value
        };

        // Assert
        query.OrderBy.Should().Be(GetDutyAnnouncementsByInstitutionQueryOrderBy.Value);
    }

    [Fact]
    public void Query_WhenOrderByDirectionIsSet_ShouldStoreValue()
    {
        // Arrange & Act
        var query = new GetDutyAnnouncementsByInstitutionQuery
        {
            InstitutionId = Guid.NewGuid(),
            OrderByDirection = SortDirection.Asc
        };

        // Assert
        query.OrderByDirection.Should().Be(SortDirection.Asc);
    }

    [Fact]
    public void Query_WhenAllFiltersAreSet_ShouldStoreAllValues()
    {
        // Arrange
        var institutionId = Guid.NewGuid();
        var shiftId = Guid.NewGuid();
        var sectorId = Guid.NewGuid();

        // Act
        var query = new GetDutyAnnouncementsByInstitutionQuery
        {
            InstitutionId = institutionId,
            Month = 12,
            Year = 2024,
            ShiftId = shiftId,
            SpecialtyId = 10,
            SectorId = sectorId,
            Status = DutyAnnouncementStatusEnum.Closed,
            OrderBy = GetDutyAnnouncementsByInstitutionQueryOrderBy.ClosesOn,
            OrderByDirection = SortDirection.Asc,
            Page = 2,
            PageSize = 30
        };

        // Assert
        query.InstitutionId.Should().Be(institutionId);
        query.Month.Should().Be(12);
        query.Year.Should().Be(2024);
        query.ShiftId.Should().Be(shiftId);
        query.SpecialtyId.Should().Be(10);
        query.SectorId.Should().Be(sectorId);
        query.Status.Should().Be(DutyAnnouncementStatusEnum.Closed);
        query.OrderBy.Should().Be(GetDutyAnnouncementsByInstitutionQueryOrderBy.ClosesOn);
        query.OrderByDirection.Should().Be(SortDirection.Asc);
        query.Page.Should().Be(2);
        query.PageSize.Should().Be(30);
    }

    [Fact]
    public void Query_WhenNoFiltersAreSet_ShouldHaveDefaultValues()
    {
        // Arrange & Act
        var query = new GetDutyAnnouncementsByInstitutionQuery
        {
            InstitutionId = Guid.NewGuid()
        };

        // Assert
        query.Month.Should().BeNull();
        query.Year.Should().BeNull();
        query.ShiftId.Should().BeNull();
        query.SpecialtyId.Should().BeNull();
        query.SectorId.Should().BeNull();
        query.Status.Should().BeNull();
    }

    #endregion

    #region Request Tests

    [Fact]
    public void Request_WhenPaginationNotSet_ShouldUseDefaults()
    {
        // Arrange & Act
        var request = new GetDutyAnnouncementsByInstitutionRequest();

        // Assert
        request.Page.Should().Be(1);
        request.PageSize.Should().Be(20);
    }

    [Fact]
    public void Request_WhenAllFiltersAreSet_ShouldStoreAllValues()
    {
        // Arrange
        var shiftId = Guid.NewGuid();
        var sectorId = Guid.NewGuid();

        // Act
        var request = new GetDutyAnnouncementsByInstitutionRequest
        {
            Month = 6,
            Year = 2024,
            ShiftId = shiftId,
            SpecialtyId = 15,
            SectorId = sectorId,
            Status = DutyAnnouncementStatusEnum.PendingApproval,
            OrderBy = GetDutyAnnouncementsByInstitutionQueryOrderBy.DutyName,
            OrderByDirection = SortDirection.Asc,
            Page = 5,
            PageSize = 25
        };

        // Assert
        request.Month.Should().Be(6);
        request.Year.Should().Be(2024);
        request.ShiftId.Should().Be(shiftId);
        request.SpecialtyId.Should().Be(15);
        request.SectorId.Should().Be(sectorId);
        request.Status.Should().Be(DutyAnnouncementStatusEnum.PendingApproval);
        request.OrderBy.Should().Be(GetDutyAnnouncementsByInstitutionQueryOrderBy.DutyName);
        request.OrderByDirection.Should().Be(SortDirection.Asc);
        request.Page.Should().Be(5);
        request.PageSize.Should().Be(25);
    }

    #endregion

    #region ResultItem Tests

    [Fact]
    public void ResultItem_WhenCreated_ShouldStoreBasicProperties()
    {
        // Arrange
        var id = Guid.NewGuid();
        var executionDate = DateTime.Today.AddDays(5);
        var closesOn = DateTime.Today.AddDays(3);

        // Act
        var item = new GetDutyAnnouncementsByInstitutionItem
        {
            Id = id,
            DutyExecutionDate = executionDate,
            DutyName = "Plantão UTI",
            ShiftName = "Manhã",
            ShiftStartTime = new TimeSpan(8, 0, 0),
            ShiftEndTime = new TimeSpan(14, 0, 0),
            SectorName = "UTI Adulto",
            Value = 1500.00m,
            ClosesOn = closesOn,
            Status = DutyAnnouncementStatusEnum.Open,
            AnnouncementTargetType = DutyAnnouncementTargetTypeEnum.Public
        };

        // Assert
        item.Id.Should().Be(id);
        item.DutyExecutionDate.Should().Be(executionDate);
        item.DutyName.Should().Be("Plantão UTI");
        item.ShiftName.Should().Be("Manhã");
        item.ShiftStartTime.Should().Be(new TimeSpan(8, 0, 0));
        item.ShiftEndTime.Should().Be(new TimeSpan(14, 0, 0));
        item.SectorName.Should().Be("UTI Adulto");
        item.Value.Should().Be(1500.00m);
        item.ClosesOn.Should().Be(closesOn);
        item.Status.Should().Be(DutyAnnouncementStatusEnum.Open);
        item.AnnouncementTargetType.Should().Be(DutyAnnouncementTargetTypeEnum.Public);
    }

    [Fact]
    public void ResultItem_WhenStatusIsOpen_ShouldReturnCorrectDescription()
    {
        // Arrange
        var item = new GetDutyAnnouncementsByInstitutionItem
        {
            Status = DutyAnnouncementStatusEnum.Open
        };

        // Act
        var description = item.StatusDescription;

        // Assert
        description.Should().Be(DutyAnnouncementStatusEnum.Open.GetDescription());
    }

    [Fact]
    public void ResultItem_WhenStatusIsPendingApproval_ShouldReturnCorrectDescription()
    {
        // Arrange
        var item = new GetDutyAnnouncementsByInstitutionItem
        {
            Status = DutyAnnouncementStatusEnum.PendingApproval
        };

        // Act
        var description = item.StatusDescription;

        // Assert
        description.Should().Be(DutyAnnouncementStatusEnum.PendingApproval.GetDescription());
    }

    [Fact]
    public void ResultItem_WhenStatusIsClosed_ShouldReturnCorrectDescription()
    {
        // Arrange
        var item = new GetDutyAnnouncementsByInstitutionItem
        {
            Status = DutyAnnouncementStatusEnum.Closed
        };

        // Act
        var description = item.StatusDescription;

        // Assert
        description.Should().Be(DutyAnnouncementStatusEnum.Closed.GetDescription());
    }

    [Fact]
    public void ResultItem_WhenAnnouncementTargetTypeIsPublic_ShouldReturnCorrectDescription()
    {
        // Arrange
        var item = new GetDutyAnnouncementsByInstitutionItem
        {
            AnnouncementTargetType = DutyAnnouncementTargetTypeEnum.Public
        };

        // Act
        var description = item.AnnouncementTargetTypeDescription;

        // Assert
        description.Should().Be(DutyAnnouncementTargetTypeEnum.Public.GetDescription());
    }

    [Fact]
    public void ResultItem_WhenAnnouncementTargetTypeIsGroup_ShouldReturnCorrectDescription()
    {
        // Arrange
        var item = new GetDutyAnnouncementsByInstitutionItem
        {
            AnnouncementTargetType = DutyAnnouncementTargetTypeEnum.Group
        };

        // Act
        var description = item.AnnouncementTargetTypeDescription;

        // Assert
        description.Should().Be(DutyAnnouncementTargetTypeEnum.Group.GetDescription());
    }

    [Fact]
    public void ResultItem_WhenAnnouncementTargetTypeIsSpecificDoctor_ShouldReturnCorrectDescription()
    {
        // Arrange
        var item = new GetDutyAnnouncementsByInstitutionItem
        {
            AnnouncementTargetType = DutyAnnouncementTargetTypeEnum.SpecificDoctor
        };

        // Act
        var description = item.AnnouncementTargetTypeDescription;

        // Assert
        description.Should().Be(DutyAnnouncementTargetTypeEnum.SpecificDoctor.GetDescription());
    }

    [Fact]
    public void ResultItem_WhenAnnouncerIsSet_ShouldStoreAnnouncerProperties()
    {
        // Arrange
        var announcerId = "announcer-123";
        var announcerName = "Dr. João Silva";

        // Act
        var item = new GetDutyAnnouncementsByInstitutionItem
        {
            AnnouncerUserDoctorId = announcerId,
            AnnouncerUserDoctorName = announcerName
        };

        // Assert
        item.AnnouncerUserDoctorId.Should().Be(announcerId);
        item.AnnouncerUserDoctorName.Should().Be(announcerName);
    }

    [Fact]
    public void ResultItem_WhenInterestedIsSet_ShouldStoreInterestedProperties()
    {
        // Arrange
        var interestedId = "interested-456";
        var interestedName = "Dra. Maria Santos";

        // Act
        var item = new GetDutyAnnouncementsByInstitutionItem
        {
            InterestedUserDoctorId = interestedId,
            InterestedUserDoctorName = interestedName
        };

        // Assert
        item.InterestedUserDoctorId.Should().Be(interestedId);
        item.InterestedUserDoctorName.Should().Be(interestedName);
    }

    [Fact]
    public void ResultItem_WhenNoAnnouncerOrInterested_ShouldAllowNullValues()
    {
        // Arrange & Act
        var item = new GetDutyAnnouncementsByInstitutionItem
        {
            Id = Guid.NewGuid(),
            Status = DutyAnnouncementStatusEnum.Open,
            AnnouncementTargetType = DutyAnnouncementTargetTypeEnum.Public,
            AnnouncerUserDoctorId = null,
            AnnouncerUserDoctorName = null,
            InterestedUserDoctorId = null,
            InterestedUserDoctorName = null
        };

        // Assert
        item.AnnouncerUserDoctorId.Should().BeNull();
        item.AnnouncerUserDoctorName.Should().BeNull();
        item.InterestedUserDoctorId.Should().BeNull();
        item.InterestedUserDoctorName.Should().BeNull();
    }

    [Fact]
    public void ResultItem_WhenFullyPopulated_ShouldStoreAllProperties()
    {
        // Arrange
        var id = Guid.NewGuid();
        var executionDate = DateTime.Today.AddDays(7);
        var closesOn = DateTime.Today.AddDays(5);

        // Act
        var item = new GetDutyAnnouncementsByInstitutionItem
        {
            Id = id,
            DutyExecutionDate = executionDate,
            DutyName = "Plantão Noturno UTI",
            ShiftName = "Noite",
            ShiftStartTime = new TimeSpan(20, 0, 0),
            ShiftEndTime = new TimeSpan(8, 0, 0),
            AnnouncementTargetType = DutyAnnouncementTargetTypeEnum.Group,
            SectorName = "UTI Neonatal",
            Value = 2500.00m,
            ClosesOn = closesOn,
            Status = DutyAnnouncementStatusEnum.PendingApproval,
            AnnouncerUserDoctorId = "announcer-id",
            AnnouncerUserDoctorName = "Dr. Carlos Ferreira",
            InterestedUserDoctorId = "interested-id",
            InterestedUserDoctorName = "Dra. Ana Paula"
        };

        // Assert
        item.Id.Should().Be(id);
        item.DutyExecutionDate.Should().Be(executionDate);
        item.DutyName.Should().Be("Plantão Noturno UTI");
        item.ShiftName.Should().Be("Noite");
        item.ShiftStartTime.Should().Be(new TimeSpan(20, 0, 0));
        item.ShiftEndTime.Should().Be(new TimeSpan(8, 0, 0));
        item.AnnouncementTargetType.Should().Be(DutyAnnouncementTargetTypeEnum.Group);
        item.AnnouncementTargetTypeDescription.Should().Be(DutyAnnouncementTargetTypeEnum.Group.GetDescription());
        item.SectorName.Should().Be("UTI Neonatal");
        item.Value.Should().Be(2500.00m);
        item.ClosesOn.Should().Be(closesOn);
        item.Status.Should().Be(DutyAnnouncementStatusEnum.PendingApproval);
        item.StatusDescription.Should().Be(DutyAnnouncementStatusEnum.PendingApproval.GetDescription());
        item.AnnouncerUserDoctorId.Should().Be("announcer-id");
        item.AnnouncerUserDoctorName.Should().Be("Dr. Carlos Ferreira");
        item.InterestedUserDoctorId.Should().Be("interested-id");
        item.InterestedUserDoctorName.Should().Be("Dra. Ana Paula");
    }

    #endregion

    #region Result Tests

    [Fact]
    public void Result_WhenCreatedWithDefaultConstructor_ShouldBeEmpty()
    {
        // Arrange & Act
        var result = new GetDutyAnnouncementsByInstitutionResult();

        // Assert
        result.TotalCount.Should().Be(0);
        result.Itens.Should().BeEmpty();
    }

    [Fact]
    public void Result_WhenPaginationPropertiesSet_ShouldStoreValues()
    {
        // Arrange & Act
        var result = new GetDutyAnnouncementsByInstitutionResult
        {
            Page = 2,
            PageSize = 15,
            TotalCount = 45
        };

        // Assert
        result.Page.Should().Be(2);
        result.PageSize.Should().Be(15);
        result.TotalCount.Should().Be(45);
    }

    [Fact]
    public void Result_WhenTotalCountAndPageSizeSet_ShouldCalculateTotalPagesCorrectly()
    {
        // Arrange
        var result = new GetDutyAnnouncementsByInstitutionResult
        {
            Page = 1,
            PageSize = 20,
            TotalCount = 50
        };

        // Act
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.TotalPages.Should().Be(3);
    }

    [Fact]
    public void Result_WhenTotalCountEqualsPageSize_ShouldHaveOnePage()
    {
        // Arrange
        var result = new GetDutyAnnouncementsByInstitutionResult
        {
            Page = 1,
            PageSize = 20,
            TotalCount = 20
        };

        // Act
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.TotalPages.Should().Be(1);
    }

    [Fact]
    public void Result_WhenTotalCountIsZero_ShouldHaveZeroPages()
    {
        // Arrange
        var result = new GetDutyAnnouncementsByInstitutionResult
        {
            Page = 1,
            PageSize = 20,
            TotalCount = 0
        };

        // Act
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.TotalPages.Should().Be(0);
    }

    [Fact]
    public void Result_WhenTotalCountNotDivisibleByPageSize_ShouldRoundUpTotalPages()
    {
        // Arrange
        var result = new GetDutyAnnouncementsByInstitutionResult
        {
            Page = 1,
            PageSize = 20,
            TotalCount = 35
        };

        // Act
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.TotalPages.Should().Be(2);
    }

    [Fact]
    public void Result_WhenItemsAdded_ShouldContainItems()
    {
        // Arrange
        var result = new GetDutyAnnouncementsByInstitutionResult();
        var item1 = new GetDutyAnnouncementsByInstitutionItem
        {
            Id = Guid.NewGuid(),
            DutyName = "Plantão 1",
            Status = DutyAnnouncementStatusEnum.Open,
            AnnouncementTargetType = DutyAnnouncementTargetTypeEnum.Public
        };
        var item2 = new GetDutyAnnouncementsByInstitutionItem
        {
            Id = Guid.NewGuid(),
            DutyName = "Plantão 2",
            Status = DutyAnnouncementStatusEnum.Closed,
            AnnouncementTargetType = DutyAnnouncementTargetTypeEnum.Group
        };

        // Act
        result.Itens.Add(item1);
        result.Itens.Add(item2);

        // Assert
        result.Itens.Should().HaveCount(2);
        result.Itens.Should().Contain(item1);
        result.Itens.Should().Contain(item2);
    }

    [Fact]
    public void Result_WhenFullyPopulated_ShouldContainAllData()
    {
        // Arrange
        var item = new GetDutyAnnouncementsByInstitutionItem
        {
            Id = Guid.NewGuid(),
            DutyExecutionDate = DateTime.Today,
            DutyName = "Plantão Teste",
            ShiftName = "Manhã",
            ShiftStartTime = new TimeSpan(8, 0, 0),
            ShiftEndTime = new TimeSpan(14, 0, 0),
            AnnouncementTargetType = DutyAnnouncementTargetTypeEnum.Public,
            SectorName = "Emergência",
            Value = 1000.00m,
            ClosesOn = DateTime.Today.AddDays(2),
            Status = DutyAnnouncementStatusEnum.Open
        };

        // Act
        var result = new GetDutyAnnouncementsByInstitutionResult
        {
            Page = 1,
            PageSize = 20,
            TotalCount = 1,
            TotalPages = 1
        };
        result.Itens.Add(item);

        // Assert
        result.Page.Should().Be(1);
        result.PageSize.Should().Be(20);
        result.TotalCount.Should().Be(1);
        result.TotalPages.Should().Be(1);
        result.Itens.Should().HaveCount(1);
        result.Itens.First().DutyName.Should().Be("Plantão Teste");
    }

    #endregion

    #region OrderBy Enum Tests

    [Fact]
    public void OrderByEnum_ShouldHaveCorrectValues()
    {
        // Assert
        ((int)GetDutyAnnouncementsByInstitutionQueryOrderBy.DutyExecutionDate).Should().Be(1);
        ((int)GetDutyAnnouncementsByInstitutionQueryOrderBy.ClosesOn).Should().Be(2);
        ((int)GetDutyAnnouncementsByInstitutionQueryOrderBy.Value).Should().Be(3);
        ((int)GetDutyAnnouncementsByInstitutionQueryOrderBy.DutyName).Should().Be(4);
    }

    #endregion
}
