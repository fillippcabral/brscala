using Branef.BRPlantao.SharedKernel.Exceptions;
using Flurl.Http;
using System.Net;

namespace Branef.BRPlantao.Integration.Extensions;

public class FlurlHttpExceptionExtension
{
    public static Exception MapException(Exception exception, string cliente)
    {
        if (exception is not FlurlHttpException)
        {
            throw new InternalErrorException(cliente, "Erro na comunicação com o provedor de autenticação");
        }

        FlurlHttpException? flurException = exception as FlurlHttpException
            ?? throw new InternalErrorException(cliente, "Erro na comunicação com o provedor de autenticação");

        return flurException.StatusCode switch
        {
            (int)HttpStatusCode.BadRequest => new ExternalErrorException(cliente, "Requisição mal formada para comunicação com provedor de autenticação."),
            (int)HttpStatusCode.Conflict => new ExternalErrorException(cliente, "Informação já cadastrada no provedor de autenticação."),
            (int)HttpStatusCode.Unauthorized => new UnauthorizedException(cliente, "Credenciais inválidas."),
            (int)HttpStatusCode.NotFound => new NotFoundException(cliente, "Registro não encontrado."),
            _ => new ExternalErrorException(cliente, "Falha na comunicação com o provedor de autenticação"),
        };
    }

}