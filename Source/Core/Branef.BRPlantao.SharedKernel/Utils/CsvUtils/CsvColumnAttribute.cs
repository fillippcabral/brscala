namespace Branef.BRPlantao.SharedKernel.Utils.CsvUtils;

[AttributeUsage(AttributeTargets.Property)]
public sealed class CsvColumnAttribute(string name) : Attribute
{
    public string Name { get; } = name;
    public int Order { get; set; }
    public string? Format { get; set; }
    public string? Prefix { get; set; }
    public Type? EnumType { get; set; }
}
