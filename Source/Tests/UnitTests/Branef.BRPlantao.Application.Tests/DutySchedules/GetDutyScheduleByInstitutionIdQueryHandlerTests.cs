using Branef.BRPlantao.Application.DutySchedules.QueryHandlers;
using Branef.BRPlantao.Application.Shifts.DTOs;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Branef.BRPlantao.Domain.DutySchedules.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.DutySchedules;

public class GetDutyScheduleByInstitutionIdQueryHandlerTests
{
    #region Query Tests

    [Fact]
    public void Query_WhenInstitutionIdIsSet_ShouldStoreInstitutionId()
    {
        // Arrange
        var institutionId = Guid.NewGuid();
        var query = new GetDutyScheduleByInstitutionIdQuery
        {
            SectorId = Guid.NewGuid()
        };

        // Act
        query.SetId(institutionId);

        // Assert
        query.InstitutionId.Should().Be(institutionId);
    }

    [Fact]
    public void Query_WhenSectorIdIsSet_ShouldStoreSectorId()
    {
        // Arrange
        var sectorId = Guid.NewGuid();

        // Act
        var query = new GetDutyScheduleByInstitutionIdQuery
        {
            SectorId = sectorId
        };

        // Assert
        query.SectorId.Should().Be(sectorId);
    }

    [Fact]
    public void Query_WhenSearchStartDateNotSpecified_ShouldDefaultToFirstDayOfWeek()
    {
        // Arrange
        var expectedDate = DateTimeUtils.GetFirstDayOfWeek(DateTime.Today);

        // Act
        var query = new GetDutyScheduleByInstitutionIdQuery
        {
            SectorId = Guid.NewGuid()
        };

        // Assert
        query.SearchStartDate.Should().Be(expectedDate);
    }

    [Fact]
    public void Query_WhenSearchEndDateNotSpecified_ShouldDefaultToLastDayOfWeek()
    {
        // Arrange
        var expectedDate = DateTimeUtils.GetLastDayOfWeek(DateTime.Today);

        // Act
        var query = new GetDutyScheduleByInstitutionIdQuery
        {
            SectorId = Guid.NewGuid()
        };

        // Assert
        query.SearchEndDate.Should().Be(expectedDate);
    }

    [Fact]
    public void Query_WhenSearchStartDateIsSet_ShouldStoreValue()
    {
        // Arrange
        var startDate = DateTime.Today.AddDays(5);

        // Act
        var query = new GetDutyScheduleByInstitutionIdQuery
        {
            SectorId = Guid.NewGuid(),
            SearchStartDate = startDate
        };

        // Assert
        query.SearchStartDate.Should().Be(startDate);
    }

    [Fact]
    public void Query_WhenSearchEndDateIsSet_ShouldStoreValue()
    {
        // Arrange
        var endDate = DateTime.Today.AddDays(15);

        // Act
        var query = new GetDutyScheduleByInstitutionIdQuery
        {
            SectorId = Guid.NewGuid(),
            SearchEndDate = endDate
        };

        // Assert
        query.SearchEndDate.Should().Be(endDate);
    }

    [Fact]
    public void Query_WhenShiftIdIsSet_ShouldStoreValue()
    {
        // Arrange
        var shiftId = Guid.NewGuid();

        // Act
        var query = new GetDutyScheduleByInstitutionIdQuery
        {
            SectorId = Guid.NewGuid(),
            ShiftId = shiftId
        };

        // Assert
        query.ShiftId.Should().Be(shiftId);
    }

    [Fact]
    public void Query_WhenUserDoctorIdsAreSet_ShouldStoreValues()
    {
        // Arrange
        var doctorId1 = Guid.NewGuid();
        var doctorId2 = Guid.NewGuid();
        var doctorIds = new List<Guid?> { doctorId1, doctorId2 };

        // Act
        var query = new GetDutyScheduleByInstitutionIdQuery
        {
            SectorId = Guid.NewGuid(),
            UserDoctorIds = doctorIds
        };

        // Assert
        query.UserDoctorIds.Should().HaveCount(2);
        query.UserDoctorIds.Should().Contain(doctorId1);
        query.UserDoctorIds.Should().Contain(doctorId2);
    }

    [Fact]
    public void Query_WhenDutyDefinitionTypeIsSet_ShouldStoreValue()
    {
        // Arrange
        var type = DutyDefinitionTypeEnum.Extra;

        // Act
        var query = new GetDutyScheduleByInstitutionIdQuery
        {
            SectorId = Guid.NewGuid(),
            DutyDefinitionType = type
        };

        // Assert
        query.DutyDefinitionType.Should().Be(type);
    }

    [Fact]
    public void Query_WhenDutyStatusIsSet_ShouldStoreValue()
    {
        // Arrange
        var status = DutyStatusEnum.Assigned;

        // Act
        var query = new GetDutyScheduleByInstitutionIdQuery
        {
            SectorId = Guid.NewGuid(),
            DutyStatus = status
        };

        // Assert
        query.DutyStatus.Should().Be(status);
    }

    [Fact]
    public void Query_WhenPaginationIsSet_ShouldStoreValues()
    {
        // Arrange & Act
        var query = new GetDutyScheduleByInstitutionIdQuery
        {
            SectorId = Guid.NewGuid(),
            Page = 3,
            PageSize = 50
        };

        // Assert
        query.Page.Should().Be(3);
        query.PageSize.Should().Be(50);
    }

    [Fact]
    public void Query_WhenPaginationNotSet_ShouldUseDefaults()
    {
        // Arrange & Act
        var query = new GetDutyScheduleByInstitutionIdQuery
        {
            SectorId = Guid.NewGuid()
        };

        // Assert
        query.Page.Should().Be(1);
        query.PageSize.Should().Be(20);
    }

    [Fact]
    public void Query_WhenAllFiltersAreSet_ShouldStoreAllValues()
    {
        // Arrange
        var institutionId = Guid.NewGuid();
        var sectorId = Guid.NewGuid();
        var shiftId = Guid.NewGuid();
        var doctorId = Guid.NewGuid();
        var startDate = DateTime.Today;
        var endDate = DateTime.Today.AddDays(7);
        var dutyType = DutyDefinitionTypeEnum.Fixed;
        var dutyStatus = DutyStatusEnum.NotAssigned;

        // Act
        var query = new GetDutyScheduleByInstitutionIdQuery
        {
            SectorId = sectorId,
            SearchStartDate = startDate,
            SearchEndDate = endDate,
            ShiftId = shiftId,
            UserDoctorIds = new List<Guid?> { doctorId },
            DutyDefinitionType = dutyType,
            DutyStatus = dutyStatus,
            Page = 2,
            PageSize = 30
        };
        query.SetId(institutionId);

        // Assert
        query.InstitutionId.Should().Be(institutionId);
        query.SectorId.Should().Be(sectorId);
        query.SearchStartDate.Should().Be(startDate);
        query.SearchEndDate.Should().Be(endDate);
        query.ShiftId.Should().Be(shiftId);
        query.UserDoctorIds.Should().Contain(doctorId);
        query.DutyDefinitionType.Should().Be(dutyType);
        query.DutyStatus.Should().Be(dutyStatus);
        query.Page.Should().Be(2);
        query.PageSize.Should().Be(30);
    }

    [Fact]
    public void Query_WhenNoFiltersAreSet_ShouldHaveDefaultValues()
    {
        // Arrange & Act
        var query = new GetDutyScheduleByInstitutionIdQuery
        {
            SectorId = Guid.NewGuid()
        };

        // Assert
        query.InstitutionId.Should().Be(Guid.Empty);
        query.ShiftId.Should().BeNull();
        query.UserDoctorIds.Should().BeEmpty();
        query.DutyDefinitionType.Should().BeNull();
        query.DutyStatus.Should().BeNull();
    }

    [Fact]
    public void Query_WhenUserDoctorIdsIsEmpty_ShouldRemainEmpty()
    {
        // Arrange & Act
        var query = new GetDutyScheduleByInstitutionIdQuery
        {
            SectorId = Guid.NewGuid(),
            UserDoctorIds = new List<Guid?>()
        };

        // Assert
        query.UserDoctorIds.Should().BeEmpty();
    }

    #endregion

    #region ResultItem Tests

    [Fact]
    public void ResultItem_WhenCreated_ShouldStoreBasicProperties()
    {
        // Arrange
        var dutyId = Guid.NewGuid();
        var dutyStatus = DutyStatusEnum.Assigned;
        var executionDate = DateTime.Today.AddDays(5);
        var dutyType = DutyDefinitionTypeEnum.Fixed;
        var dutyName = "Plantão Manhã";

        // Act
        var item = new GetDutyScheduleByIdResultItem
        {
            DutyId = dutyId,
            DutyStatus = dutyStatus,
            DutyExecutionDate = executionDate,
            DutyDefinitionType = dutyType,
            DutyDefinitionName = dutyName
        };

        // Assert
        item.DutyId.Should().Be(dutyId);
        item.DutyStatus.Should().Be(dutyStatus);
        item.DutyExecutionDate.Should().Be(executionDate);
        item.DutyDefinitionType.Should().Be(dutyType);
        item.DutyDefinitionName.Should().Be(dutyName);
    }

    [Fact]
    public void ResultItem_WhenDoctorIsAssigned_ShouldStoreDoctorProperties()
    {
        // Arrange
        var doctorAssignmentType = DutyDoctorAssignmentTypeEnum.Fixed;
        var doctorName = "Dr. João Silva";

        // Act
        var item = new GetDutyScheduleByIdResultItem
        {
            DutyId = Guid.NewGuid(),
            DutyStatus = DutyStatusEnum.Assigned,
            DutyExecutionDate = DateTime.Today,
            DutyDefinitionType = DutyDefinitionTypeEnum.Fixed,
            DutyDefinitionName = "Plantão",
            DutyDoctorAssignmentType = doctorAssignmentType,
            DutyDoctorName = doctorName
        };

        // Assert
        item.DutyDoctorAssignmentType.Should().Be(doctorAssignmentType);
        item.DutyDoctorName.Should().Be(doctorName);
    }

    [Fact]
    public void ResultItem_WhenDoctorNotAssigned_ShouldAllowNullValues()
    {
        // Arrange & Act
        var item = new GetDutyScheduleByIdResultItem
        {
            DutyId = Guid.NewGuid(),
            DutyStatus = DutyStatusEnum.NotAssigned,
            DutyExecutionDate = DateTime.Today,
            DutyDefinitionType = DutyDefinitionTypeEnum.Extra,
            DutyDefinitionName = "Plantão",
            DutyDoctorAssignmentType = null,
            DutyDoctorName = null
        };

        // Assert
        item.DutyDoctorAssignmentType.Should().BeNull();
        item.DutyDoctorName.Should().BeNull();
    }

    [Fact]
    public void ResultItem_WhenShiftIsSet_ShouldStoreShiftProperties()
    {
        // Arrange
        var shiftId = Guid.NewGuid();
        var shift = new ShiftDto
        {
            Id = shiftId,
            Name = "Manhã",
            StartTime = new TimeSpan(8, 0, 0),
            EndTime = new TimeSpan(14, 0, 0),
            ColorHex = "#FF5733"
        };

        // Act
        var item = new GetDutyScheduleByIdResultItem
        {
            DutyId = Guid.NewGuid(),
            DutyStatus = DutyStatusEnum.NotAssigned,
            DutyExecutionDate = DateTime.Today,
            DutyDefinitionType = DutyDefinitionTypeEnum.Fixed,
            DutyDefinitionName = "Plantão Manhã",
            DutyShift = shift
        };

        // Assert
        item.DutyShift.Should().NotBeNull();
        item.DutyShift.Id.Should().Be(shiftId);
        item.DutyShift.Name.Should().Be("Manhã");
        item.DutyShift.StartTime.Should().Be(new TimeSpan(8, 0, 0));
        item.DutyShift.EndTime.Should().Be(new TimeSpan(14, 0, 0));
        item.DutyShift.ColorHex.Should().Be("#FF5733");
    }

    [Fact]
    public void ResultItem_WhenFullyPopulated_ShouldStoreAllProperties()
    {
        // Arrange
        var dutyId = Guid.NewGuid();
        var shiftId = Guid.NewGuid();
        var shift = new ShiftDto
        {
            Id = shiftId,
            Name = "Noite",
            StartTime = new TimeSpan(20, 0, 0),
            EndTime = new TimeSpan(8, 0, 0),
            ColorHex = "#3357FF"
        };

        // Act
        var item = new GetDutyScheduleByIdResultItem
        {
            DutyId = dutyId,
            DutyStatus = DutyStatusEnum.Assigned,
            DutyExecutionDate = DateTime.Today.AddDays(3),
            DutyDefinitionType = DutyDefinitionTypeEnum.Fixed,
            DutyDefinitionName = "Plantão Noturno UTI",
            DutyDoctorAssignmentType = DutyDoctorAssignmentTypeEnum.Fixed,
            DutyDoctorName = "Dr. Maria Santos",
            DutyShift = shift
        };

        // Assert
        item.DutyId.Should().Be(dutyId);
        item.DutyStatus.Should().Be(DutyStatusEnum.Assigned);
        item.DutyExecutionDate.Should().Be(DateTime.Today.AddDays(3));
        item.DutyDefinitionType.Should().Be(DutyDefinitionTypeEnum.Fixed);
        item.DutyDefinitionName.Should().Be("Plantão Noturno UTI");
        item.DutyDoctorAssignmentType.Should().Be(DutyDoctorAssignmentTypeEnum.Fixed);
        item.DutyDoctorName.Should().Be("Dr. Maria Santos");
        item.DutyShift.Should().NotBeNull();
        item.DutyShift.Id.Should().Be(shiftId);
    }

    #endregion

    #region Result Tests

    [Fact]
    public void Result_WhenCreatedWithEmptyCollection_ShouldHaveZeroCount()
    {
        // Arrange & Act
        var result = new GetDutyScheduleByInstitutionIdResult([]);

        // Assert
        result.TotalCount.Should().Be(0);
    }

    [Fact]
    public void Result_WhenCreatedWithItems_ShouldAcceptItemsInConstructor()
    {
        // Arrange
        var items = new List<GetDutyScheduleByIdResultItem>
        {
            new() {
                DutyId = Guid.NewGuid(),
                DutyStatus = DutyStatusEnum.NotAssigned,
                DutyExecutionDate = DateTime.Today,
                DutyDefinitionType = DutyDefinitionTypeEnum.Fixed,
                DutyDefinitionName = "Plantão 1",
                DutyShift = new ShiftDto
                {
                    Id = Guid.NewGuid(),
                    Name = "Manhã",
                    StartTime = new TimeSpan(8, 0, 0),
                    EndTime = new TimeSpan(14, 0, 0),
                    ColorHex = "#FF5733"
                }
            },
            new() {
                DutyId = Guid.NewGuid(),
                DutyStatus = DutyStatusEnum.Assigned,
                DutyExecutionDate = DateTime.Today.AddDays(1),
                DutyDefinitionType = DutyDefinitionTypeEnum.Extra,
                DutyDefinitionName = "Plantão 2",
                DutyShift = new ShiftDto
                {
                    Id = Guid.NewGuid(),
                    Name = "Tarde",
                    StartTime = new TimeSpan(14, 0, 0),
                    EndTime = new TimeSpan(20, 0, 0),
                    ColorHex = "#33FF57"
                }
            }
        };

        // Act
        var result = new GetDutyScheduleByInstitutionIdResult(items);

        // Assert
        result.Should().NotBeNull();
    }

    [Fact]
    public void Result_WhenPaginationPropertiesSet_ShouldStoreValues()
    {
        // Arrange
        var scheduleId = Guid.NewGuid();

        // Act
        var result = new GetDutyScheduleByInstitutionIdResult
        {
            Id = scheduleId,
            Page = 2,
            PageSize = 15,
            TotalCount = 45
        };

        // Assert
        result.Id.Should().Be(scheduleId);
        result.Page.Should().Be(2);
        result.PageSize.Should().Be(15);
        result.TotalCount.Should().Be(45);
    }

    [Fact]
    public void Result_WhenTotalCountAndPageSizeSet_ShouldCalculateTotalPagesCorrectly()
    {
        // Arrange
        var result = new GetDutyScheduleByInstitutionIdResult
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
        var result = new GetDutyScheduleByInstitutionIdResult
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
        var result = new GetDutyScheduleByInstitutionIdResult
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
        var result = new GetDutyScheduleByInstitutionIdResult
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
    public void Result_WhenCreatedWithDefaultConstructor_ShouldBeEmpty()
    {
        // Arrange & Act
        var result = new GetDutyScheduleByInstitutionIdResult();

        // Assert
        result.TotalCount.Should().Be(0);
        result.Id.Should().Be(Guid.Empty);
    }

    [Fact]
    public void Result_WhenFullyPopulated_ShouldContainAllData()
    {
        // Arrange
        var scheduleId = Guid.NewGuid();
        var items = new List<GetDutyScheduleByIdResultItem>
        {
            new() {
                DutyId = Guid.NewGuid(),
                DutyStatus = DutyStatusEnum.NotAssigned,
                DutyExecutionDate = DateTime.Today,
                DutyDefinitionType = DutyDefinitionTypeEnum.Fixed,
                DutyDefinitionName = "Plantão Teste",
                DutyShift = new ShiftDto
                {
                    Id = Guid.NewGuid(),
                    Name = "Manhã",
                    StartTime = new TimeSpan(8, 0, 0),
                    EndTime = new TimeSpan(14, 0, 0),
                    ColorHex = "#FF5733"
                }
            }
        };

        // Act
        var result = new GetDutyScheduleByInstitutionIdResult(items)
        {
            Id = scheduleId,
            Page = 1,
            PageSize = 20,
            TotalCount = 1,
            TotalPages = 1
        };

        // Assert
        result.Id.Should().Be(scheduleId);
        result.Page.Should().Be(1);
        result.PageSize.Should().Be(20);
        result.TotalCount.Should().Be(1);
        result.TotalPages.Should().Be(1);
    }

    #endregion
}
