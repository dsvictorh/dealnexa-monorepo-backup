namespace Meracq.Net.Sdk.Auth
{
    /// <summary>
    /// Defines constant HTTP request header names used by the authorization layer.
    /// </summary>
    public static class RequestHeaders
    {
        /// <summary>
        /// HTTP Authorization header used to transmit bearer tokens.
        /// </summary>
        public const string AUTHORIZATION = "Authorization";
    }

    public static class AccessChecksConfiguration
    {
        /// <summary>
        /// Max user creation retries.
        /// </summary>
        public const int MAX_USER_CREATION_RETRIES = 10;
    }
}
