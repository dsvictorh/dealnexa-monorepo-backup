using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using BusinessLayer.Constants;

namespace WebApi.Controllers
{
    [Route("errors")]
    [ApiController]
    public class ErrorController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;

        public ErrorController(IWebHostEnvironment env)
        {
            this._env = env;
        }

        [Route("{statusCode}")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public ObjectResult HandleStatus(HttpStatusCode statusCode)
        {
            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            var statusFeature = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();

            if (exceptionFeature == null && statusFeature == null)
            {
                return HttpErrors.NotFound();
            }

            var response = new ApiResponse()
            {
                StatusCode = statusCode,
                Success = false
            };

            switch (response.StatusCode)
            {
                case HttpStatusCode.InternalServerError:
                    response.Messages[Messages.GLOBAL_ERROR_KEY] = ["An unexpected error has happened on the server"];

                    if (this._env.IsDevelopment())
                    {
                        Exception? ex = exceptionFeature?.Error;
                        if (ex != null)
                        {
                            response.Data = new
                            {
                                ex.Message,
                                ex.StackTrace,
                                InnerException = ex.InnerException?.Message,
                                ex.Source,
                                ex.HResult
                            };
                        }
                    }
                    break;
            }

            var result = new ObjectResult(response)
            {
                StatusCode = (int)statusCode
            };

            return result;
        }
    }
}