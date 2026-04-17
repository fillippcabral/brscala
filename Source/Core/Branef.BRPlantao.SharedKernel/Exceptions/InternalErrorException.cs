using Conecti.Common.Exceptions;

namespace Branef.BRPlantao.SharedKernel.Exceptions;

public class InternalErrorException : GenericException
{
    public InternalErrorException(string key, string message) : base(key, message, null)
    {
    }
}