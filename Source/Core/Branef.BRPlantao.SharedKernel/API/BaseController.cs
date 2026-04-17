using Conecti.Common.Exceptions;
using Conecti.Mvc;
using Conecti.Security.Domain;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;

namespace Branef.BRPlantao.SharedKernel.API
{
    public class BaseController : ComumController
    {
        public BaseController()
        {
        }

        public new CustomPrincipal User
        {
            get
            {
                var user = base.User;

                if (user != null)
                    return new CustomPrincipal(user);

                return null;
            }
        }
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            base.OnActionExecuted(context);

            if (context.Exception != null)
            {
                var exception = context.Exception as HttpException;
                if (exception != null && exception.StatusCode == HttpStatusCode.Forbidden)
                {
                    context.ExceptionHandled = true;
                    context.Result = Forbid();
                }
            }
        }
    }
}