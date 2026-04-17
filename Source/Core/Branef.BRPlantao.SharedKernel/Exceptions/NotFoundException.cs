using Conecti.Common.Exceptions;

namespace Branef.BRPlantao.SharedKernel.Exceptions;

public class NotFoundException : GenericException
{
    public NotFoundException(string key, string message) : base(key, message, null)
    {
    }
}
