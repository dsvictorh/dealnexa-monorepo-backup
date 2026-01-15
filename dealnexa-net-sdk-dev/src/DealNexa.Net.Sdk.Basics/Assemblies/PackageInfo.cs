namespace DealNexa.Net.Sdk.Basics.Assemblies;

/// <summary>
///     Used to collect package's name and version.
/// </summary>
/// <remarks>
///     Represents metadata information about a NuGet package or assembly.
///     Useful for tracking dependencies, versioning, and package diagnostics.
/// </remarks>
public class PackageInfo
{
    /// <summary>
    ///     Gets or sets the name of the package.
    /// </summary>
    /// <value>
    ///     The package identifier or name. Defaults to an empty string.
    /// </value>
    public string PackageName { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the version of the package.
    /// </summary>
    /// <value>
    ///     The package version string (e.g., "1.0.0", "2.1.3-beta"). Defaults to an empty string.
    /// </value>
    public string Version { get; set; } = string.Empty;

    /// <summary>
    ///     Returns a string representation of the package information.
    /// </summary>
    /// <returns>
    ///     A formatted string containing the package name and version.
    /// </returns>
    /// <example>
    ///     Output format: "PackageInfo [PackageName: DealNexa.Net.Sdk.Basics, Version: 1.0.0]"
    /// </example>
    public override string ToString()
    {
        return $"{nameof(PackageInfo)} [" +
               $"{nameof(PackageName)}: {PackageName}, " +
               $"{nameof(Version)}: {Version}" +
               "]";
    }
}
