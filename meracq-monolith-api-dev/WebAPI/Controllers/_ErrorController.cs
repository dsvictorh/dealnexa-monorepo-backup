using BusinessLayer.Constants;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Net;
using WebApi.Configurations;

namespace WebApi.Controllers
{
    [Route("errors")]
    [ApiController]
    public class ErrorController : ControllerBase
    {
        private readonly ILogger<ErrorController> _logger;
        private readonly App _app;

        public ErrorController(
            ILogger<ErrorController> logger,
            IOptions<App> app
        )
        {
            this._logger = logger;
            this._app = app.Value;
        }

        [Route("{statusCode}")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public ObjectResult HandleStatus(HttpStatusCode statusCode)
        {
            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            var statusFeature = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();

            Console.WriteLine("WOrked!");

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
                    response.Messages[Messages.GLOBAL_ERROR_KEY] = ["An unexpected error has occurred on the server"];

                    var exception = exceptionFeature?.Error;
                    if (exception != null)
                    {
                        var data = new
                        {
                            exception.Message,
                            exception.StackTrace,
                            InnerException = exception.InnerException?.Message,
                            exception.Source,
                            exception.HResult
                        };

                        this._logger.LogCritical(
                            "Uncaught exception on {appName}: {data}",
                            this._app.AppName,
                            data
                        );

                        if (this._app.AppEnvironment == "development")
                        {
                            response.Data = data;
                        }
                    }
                    break;
            }

            var result = new ObjectResult(response)
            {
                StatusCode = (int)statusCode
            };

                        Console.WriteLine("Wiritng result!");
            return result;
        }
    }
}