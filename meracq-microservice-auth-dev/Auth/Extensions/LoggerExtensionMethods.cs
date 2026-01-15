using Auth.Handlers;
using Auth0.Core.Exceptions;
using Microsoft.Extensions.Logging;

namespace Auth.Extensions
{
    public static class LoggerExtensionMethods
    {
        public static void LogApiError(this ILogger logger, ErrorApiException eaex)
        {
            logger.LogError(
                "Auth0 error ({code}): {message}",
                eaex.ApiError?.Error ?? "unknown_code",
                eaex.ApiError?.Message ?? eaex.Message
            );
        }
    }
}
