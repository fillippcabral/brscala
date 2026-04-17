using Conecti.Common.Exceptions;

namespace Branef.BRPlantao.SharedKernel.Exceptions;

public class UnauthorizedException : GenericException
{
    public UnauthorizedException(string key, string message) : base(key, message, null)
    {
    }
}