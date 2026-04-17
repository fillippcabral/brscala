using Conecti.Common.Exceptions;
using FluentAssertions;
using Branef.BRPlantao.Domain.Institutions.Entities;

namespace Branef.BRPlantao.Domain.Tests.Shifts
{
    public class ShiftTests
    {
        [Fact]
        public void Constructor_WithValidParameters_ShouldCreateShiftWithoutUnit()
        {
            var institutionId = Guid.NewGuid();
            var name = "Plantão Diário";
            var start = new TimeSpan(8, 0, 0);
            var end = new TimeSpan(16, 0, 0);
            var colorHex = "#00FF00";

            var shift = new Shift(institutionId, name, start, end, colorHex);

            shift.Id.Should().NotBeEmpty();
            shift.InstitutionId.Should().Be(institutionId);
            shift.Name.Should().Be(name);
            shift.ColorHex.Should().Be(colorHex);
            shift.Hours.Start.Should().Be(start);
            shift.Hours.End.Should().Be(end);
            shift.CreatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            shift.UpdatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            shift.DeletedOn.Should().BeNull();
        }

        [Fact]
        public void Constructor_WhenStartTimeIsInvalid_ShouldThrowException()
        {
            var institutionId = Guid.NewGuid();

            Action act = () => _ = new Shift(
                institutionId,
                "Plantão",
                TimeSpan.FromMinutes(-1),
                TimeSpan.FromHours(8),
                "#FFFFFF");

            act.Should().Throw<BusinessException>();
        }

        [Fact]
        public void Constructor_WhenEndTimeIsInvalid_ShouldThrowException()
        {
            var institutionId = Guid.NewGuid();

            Action act = () => _ = new Shift(
                institutionId,
                "Plantão",
                TimeSpan.FromHours(8),
                TimeSpan.FromDays(1),
                "#FFFFFF");

            act.Should().Throw<BusinessException>();
        }

        [Fact]
        public void Constructor_WhenTimesAreEqual_ShouldThrowException()
        {
            var institutionId = Guid.NewGuid();
            var time = new TimeSpan(8, 0, 0);

            Action act = () => _ = new Shift(
                institutionId,
                "Plantão",
                time,
                time,
                "#FFFFFF");

            act.Should().Throw<BusinessException>();
        }

        [Theory]
        [InlineData("123456")]      // Sem '#'
        [InlineData("#ZZZZZZ")]     // Caracteres inválidos
        [InlineData("#12345")]      // Tamanho inválido
        [InlineData("#1234567")]    // Tamanho inválido
        [InlineData("#12GHIJ")]     // Caracteres inválidos
        [InlineData("")]            // Vazio
        [InlineData(null)]          // Nulo
        public void Constructor_WhenColorHexIsInvalid_ShouldThrowException(string colorHexInvalido)
        {
            var institutionId = Guid.NewGuid();

            Action act = () => _ = new Shift(
                institutionId,
                "Plantão",
                new TimeSpan(8, 0, 0),
                new TimeSpan(16, 0, 0),
                colorHexInvalido);

            act.Should().Throw<BusinessException>();
        }

        [Fact]
        public void Update_WithValidParameters_ShouldUpdateNameHoursAndColorHex()
        {
            var institutionId = Guid.NewGuid();
            var shift = new Shift(institutionId, "Plantão", new TimeSpan(8, 0, 0), new TimeSpan(16, 0, 0), "#000000");

            var novoNome = "  Plantão Noturno  ";
            var novoStart = new TimeSpan(20, 0, 0);
            var novoEnd = new TimeSpan(4, 0, 0);
            var novaCor = "#123456";

            shift.Update(novoNome, novoStart, novoEnd, novaCor);

            shift.Name.Should().Be("Plantão Noturno");
            shift.Hours.Start.Should().Be(novoStart);
            shift.Hours.End.Should().Be(novoEnd);
            shift.ColorHex.Should().Be(novaCor);
            shift.UpdatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void Update_WhenColorHexIsNull_ShouldKeepPreviousColorHex()
        {
            var institutionId = Guid.NewGuid();
            var start = new TimeSpan(8, 0, 0);
            var end = new TimeSpan(16, 0, 0);
            var corInicial = "#ABCDEF";
            var shift = new Shift(institutionId, "Plantão", start, end, corInicial);

            shift.Update("Plantão Alterado", new TimeSpan(9, 0, 0), new TimeSpan(17, 0, 0));

            shift.ColorHex.Should().Be(corInicial);
        }

        [Fact]
        public void Remove_ShouldMarkAsDeleted()
        {
            var institutionId = Guid.NewGuid();
            var shift = new Shift(institutionId, "Plantão", new TimeSpan(8, 0, 0), new TimeSpan(16, 0, 0), "#000000");

            shift.Remove();

            shift.DeletedOn.Should().NotBeNull();
            shift.DeletedOn!.Value.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }
    }
}
