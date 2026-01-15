namespace DealNexa.Net.Sdk.Service.Constants.Defaults;

/// <summary>
///     Provides constant string values for standard environment names used in application deployment and configuration.
/// </summary>
/// <remarks>
///     These constants represent common software development lifecycle (SDLC) environment names.
///     Used for environment-specific configuration, deployment scripts, and conditional logic.
/// </remarks>
public static class EnvironmentNameDefaults
{
    /// <summary>
    ///     Development environment identifier.
    /// </summary>
    /// <remarks>
    ///     Used for local development and early-stage testing.
    ///     Typically includes debug features, verbose logging, and development tools.
    /// </remarks>
    public const string Dev = "Dev";

    /// <summary>
    ///     Quality Assurance environment identifier.
    /// </summary>
    /// <remarks>
    ///     Dedicated environment for QA team testing and validation.
    ///     Used for functional testing, regression testing, and quality validation before staging.
    /// </remarks>
    public const string QA = "QA";

    /// <summary>
    ///     Staging environment identifier.
    /// </summary>
    /// <remarks>
    ///     Pre-production environment that mirrors production configuration.
    ///     Used for final validation, performance testing, and deployment rehearsal.
    /// </remarks>
    public const string Stg = "Stg";

    /// <summary>
    ///     Testing environment identifier.
    /// </summary>
    /// <remarks>
    ///     General testing environment for automated and manual tests.
    ///     May be used for integration testing, system testing, or continuous testing pipelines.
    /// </remarks>
    public const string Testing = "Testing";

    /// <summary>
    ///     Production environment identifier.
    /// </summary>
    /// <remarks>
    ///     Live production environment serving end users.
    ///     Requires highest stability, security, and performance standards.
    /// </remarks>
    public const string Prod = "Prod";

    /// <summary>
    ///     User Acceptance Testing environment identifier.
    /// </summary>
    /// <remarks>
    ///     Environment where end users or stakeholders validate functionality.
    ///     Used for final acceptance testing before production deployment.
    /// </remarks>
    public const string UAT = "UAT";
}
