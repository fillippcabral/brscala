using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using FluentValidation;
using Newtonsoft.Json;
using System.Net;

namespace Branef.BRPlantao.API.Middlewares;

public class ExceptionHandlingMiddleware() : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var errorResult = string.Empty;
        context.Response.ContentType = "application/json";

        var actualException = GetActualException(exception);

        if (actualException is BusinessException)
        {
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            errorResult = BuildExceptionResultJson(HttpStatusCode.BadRequest, actualException);
        }
        else if (actualException is AcessDenniedException)
        {
            context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
            errorResult = BuildExceptionResultJson(HttpStatusCode.Forbidden, actualException);
        }
        else if (actualException is UnauthorizedException)
        {
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            errorResult = BuildExceptionResultJson(HttpStatusCode.Unauthorized, actualException);
        }
        else if (actualException is Branef.BRPlantao.SharedKernel.Exceptions.NotFoundException)
        {
            context.Response.StatusCode = (int)HttpStatusCode.NotFound;
            errorResult = BuildExceptionResultJson(HttpStatusCode.NotFound, actualException);
        }
        else if (actualException is ValidationException)
        {
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            errorResult = BuildExceptionResultJson(HttpStatusCode.BadRequest, actualException);
        }
        else
        {
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            errorResult = BuildExceptionResultJson(HttpStatusCode.InternalServerError, exception);
        }

        return context.Response.WriteAsync(errorResult);
    }

    private static Exception GetActualException(Exception exception)
    {
        if (exception is BusinessException || 
            exception is AcessDenniedException || 
            exception is UnauthorizedException ||
            exception is Branef.BRPlantao.SharedKernel.Exceptions.NotFoundException ||
            exception is ValidationException)
        {
            return exception;
        }

        var current = exception;
        while (current.InnerException != null)
        {
            current = current.InnerException;
            if (current is BusinessException || 
                current is AcessDenniedException || 
                current is UnauthorizedException ||
                current is Branef.BRPlantao.SharedKernel.Exceptions.NotFoundException ||
                current is ValidationException)
            {
                return current;
            }
        }

        return exception;
    }

    private static string BuildExceptionResultJson(HttpStatusCode statusCode, Exception exception)
    {
        List<object> erros = new();

        if (exception is BusinessException businessException)
        {
            erros = businessException?.Errors?.Select(e => new
            {
                Field = e.Key,
                Message = e.Message,
                Severity = "Error"
            }).ToList<object>() ?? new List<object>();
        }
        else if (exception is ValidationException validationException)
        {
            erros = validationException.Errors.Select(e => new
            {
                Field = e.PropertyName,
                Message = e.ErrorMessage,
                Severity = e.Severity.ToString()
            }).ToList<object>();
        }
        else if (exception is Branef.BRPlantao.SharedKernel.Exceptions.NotFoundException notFoundException)
        {
            erros = new List<object>
            {
                new
                {
                    Field = string.Empty,
                    Message = exception.Message,
                    Severity = "Error"
                }
            };
        }

        var result = JsonConvert.SerializeObject(new
        {
            Success = false,
            Message = exception.Message ?? "Ocorreu um erro inesperado.",
            Errors = erros
        });

        return result;
    }
}
