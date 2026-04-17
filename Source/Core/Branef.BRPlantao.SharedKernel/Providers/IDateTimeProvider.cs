namespace Branef.BRPlantao.SharedKernel.Providers
{
    public interface IDateTimeProvider
    {
        DateTime GetUtcNow();
        DateTime GetNow();
    }
}
