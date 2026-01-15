using DealNexa.Net.Sdk.Service.Constants.Defaults;
using Microsoft.Extensions.Hosting;

namespace DealNexa.Net.Sdk.Service.Utils;

public static class EnvironmentUtils
{
    /// <summary>
    ///     Default value used when the hostname environment variable is not defined.
    /// </summary>
    public const string NotAvailableHostname = "NotAvailable";

    /// <summary>
    ///     Default value used when the environment name variable is not defined.
    /// </summary>
    public const string NotAvailableEnvironmentName = "NotAvailable";

    private static readonly string RuntimeEnvironmentVariable =
        Environment.GetEnvironmentVariable(EnvironmentVariableDefaults.AspNetCoreEnvironment) ?? string.Empty;

    private static readonly string ApplicationHostNameVariable =
        Environment.GetEnvironmentVariable(EnvironmentVariableDefaults.HostName) ?? string.Empty;

    /// <summary>
    ///     Returns the current environment DotNet version.
    /// </summary>
    public static string DotNetVersion => Environment.Version.ToString();

    /// <summary>
    ///     Returns true if the current environment name variable was found defined.
    /// </summary>
    public static bool IsRuntimeEnvironmentAvailable => !string.IsNullOrWhiteSpace(RuntimeEnvironmentVariable);

    /// <summary>
    ///     Returns true if the current environment hostname variable was found defined.
    /// </summary>
    public static bool IsHostNameAvailable => !string.IsNullOrWhiteSpace(ApplicationHostNameVariable);

    /// <summary>
    ///     Returns the value for the current environment name variable.
    /// </summary>
    /// <remarks>Returns <see cref="NotAvailableEnvironmentName" /> when the variable is not defined.</remarks>
    public static string RuntimeEnvironment => IsRuntimeEnvironmentAvailable
        ? RuntimeEnvironmentVariable
        : NotAvailableEnvironmentName;

    /// <summary>
    ///     Returns the value for the current environment hostname variable.
    /// </summary>
    /// <remarks>Returns <see cref="NotAvailableHostname" /> when the variable is not defined.</remarks>
    public static string HostName => IsHostNameAvailable
        ? ApplicationHostNameVariable
        : NotAvailableHostname;

    /// <summary>
    ///     Returns true if the current environment name variable is: 'development' or 'dev'.
    /// </summary>
    /// <remarks>Case is ignored for comparison.</remarks>
    public static bool IsRunningDevelopment =>
        RuntimeEnvironment.Equals(EnvironmentNameDefaults.Dev, StringComparison.InvariantCultureIgnoreCase) ||
        RuntimeEnvironment.Equals(Environments.Development, StringComparison.InvariantCultureIgnoreCase);

    /// <summary>
    ///     Returns true if the current environment name variable starts with 'qa' or is 'testing'.
    /// </summary>
    /// <remarks>Case is ignored for comparison.</remarks>
    public static bool IsRunningQa =>
        RuntimeEnvironment.ToLower().StartsWith(EnvironmentNameDefaults.QA.ToLower()) ||
        RuntimeEnvironment.ToLower().Equals(EnvironmentNameDefaults.Testing.ToLower());

    /// <summary>
    ///     Returns true if the current environment name variable is: 'staging' or 'stg'.
    /// </summary>
    /// <remarks>Case is ignored for comparison.</remarks>
    public static bool IsRunningStaging =>
        RuntimeEnvironment.Equals(EnvironmentNameDefaults.Stg, StringComparison.InvariantCultureIgnoreCase) ||
        RuntimeEnvironment.Equals(Environments.Staging, StringComparison.InvariantCultureIgnoreCase);

    /// <summary>
    ///     Returns true if the current environment name variable is: 'uat'.
    /// </summary>
    /// <remarks>Case is ignored for comparison.</remarks>
    public static bool IsRunningUat =>
        RuntimeEnvironment.Equals(EnvironmentNameDefaults.UAT, StringComparison.InvariantCultureIgnoreCase);

    /// <summary>
    ///     Returns true if the current environment name variable is: 'production' or 'prod'.
    /// </summary>
    /// <remarks>Case is ignored for comparison.</remarks>
    public static bool IsRunningProduction =>
        RuntimeEnvironment.Equals(EnvironmentNameDefaults.Prod, StringComparison.InvariantCultureIgnoreCase) ||
        RuntimeEnvironment.Equals(Environments.Production, StringComparison.InvariantCultureIgnoreCase);

    /// <summary>
    ///     Returns true if the operating system is 64 bits
    /// </summary>
    /// <returns>True if OS is 64 bits</returns>
    public static bool Is64BitOperatingSystem()
    {
        return Environment.Is64BitOperatingSystem;
    }

    /// <summary>
    ///     Determines if the current platform is Windows.
    /// </summary>
    /// <returns>True if the platform is Windows, otherwise false.</returns>
    public static bool IsWindows()
    {
        return Environment.OSVersion.Platform == PlatformID.Win32NT ||
               Environment.OSVersion.Platform == PlatformID.Win32Windows;
    }

    /// <summary>
    ///     Gets the Computer name
    /// </summary>
    /// <returns></returns>
    public static string ComputerName()
    {
        return Environment.MachineName.Trim();
    }
}
