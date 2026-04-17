using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Conecti.Common.Exceptions;
using FluentAssertions;

namespace Branef.BRPlantao.Domain.Tests.DutyDefinitions
{
    public class DutyDefinitionTests
    {
        [Fact]
        public void Constructor_WithValidParameters_ShouldCreateFixedDutyDefinition()
        {
            var name = "Plantão UTI";
            var value = 1500.00m;
            var isCriticalCare = true;
            var type = DutyDefinitionTypeEnum.Fixed;
            var institutionId = Guid.NewGuid();
            var specialtyId = 1;
            var shiftId = Guid.NewGuid();
            var sectorId = Guid.NewGuid();
            var day = DayOfWeek.Monday;

            var dutyDefinition = new DutyDefinition(name, value, isCriticalCare, type, institutionId, specialtyId, shiftId, sectorId, null, day, null);

            dutyDefinition.Id.Should().NotBeEmpty();
            dutyDefinition.Name.Should().Be(name);
            dutyDefinition.Value.Should().Be(value);
            dutyDefinition.IsCriticalCare.Should().Be(isCriticalCare);
            dutyDefinition.Type.Should().Be(type);
            dutyDefinition.InstitutionId.Should().Be(institutionId);
            dutyDefinition.SpecialtyId.Should().Be(specialtyId);
            dutyDefinition.ShiftId.Should().Be(shiftId);
            dutyDefinition.SectorId.Should().Be(sectorId);
            dutyDefinition.Description.Should().BeNull();
            dutyDefinition.ScheduledDate.Should().BeNull();
            dutyDefinition.Day.Should().Be(day);
            dutyDefinition.CreatedOn.Should().NotBe(default);
            dutyDefinition.UpdatedOn.Should().BeNull();
            dutyDefinition.Active.Should().BeTrue();
        }

        [Fact]
        public void Constructor_WithValidParameters_ShouldCreateExtraDutyDefinition()
        {
            var name = "Plantão Extra - Emergência";
            var value = 2000.00m;
            var isCriticalCare = false;
            var type = DutyDefinitionTypeEnum.Extra;
            var institutionId = Guid.NewGuid();
            var specialtyId = 2;
            var shiftId = Guid.NewGuid();
            var sectorId = Guid.NewGuid();
            var scheduledDate = DateTime.Today.AddDays(7);

            var dutyDefinition = new DutyDefinition(name, value, isCriticalCare, type, institutionId, specialtyId, shiftId, sectorId, null, null, scheduledDate);

            dutyDefinition.Id.Should().NotBeEmpty();
            dutyDefinition.Name.Should().Be(name);
            dutyDefinition.Value.Should().Be(value);
            dutyDefinition.IsCriticalCare.Should().Be(isCriticalCare);
            dutyDefinition.Type.Should().Be(type);
            dutyDefinition.InstitutionId.Should().Be(institutionId);
            dutyDefinition.SpecialtyId.Should().Be(specialtyId);
            dutyDefinition.ShiftId.Should().Be(shiftId);
            dutyDefinition.SectorId.Should().Be(sectorId);
            dutyDefinition.ScheduledDate.Should().Be(scheduledDate);
            dutyDefinition.Active.Should().BeTrue();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(100.50)]
        [InlineData(1000.00)]
        [InlineData(5000.99)]
        public void Constructor_WithDifferentValues_ShouldCreateDutyDefinitionWithCorrectValue(decimal value)
        {
            var dutyDefinition = new DutyDefinition(
                "Plantão Teste",
                value,
                false,
                DutyDefinitionTypeEnum.Fixed,
                Guid.NewGuid(),
                1,
                Guid.NewGuid(),
                Guid.NewGuid(),
                null,
                DayOfWeek.Monday,
                null
            );

            dutyDefinition.Value.Should().Be(value);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Constructor_WithDifferentIsCriticalCare_ShouldCreateDutyDefinitionWithCorrectValue(bool isCriticalCare)
        {
            var dutyDefinition = new DutyDefinition(
                "Plantão Teste",
                1000.00m,
                isCriticalCare,
                DutyDefinitionTypeEnum.Fixed,
                Guid.NewGuid(),
                1,
                Guid.NewGuid(),
                Guid.NewGuid(),
                null,
                DayOfWeek.Monday,
                null
            );

            dutyDefinition.IsCriticalCare.Should().Be(isCriticalCare);
        }

        [Fact]
        public void Constructor_WithDutyDefinitionTypeFixed_ShouldCreateDutyDefinitionWithFixedType()
        {
            var dutyDefinition = new DutyDefinition(
                "Plantão Fixo",
                1000.00m,
                false,
                DutyDefinitionTypeEnum.Fixed,
                Guid.NewGuid(),
                1,
                Guid.NewGuid(),
                Guid.NewGuid(),
                null,
                DayOfWeek.Monday,
                null
            );

            dutyDefinition.Type.Should().Be(DutyDefinitionTypeEnum.Fixed);
        }

        [Fact]
        public void Constructor_WithDutyDefinitionTypeExtra_ShouldCreateDutyDefinitionWithExtraType()
        {
            var scheduledDate = DateTime.Today.AddDays(1);
            var dutyDefinition = new DutyDefinition(
                "Plantão Extra",
                1500.00m,
                false,
                DutyDefinitionTypeEnum.Extra,
                Guid.NewGuid(),
                1,
                Guid.NewGuid(),
                Guid.NewGuid(),
                null,
                null,
                scheduledDate
            );

            dutyDefinition.Type.Should().Be(DutyDefinitionTypeEnum.Extra);
        }

        [Fact]
        public void Constructor_ShouldCreateUniqueId()
        {
            var dutyDefinition1 = new DutyDefinition("Plantão 1", 1000.00m, false, DutyDefinitionTypeEnum.Fixed, Guid.NewGuid(), 1, Guid.NewGuid(), Guid.NewGuid(), null, DayOfWeek.Monday, null);
            var dutyDefinition2 = new DutyDefinition("Plantão 2", 1000.00m, false, DutyDefinitionTypeEnum.Fixed, Guid.NewGuid(), 1, Guid.NewGuid(), Guid.NewGuid(), null, DayOfWeek.Monday, null);

            dutyDefinition1.Id.Should().NotBe(dutyDefinition2.Id);
        }

        [Fact]
        public void Constructor_ShouldInitializeDayAsNull()
        {
            var scheduledDate = DateTime.Today.AddDays(1);
            var dutyDefinition = new DutyDefinition(
                "Plantão Teste",
                1000.00m,
                false,
                DutyDefinitionTypeEnum.Extra,
                Guid.NewGuid(),
                1,
                Guid.NewGuid(),
                Guid.NewGuid(),
                null,
                null,
                scheduledDate
            );

            dutyDefinition.Day.Should().BeNull();
        }

        [Fact]
        public void Constructor_ShouldSetCreatedOnWithCurrentDate()
        {
            var beforeCreation = DateTime.UtcNow;

            var dutyDefinition = new DutyDefinition(
                "Plantão Teste",
                1000.00m,
                false,
                DutyDefinitionTypeEnum.Fixed,
                Guid.NewGuid(),
                1,
                Guid.NewGuid(),
                Guid.NewGuid(),
                null,
                DayOfWeek.Monday,
                null
            );

            var afterCreation = DateTime.UtcNow;

            dutyDefinition.CreatedOn.Should().BeOnOrAfter(beforeCreation);
            dutyDefinition.CreatedOn.Should().BeOnOrBefore(afterCreation);
        }

        [Fact]
        public void Constructor_ShouldInitializeUpdatedOnAsNull()
        {
            var dutyDefinition = new DutyDefinition(
                "Plantão Teste",
                1000.00m,
                false,
                DutyDefinitionTypeEnum.Fixed,
                Guid.NewGuid(),
                1,
                Guid.NewGuid(),
                Guid.NewGuid(),
                null,
                DayOfWeek.Monday,
                null
            );

            dutyDefinition.UpdatedOn.Should().BeNull();
        }

        [Fact]
        public void Constructor_ShouldInitializeActiveAsTrue()
        {
            var dutyDefinition = new DutyDefinition(
                "Plantão Teste",
                1000.00m,
                false,
                DutyDefinitionTypeEnum.Fixed,
                Guid.NewGuid(),
                1,
                Guid.NewGuid(),
                Guid.NewGuid(),
                null,
                DayOfWeek.Monday,
                null
            );

            dutyDefinition.Active.Should().BeTrue();
        }

        [Fact]
        public void Constructor_ShouldInitializeDescriptionAsNull()
        {
            var dutyDefinition = new DutyDefinition(
                "Plantão Teste",
                1000.00m,
                false,
                DutyDefinitionTypeEnum.Fixed,
                Guid.NewGuid(),
                1,
                Guid.NewGuid(),
                Guid.NewGuid(),
                null,
                DayOfWeek.Monday,
                null
            );

            dutyDefinition.Description.Should().BeNull();
        }

        [Fact]
        public void Constructor_ShouldInitializeScheduledDateAsNull()
        {
            var dutyDefinition = new DutyDefinition(
                "Plantão Teste",
                1000.00m,
                false,
                DutyDefinitionTypeEnum.Fixed,
                Guid.NewGuid(),
                1,
                Guid.NewGuid(),
                Guid.NewGuid(),
                null,
                DayOfWeek.Monday,
                null
            );

            dutyDefinition.ScheduledDate.Should().BeNull();
        }

        [Fact]
        public void Constructor_ShouldAssignSectorIdCorrectly()
        {
            var sectorId = Guid.NewGuid();

            var dutyDefinition = new DutyDefinition(
                "Plantão Teste",
                1000.00m,
                false,
                DutyDefinitionTypeEnum.Fixed,
                Guid.NewGuid(),
                1,
                Guid.NewGuid(),
                sectorId,
                null,
                DayOfWeek.Monday,
                null
            );

            dutyDefinition.SectorId.Should().Be(sectorId);
        }

        [Fact]
        public void Constructor_ShouldAssignInstitutionIdCorrectly()
        {
            var institutionId = Guid.NewGuid();

            var dutyDefinition = new DutyDefinition(
                "Plantão Teste",
                1000.00m,
                false,
                DutyDefinitionTypeEnum.Fixed,
                institutionId,
                1,
                Guid.NewGuid(),
                Guid.NewGuid(),
                null,
                DayOfWeek.Monday,
                null
            );

            dutyDefinition.InstitutionId.Should().Be(institutionId);
        }

        [Fact]
        public void Constructor_FixedDutyDefinitionWithoutDay_ShouldThrowException()
        {
            var act = () => new DutyDefinition(
                "Plantão Fixo",
                1000.00m,
                false,
                DutyDefinitionTypeEnum.Fixed,
                Guid.NewGuid(),
                1,
                Guid.NewGuid(),
                Guid.NewGuid(),
                null,
                null,
                null
            );

            act.Should().Throw<BusinessException>()
                .WithMessage("O plantão deve obrigatoriamente ter um dia da semana vinculado.");
        }

        [Fact]
        public void Constructor_ExtraDutyDefinitionWithoutScheduledDate_ShouldThrowException()
        {
            var act = () => new DutyDefinition(
                "Plantão Extra",
                1500.00m,
                false,
                DutyDefinitionTypeEnum.Extra,
                Guid.NewGuid(),
                1,
                Guid.NewGuid(),
                Guid.NewGuid(),
                null,
                null,
                null
            );

            act.Should().Throw<BusinessException>()
                .WithMessage("O plantão deve obrigatoriamente ter um vínculo a uma data específica.");
        }

        [Theory]
        [InlineData(DayOfWeek.Monday)]
        [InlineData(DayOfWeek.Tuesday)]
        [InlineData(DayOfWeek.Wednesday)]
        [InlineData(DayOfWeek.Thursday)]
        [InlineData(DayOfWeek.Friday)]
        [InlineData(DayOfWeek.Saturday)]
        [InlineData(DayOfWeek.Sunday)]
        public void Constructor_FixedDutyDefinitionWithDifferentDays_ShouldCreateCorrectly(DayOfWeek day)
        {
            var dutyDefinition = new DutyDefinition(
                "Plantão Fixo Semanal",
                1000.00m,
                false,
                DutyDefinitionTypeEnum.Fixed,
                Guid.NewGuid(),
                1,
                Guid.NewGuid(),
                Guid.NewGuid(),
                null,
                day,
                null
            );

            dutyDefinition.Day.Should().Be(day);
        }

        [Fact]
        public void Constructor_ExtraDutyDefinitionWithScheduledDate_ShouldCreateCorrectly()
        {
            var scheduledDate = DateTime.Today.AddDays(15);

            var dutyDefinition = new DutyDefinition(
                "Plantão Extra Emergencial",
                2000.00m,
                true,
                DutyDefinitionTypeEnum.Extra,
                Guid.NewGuid(),
                1,
                Guid.NewGuid(),
                Guid.NewGuid(),
                null,
                null,
                scheduledDate
            );

            dutyDefinition.ScheduledDate.Should().Be(scheduledDate);
            dutyDefinition.Day.Should().BeNull();
        }

        [Fact]
        public void Constructor_FixedDutyDefinitionWithScheduledDate_ShouldThrowException()
        {
            var scheduledDate = DateTime.Today.AddDays(7);

            var act = () => new DutyDefinition(
                "Plantão Fixo",
                1000.00m,
                false,
                DutyDefinitionTypeEnum.Fixed,
                Guid.NewGuid(),
                1,
                Guid.NewGuid(),
                Guid.NewGuid(),
                null,
                DayOfWeek.Monday,
                scheduledDate
            );

            act.Should().Throw<BusinessException>()
                .WithMessage("O plantão do tipo fixo não pode ter um vínculo a uma data específica.");
        }

        [Fact]
        public void Constructor_ExtraDutyDefinitionWithDay_ShouldThrowException()
        {
            var scheduledDate = DateTime.Today.AddDays(7);

            var act = () => new DutyDefinition(
                "Plantão Extra",
                1500.00m,
                false,
                DutyDefinitionTypeEnum.Extra,
                Guid.NewGuid(),
                1,
                Guid.NewGuid(),
                Guid.NewGuid(),
                null,
                DayOfWeek.Monday,
                scheduledDate
            );

            act.Should().Throw<BusinessException>()
                .WithMessage("O plantão do tipo extra não pode ter um dia da semana vinculado.");
        }
    }
}
