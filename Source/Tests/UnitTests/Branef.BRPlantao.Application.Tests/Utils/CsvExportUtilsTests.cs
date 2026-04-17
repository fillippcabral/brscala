using Branef.BRPlantao.SharedKernel.Utils.CsvUtils;
using FluentAssertions;
using System.Text;

namespace Branef.BRPlantao.Application.Tests.Utils;

public class CsvExportUtilsTests
{
    [Fact]
    public void ToCsv_EmptyList_ShouldReturnOnlyHeaderRow()
    {
        // Arrange & Act
        var bytes = CsvExportUtils.ToCsv(
            Enumerable.Empty<string>(),
            headers: ["Col1", "Col2"],
            rowMapper: _ => []);

        var content = Encoding.UTF8.GetString(bytes.Skip(3).ToArray()); // pula o BOM

        // Assert
        content.TrimEnd('\r', '\n').Should().Be("Col1;Col2");
    }

    [Fact]
    public void ToCsv_ShouldStartWithUtf8Bom()
    {
        // Arrange & Act
        var bytes = CsvExportUtils.ToCsv(
            Enumerable.Empty<string>(),
            headers: ["Col1"],
            rowMapper: _ => []);

        // Assert — BOM UTF-8: 0xEF 0xBB 0xBF
        bytes[0].Should().Be(0xEF);
        bytes[1].Should().Be(0xBB);
        bytes[2].Should().Be(0xBF);
    }

    [Fact]
    public void ToCsv_ShouldSeparateColumnsWithSemicolon()
    {
        // Arrange & Act
        var bytes = CsvExportUtils.ToCsv(
            new[] { "item" },
            headers: ["A", "B", "C"],
            rowMapper: _ => ["x", "y", "z"]);

        var content = Encoding.UTF8.GetString(bytes.Skip(3).ToArray());
        var lines = content.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        // Assert
        lines[0].TrimEnd('\r').Should().Be("A;B;C");
        lines[1].TrimEnd('\r').Should().Be("x;y;z");
    }

    [Fact]
    public void ToCsv_FieldWithSemicolon_ShouldBeQuoted()
    {
        // Arrange & Act
        var bytes = CsvExportUtils.ToCsv(
            new[] { "item" },
            headers: ["Col"],
            rowMapper: _ => ["valor;outro"]);

        var content = Encoding.UTF8.GetString(bytes.Skip(3).ToArray());
        var dataLine = content.Split('\n')[1].TrimEnd('\r');

        // Assert
        dataLine.Should().Be("\"valor;outro\"");
    }

    [Fact]
    public void ToCsv_FieldWithDoubleQuote_ShouldEscapeQuote()
    {
        // Arrange & Act
        var bytes = CsvExportUtils.ToCsv(
            new[] { "item" },
            headers: ["Col"],
            rowMapper: _ => ["say \"hi\""]);

        var content = Encoding.UTF8.GetString(bytes.Skip(3).ToArray());
        var dataLine = content.Split('\n')[1].TrimEnd('\r');

        // Assert
        dataLine.Should().Be("\"say \"\"hi\"\"\"");
    }

    [Fact]
    public void ToCsv_NullField_ShouldRenderAsEmpty()
    {
        // Arrange & Act
        var bytes = CsvExportUtils.ToCsv(
            new[] { "item" },
            headers: ["Col"],
            rowMapper: _ => [null!]);

        var content = Encoding.UTF8.GetString(bytes.Skip(3).ToArray());
        var dataLine = content.Split('\n')[1].TrimEnd('\r');

        // Assert
        dataLine.Should().Be(string.Empty);
    }

    [Fact]
    public void ToCsv_EmptyField_ShouldRenderAsEmpty()
    {
        // Arrange & Act
        var bytes = CsvExportUtils.ToCsv(
            new[] { "item" },
            headers: ["Col"],
            rowMapper: _ => [string.Empty]);

        var content = Encoding.UTF8.GetString(bytes.Skip(3).ToArray());
        var dataLine = content.Split('\n')[1].TrimEnd('\r');

        // Assert
        dataLine.Should().Be(string.Empty);
    }

    [Fact]
    public void ContentType_ShouldBeCsvWithUtf8()
    {
        // Assert
        CsvExportUtils.ContentType.Should().Be("text/csv; charset=utf-8");
    }

    #region Reflection overload ToCsv<T>(items)

    private sealed class SampleExportItem
    {
        [CsvColumn("Nome", Order = 0)]
        public string? Name { get; init; }

        [CsvColumn("Código", Order = 1)]
        public int Code { get; init; }
    }

    [Fact]
    public void ToCsv_ReflectionOverload_ShouldStartWithUtf8Bom()
    {
        // Arrange & Act
        var bytes = CsvExportUtils.ToCsv(Enumerable.Empty<SampleExportItem>());

        // Assert — BOM UTF-8: 0xEF 0xBB 0xBF
        bytes[0].Should().Be(0xEF);
        bytes[1].Should().Be(0xBB);
        bytes[2].Should().Be(0xBF);
    }

    [Fact]
    public void ToCsv_ReflectionOverload_EmptyList_ShouldReturnOnlyHeaderRow()
    {
        // Arrange & Act
        var bytes = CsvExportUtils.ToCsv(Enumerable.Empty<SampleExportItem>());
        var content = Encoding.UTF8.GetString(bytes.Skip(3).ToArray());

        // Assert
        content.TrimEnd('\r', '\n').Should().Be("Nome;Código");
    }

    [Fact]
    public void ToCsv_ReflectionOverload_ShouldUseColumnAttributeNamesAsHeader()
    {
        // Arrange & Act
        var bytes = CsvExportUtils.ToCsv(new[] { new SampleExportItem { Name = "X", Code = 1 } });
        var content = Encoding.UTF8.GetString(bytes.Skip(3).ToArray());
        var lines = content.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        // Assert
        lines[0].TrimEnd('\r').Should().Be("Nome;Código");
    }

    [Fact]
    public void ToCsv_ReflectionOverload_ShouldFormatRowsCorrectly()
    {
        // Arrange & Act
        var bytes = CsvExportUtils.ToCsv(new[] { new SampleExportItem { Name = "Alice", Code = 42 } });
        var content = Encoding.UTF8.GetString(bytes.Skip(3).ToArray());
        var lines = content.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        // Assert
        lines[1].TrimEnd('\r').Should().Be("Alice;42");
    }

    #endregion
}
