using ApiGateway.Configurations;
using ApiGateway.Constants;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Net;


namespace ApiGateway.Controllers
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

            if (exceptionFeature == null && statusFeature == null)
            {
                return HttpResponses.NotFound();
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
                            response.Data = exception;
                        }
                    }
                    break;
            }

            return HttpResponses.Response(response);
        }
    }
}
