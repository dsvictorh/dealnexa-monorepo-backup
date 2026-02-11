using System.Net;

namespace Meracq.Net.Sdk.Auth
{
    /// <summary>
    /// Represents an authorization failure with HTTP status information
    /// and optional user-facing and system-level details.
    /// </summary>
    public class UserAuthorizationError
    {
        /// <summary>
        /// HTTP status code associated with the authorization failure.
        /// </summary>
        public required HttpStatusCode StatusCode { get; set; }

        /// <summary>
        /// User-facing message describing the authorization error.
        /// </summary>
        public string? UserMessage { get; set; }

        /// <summary>
        /// Optional system-level data providing additional
        /// diagnostic information about the authorization failure.
        /// </summary>
        public object? SystemData { get; set; }
    }
}
