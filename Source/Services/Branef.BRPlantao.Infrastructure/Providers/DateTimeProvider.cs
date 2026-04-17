using Branef.BRPlantao.SharedKernel.Providers;

namespace Branef.BRPlantao.Infrastructure.Providers
{
    public class DateTimeProvider : IDateTimeProvider
    {
        public DateTime GetUtcNow() => DateTime.UtcNow;
        public DateTime GetNow() => DateTime.Now;
    }
}
