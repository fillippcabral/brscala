using Conecti.Common.Exceptions;

namespace Branef.BRPlantao.SharedKernel.Exceptions;

public class AcessDenniedException : GenericException
{
    public AcessDenniedException(string key, string message) : base(key, message, null)
    {
    }
}
