using BuberDinner.Application.Common.Errors;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace BuberDinner.Api.Controllers
{
    public class ErrorController : ControllerBase
    {
        [Route("/error")]
        public IActionResult HandleError()
        {
            Exception? exception = HttpContext.Features.Get<IExceptionHandlerFeature>()?.Error;
            var (statusCode, title) = exception switch
            {
                IServiceException serviceException => ((int)serviceException.StatusCode, serviceException.Message),
                _ => (500, "An unexpected error occurred")
            };
            return Problem(title: title, statusCode: statusCode);
        }
    }
}
