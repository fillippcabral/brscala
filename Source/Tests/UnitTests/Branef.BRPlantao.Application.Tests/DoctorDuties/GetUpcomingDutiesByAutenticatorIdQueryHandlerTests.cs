using Branef.BRPlantao.Application.DoctorDuties.QueryHandlers;
using Branef.BRPlantao.Application.Shifts.DTOs;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Branef.BRPlantao.Domain.DutySchedules.Enums;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.DoctorDuties;

public class GetUpcomingDutiesByAutenticatorIdQueryHandlerTests
{
    #region Query Tests

    [Fact]
    public void Query_ShouldInheritFromPaginationCriteria()
    {
        // Arrange & Act
        var query = new GetUpcomingDutiesByAutenticatorIdQuery();

        // Assert
        query.Page.Should().Be(1);
        query.PageSize.Should().Be(20);
    }

    [Fact]
    public void Query_WithCustomPagination_ShouldSetCorrectFirstAndLastResult()
    {
        // Arrange & Act
        var query = new GetUpcomingDutiesByAutenticatorIdQuery { Page = 2, PageSize = 10 };

        // Assert
        query.Page.Should().Be(2);
        query.PageSize.Should().Be(10);
        query.FirstResult.Should().Be(11);
        query.LastResult.Should().Be(20);
    }

    [Fact]
    public void Query_WithPageThree_ShouldCalculateCorrectRange()
    {
        // Arrange & Act
        var query = new GetUpcomingDutiesByAutenticatorIdQuery { Page = 3, PageSize = 25 };

        // Assert
        query.FirstResult.Should().Be(51);
        query.LastResult.Should().Be(75);
    }

    [Fact]
    public void Query_WhenAutenticatorIdIsSet_ShouldStoreAutenticatorId()
    {
        // Arrange
        var autenticatorId = "auth-12345";

        // Act
        var query = new GetUpcomingDutiesByAutenticatorIdQuery
        {
            AutenticatorId = autenticatorId
        };

        // Assert
        query.AutenticatorId.Should().Be(autenticatorId);
    }

    [Fact]
    public void Query_WhenAutenticatorIdIsNotSet_ShouldBeNull()
    {
        // Arrange & Act
        var query = new GetUpcomingDutiesByAutenticatorIdQuery();

        // Assert
        query.AutenticatorId.Should().BeNull();
    }

    [Fact]
    public void Query_CollectionFilters_ShouldDefaultToEmpty()
    {
        // Arrange & Act
        var query = new GetUpcomingDutiesByAutenticatorIdQuery();

        // Assert
        query.InstitutionIds.Should().BeEmpty();
        query.ShiftIds.Should().BeEmpty();
        query.MedicalSpecialtyIds.Should().BeEmpty();
    }

    [Fact]
    public void Query_OptionalEnumFilters_ShouldDefaultToNull()
    {
        // Arrange & Act
        var query = new GetUpcomingDutiesByAutenticatorIdQuery();

        // Assert
        query.DutyDefinitionType.Should().BeNull();
        query.Status.Should().BeNull();
    }

    [Fact]
    public void Query_WithAllFilters_ShouldStoreAllValues()
    {
        // Arrange
        var autenticatorId = "auth-99999";
        var institutionIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };
        var shiftIds = new List<Guid> { Guid.NewGuid() };
        var specialtyIds = new List<int> { 1, 2 };

        // Act
        var query = new GetUpcomingDutiesByAutenticatorIdQuery
        {
            AutenticatorId = autenticatorId,
            InstitutionIds = institutionIds,
            ShiftIds = shiftIds,
            MedicalSpecialtyIds = specialtyIds,
            DutyDefinitionType = DutyDefinitionTypeEnum.Extra,
            Status = DutyStatusEnum.Assigned,
            Page = 2,
            PageSize = 15
        };

        // Assert
        query.AutenticatorId.Should().Be(autenticatorId);
        query.InstitutionIds.Should().BeEquivalentTo(institutionIds);
        query.ShiftIds.Should().BeEquivalentTo(shiftIds);
        query.MedicalSpecialtyIds.Should().BeEquivalentTo(specialtyIds);
        query.DutyDefinitionType.Should().Be(DutyDefinitionTypeEnum.Extra);
        query.Status.Should().Be(DutyStatusEnum.Assigned);
        query.Page.Should().Be(2);
        query.PageSize.Should().Be(15);
    }

    #endregion

    #region Result Tests

    [Fact]
    public void Result_WhenEmpty_ShouldHaveZeroTotalPages()
    {
        // Arrange
        var items = new List<GetUpcomingDutiesByAutenticatorIdItemResult>();

        // Act
        var result = new GetUpcomingDutiesByAutenticatorIdResult(items)
        {
            Page = 1,
            PageSize = 10,
            TotalCount = 0
        };
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.TotalCount.Should().Be(0);
        result.TotalPages.Should().Be(0);
        result.Itens.Should().BeEmpty();
    }

    [Fact]
    public void Result_WithExactPageSize_ShouldCalculateCorrectTotalPages()
    {
        // Arrange
        var items = Enumerable.Range(1, 10)
            .Select(i => new GetUpcomingDutiesByAutenticatorIdItemResult
            {
                Id = Guid.NewGuid(),
                ExecutionDate = DateTime.Today.AddDays(i),
                InstitutionName = $"Hospital {i}",
                SectorName = $"Setor {i}",
                SpecialtyName = $"Especialidade {i}",
                Shift = new ShiftDto
                {
                    Id = Guid.NewGuid(),
                    Name = $"Turno {i}",
                    StartTime = TimeSpan.FromHours(8),
                    EndTime = TimeSpan.FromHours(20),
                    ColorHex = "#FF0000"
                }
            })
            .ToList();

        // Act
        var result = new GetUpcomingDutiesByAutenticatorIdResult(items)
        {
            Page = 1,
            PageSize = 10,
            TotalCount = 20
        };
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.Itens.Should().HaveCount(10);
        result.TotalCount.Should().Be(20);
        result.TotalPages.Should().Be(2);
    }

    [Fact]
    public void Result_WithPartialPage_ShouldRoundUpTotalPages()
    {
        // Arrange
        var items = new List<GetUpcomingDutiesByAutenticatorIdItemResult>();

        // Act
        var result = new GetUpcomingDutiesByAutenticatorIdResult(items)
        {
            Page = 1,
            PageSize = 10,
            TotalCount = 23
        };
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.TotalPages.Should().Be(3);
    }

    [Fact]
    public void Result_WithMultiplePages_ShouldCalculateCorrectly()
    {
        // Arrange
        var items = new List<GetUpcomingDutiesByAutenticatorIdItemResult>();

        // Act
        var result = new GetUpcomingDutiesByAutenticatorIdResult(items)
        {
            Page = 2,
            PageSize = 15,
            TotalCount = 100
        };
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.TotalPages.Should().Be(7);
        result.Page.Should().Be(2);
        result.PageSize.Should().Be(15);
    }

    #endregion

    #region ItemResult Tests

    [Fact]
    public void ItemResult_WhenCreated_ShouldStoreAllPropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var executionDate = DateTime.Today.AddDays(7);
        var institutionName = "Hospital Central";
        var sectorName = "UTI";
        var specialtyName = "Cardiologia";
        var shift = new ShiftDto
        {
            Id = Guid.NewGuid(),
            Name = "Turno Manhã",
            StartTime = TimeSpan.FromHours(8),
            EndTime = TimeSpan.FromHours(14),
            ColorHex = "#FF5733"
        };

        // Act
        var itemResult = new GetUpcomingDutiesByAutenticatorIdItemResult
        {
            Id = id,
            ExecutionDate = executionDate,
            InstitutionName = institutionName,
            SectorName = sectorName,
            SpecialtyName = specialtyName,
            Shift = shift
        };

        // Assert
        itemResult.Id.Should().Be(id);
        itemResult.ExecutionDate.Should().Be(executionDate);
        itemResult.InstitutionName.Should().Be(institutionName);
        itemResult.SectorName.Should().Be(sectorName);
        itemResult.SpecialtyName.Should().Be(specialtyName);
        itemResult.Shift.Should().BeEquivalentTo(shift);
    }

    [Fact]
    public void ItemResult_WhenSpecialtyNameIsNull_ShouldAllowNull()
    {
        // Arrange & Act
        var itemResult = new GetUpcomingDutiesByAutenticatorIdItemResult
        {
            Id = Guid.NewGuid(),
            ExecutionDate = DateTime.Today,
            InstitutionName = "Hospital São Lucas",
            SectorName = "Emergência",
            SpecialtyName = null,
            Shift = new ShiftDto
            {
                Id = Guid.NewGuid(),
                Name = "Turno Noite",
                StartTime = TimeSpan.FromHours(20),
                EndTime = TimeSpan.FromHours(8),
                ColorHex = "#0000FF"
            }
        };

        // Assert
        itemResult.SpecialtyName.Should().BeNull();
    }

    #endregion
}
