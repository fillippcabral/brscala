namespace Branef.BRPlantao.Application.Reports.Export;

public sealed class ExportQueryData
{
    private readonly Func<byte[]> _csvFactory;

    public ExportQueryData(Func<byte[]> csvFactory)
    {
        _csvFactory = csvFactory;
    }

    public byte[] ToCsvBytes() => _csvFactory();
}
