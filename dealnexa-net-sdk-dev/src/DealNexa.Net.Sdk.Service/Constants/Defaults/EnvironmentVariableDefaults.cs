namespace DealNexa.Net.Sdk.Service.Constants.Defaults;

/// <summary>
///     Provides constant values for commonly used environment variable names.
/// </summary>
/// <remarks>
///     This class contains standard environment variable names used across the application
///     for configuration, authentication, and runtime environment detection.
/// </remarks>
public static class EnvironmentVariableDefaults
{
    /// <summary>
    ///     The environment variable name for ASP.NET Core environment configuration.
    /// </summary>
    /// <remarks>
    ///     Standard values include: "Development", "Staging", "Production".
    ///     Used by ASP.NET Core to determine the application's runtime environment.
    /// </remarks>
    public const string AspNetCoreEnvironment = "ASPNETCORE_ENVIRONMENT";

    /// <summary>
    ///     The environment variable name for the authentication issuer.
    /// </summary>
    /// <remarks>
    ///     Typically contains the URL or identifier of the authentication provider
    ///     used for token validation and identity verification.
    /// </remarks>
    public const string AuthenticationIssuer = "AuthenticationIssuer";

    /// <summary>
    ///     The environment variable name for the host name.
    /// </summary>
    /// <remarks>
    ///     Contains the name of the host machine where the application is running.
    ///     Commonly used in containerized environments and for logging/diagnostics.
    /// </remarks>
    public const string HostName = "HOSTNAME";
}
