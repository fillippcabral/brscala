using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Branef.BRPlantao.API.Extensions;

public class SwaggerVersionOperationFilter : IOperationFilter
{
    public void Apply(Microsoft.OpenApi.Models.OpenApiOperation operation, OperationFilterContext context)
    {
        var apiVersion = context.ApiDescription.GetApiVersion();
        if (apiVersion != null)
        {
            operation.Description += $" (API Version: {apiVersion})";
        }
    }
}

