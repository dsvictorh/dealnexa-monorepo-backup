using System.Diagnostics;
using System.Reflection;

namespace DealNexa.Net.Sdk.Basics.Abstractions;

/// <summary>
///     Abstract class that combines a set of basic application information properties.
/// </summary>
/// <remarks>
///     Implement/extend this class in your application code in Singleton pattern
///     to have access at any time to your app information.
/// </remarks>
public abstract class AppInfoBase
{
    private readonly Lazy<string> _appAssemblyName;

    /// <summary>
    ///     Initializes a new instance of the <see cref="AppInfoBase" /> class.
    /// </summary>
    /// <param name="appExecutingAssembly">The executing <see cref="Assembly" /></param>
    /// <exception cref="ArgumentNullException">Thrown when appExecutingAssembly is null.</exception>
    protected AppInfoBase(Assembly appExecutingAssembly)
    {
        ArgumentNullException.ThrowIfNull(appExecutingAssembly);

        AppAssembly = appExecutingAssembly;
        _appAssemblyName = new Lazy<string>(() =>
            new AssemblyName(AppAssembly.FullName ?? string.Empty).Name ?? string.Empty);
    }

    /// <summary>
    ///     Gets the underlying <see cref="Assembly" /> being represented by this <see cref="AppInfoBase" /> object.
    /// </summary>
    /// <value>The executing assembly object.</value>
    public Assembly AppAssembly { get; }

    /// <summary>
    ///     Returns the executing assembly name.
    /// </summary>
    public string AppAssemblyName => _appAssemblyName.Value;

    /// <summary>
    ///     Gets the base path of the application.
    ///     Returns the current working directory in most cases (development, debug, design-time tools).
    ///     Only returns the assembly location when it matches the current directory (production/deployed mode).
    /// </summary>
    public string AppBasePath
    {
        get
        {
            var assemblyLocation = Path.GetDirectoryName(AppAssembly.Location) ?? string.Empty;
            var currentDirectory = Directory.GetCurrentDirectory();

            // In production, assembly location and current directory are typically the same
            // Return assembly location to ensure we're explicitly using the executable's directory
            if (!string.IsNullOrEmpty(assemblyLocation) &&
                assemblyLocation.Equals(currentDirectory, StringComparison.OrdinalIgnoreCase))
            {
                return assemblyLocation;
            }

            // For all other scenarios (development, debug, design-time tools), use current directory
            return currentDirectory;
        }
    }

    /// <summary>
    ///     Gets the name of the current application process.
    /// </summary>
    public string AppProcessName => Process.GetCurrentProcess().ProcessName;

    /// <summary>
    ///     Gets the version of the application's assembly.
    /// </summary>
    public Version AppVersion => AppAssembly.GetName().Version ?? new Version();

    /// <summary>
    ///     Gets the version of the application's assembly as a string.
    /// </summary>
    public string AppVersionString => AppVersion.ToString();

    /// <summary>
    ///     Gets the product name of the application from the assembly's <see cref="AssemblyProductAttribute" />.
    /// </summary>
    public string AppProductName =>
        AppAssembly.GetCustomAttribute<AssemblyProductAttribute>()?.Product ?? string.Empty;

    /// <summary>
    ///     Gets the company name of the application from the assembly's <see cref="AssemblyCompanyAttribute" />.
    /// </summary>
    public string AppCompany => AppAssembly.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company ?? string.Empty;

    /// <summary>
    ///     Gets the description of the application from the assembly's <see cref="AssemblyDescriptionAttribute" />.
    /// </summary>
    public string AppDescription =>
        AppAssembly.GetCustomAttribute<AssemblyDescriptionAttribute>()?.Description ?? string.Empty;

    /// <summary>
    ///     Gets the copyright information of the application from the assembly's <see cref="AssemblyCopyrightAttribute" />.
    /// </summary>
    public string AppCopyright =>
        AppAssembly.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright ?? string.Empty;

    /// <summary>
    ///     Returns the current environment DotNet version.
    /// </summary>
    public string AppDotNetVersion => Environment.Version.ToString();

    /// <summary>
    ///     Retrieves the application version with a specified number of parts.
    /// </summary>
    /// <param name="parts">The number of version parts to return (must be between 1 and 4).</param>
    /// <returns>A string representing the version number with the specified number of parts.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="parts" /> is less than 1 or greater than 4.</exception>
    public string GetVersion(int parts = 3)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(parts, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(parts, 4);

        return AppVersion.ToString(parts);
    }
}
