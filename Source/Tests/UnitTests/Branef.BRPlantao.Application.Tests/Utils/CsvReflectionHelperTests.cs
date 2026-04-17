using Branef.BRPlantao.SharedKernel.Utils.CsvUtils;
using FluentAssertions;
using System.ComponentModel;

namespace Branef.BRPlantao.Application.Tests.Utils;

public class CsvReflectionHelperTests
{
    private sealed class TestExportItem
    {
        [CsvColumn("Nome", Order = 0)]
        public string? Name { get; init; }

        [CsvColumn("Data", Order = 1, Format = "dd/MM/yyyy")]
        public DateTime Date { get; init; }

        [CsvColumn("Valor", Order = 2, Format = "F2")]
        public decimal Amount { get; init; }

        // Sem [CsvColumn] — deve ser ignorada
        public string? Internal { get; init; }
    }

    [Fact]
    public void GetHeader_ShouldReturnColumnNamesJoinedBySemicolon()
    {
        // Act
        var header = CsvReflectionHelper.GetHeader<TestExportItem>();

        // Assert
        header.Should().Be("Nome;Data;Valor");
    }

    [Fact]
    public void GetHeader_ShouldRespectOrderProperty()
    {
        // Act
        var columns = CsvReflectionHelper.GetHeader<TestExportItem>().Split(';');

        // Assert
        columns[0].Should().Be("Nome");
        columns[1].Should().Be("Data");
        columns[2].Should().Be("Valor");
    }

    [Fact]
    public void GetHeader_ShouldIgnorePropertiesWithoutAttribute()
    {
        // Act
        var header = CsvReflectionHelper.GetHeader<TestExportItem>();

        // Assert
        header.Should().NotContain("Internal");
    }

    [Fact]
    public void ToCsvRow_ShouldFormatDateWithFormat()
    {
        // Arrange
        var item = new TestExportItem { Date = new DateTime(2026, 3, 15) };

        // Act
        var columns = CsvReflectionHelper.ToCsvRow(item).Split(';');

        // Assert
        columns[1].Should().Be("15/03/2026");
    }

    [Fact]
    public void ToCsvRow_ShouldFormatDecimalWithFormat()
    {
        // Arrange
        var item = new TestExportItem { Amount = 1234.5m };

        // Act
        var columns = CsvReflectionHelper.ToCsvRow(item).Split(';');

        // Assert — usa mesma cultura para não depender de configuração da máquina
        columns[2].Should().Be((1234.5m).ToString("F2"));
    }

    [Fact]
    public void ToCsvRow_NullString_ShouldRenderAsEmpty()
    {
        // Arrange
        var item = new TestExportItem { Name = null };

        // Act
        var columns = CsvReflectionHelper.ToCsvRow(item).Split(';');

        // Assert
        columns[0].Should().Be(string.Empty);
    }

    [Fact]
    public void ToCsvRow_FieldWithSemicolon_ShouldBeQuoted()
    {
        // Arrange
        var item = new TestExportItem { Name = "A;B" };

        // Act
        var row = CsvReflectionHelper.ToCsvRow(item);

        // Assert — campo com ponto-e-vírgula deve ser envolvido em aspas
        row.Should().StartWith("\"A;B\"");
    }

    #region Prefix e EnumType

    private enum StatusEnum
    {
        [Description("Ativo")]
        Active,
        [Description("Inativo")]
        Inactive,
    }

    private sealed class ExtendedExportItem
    {
        [CsvColumn("Status", Order = 0, EnumType = typeof(StatusEnum))]
        public string? Status { get; init; }

        [CsvColumn("Valor", Order = 1, Format = "F2", Prefix = "R$ ")]
        public decimal Amount { get; init; }
    }

    [Fact]
    public void ToCsvRow_WithEnumType_ShouldReturnDescription()
    {
        // Arrange
        var item = new ExtendedExportItem { Status = "Active" };

        // Act
        var columns = CsvReflectionHelper.ToCsvRow(item).Split(';');

        // Assert
        columns[0].Should().Be("Ativo");
    }

    [Fact]
    public void ToCsvRow_WithEnumType_NullValue_ShouldBeEmpty()
    {
        // Arrange
        var item = new ExtendedExportItem { Status = null };

        // Act
        var columns = CsvReflectionHelper.ToCsvRow(item).Split(';');

        // Assert
        columns[0].Should().Be(string.Empty);
    }

    [Fact]
    public void ToCsvRow_WithPrefix_ShouldPrependPrefixToFormattedValue()
    {
        // Arrange
        var item = new ExtendedExportItem { Amount = 1234.5m };

        // Act
        var columns = CsvReflectionHelper.ToCsvRow(item).Split(';');

        // Assert — independente de cultura, usa mesmo ToString("F2") que o FormatValue
        columns[1].Should().Be($"R$ {(1234.5m).ToString("F2")}");
    }

    [Fact]
    public void ToCsvRow_WithPrefix_ZeroValue_ShouldApplyPrefix()
    {
        // Arrange — zero não é nulo/vazio, então recebe o prefixo
        var item = new ExtendedExportItem { Amount = 0m };

        // Act
        var columns = CsvReflectionHelper.ToCsvRow(item).Split(';');

        // Assert
        columns[1].Should().Be($"R$ {(0m).ToString("F2")}");
    }

    #endregion
}
