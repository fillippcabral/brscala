using Conecti.Common.Exceptions;

namespace Branef.BRPlantao.SharedKernel.Exceptions;

public class ExternalErrorException : GenericException
{
    public ExternalErrorException(string key, string message) : base(key, message, null)
    {
    }
}