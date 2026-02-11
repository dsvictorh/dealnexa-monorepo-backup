using System.Reflection;
using System.Runtime.InteropServices;
using DealNexa.Net.Sdk.Basics.Abstractions;

namespace DealNexaLibs.Core.Utils;

/// <summary>
///     Provides application information and utility methods, including settings file names,
///     environment details, and application startup/termination messages.
///     Implements the Singleton pattern.
/// </summary>
public class AppInfo : AppInfoBase
{
    public const string SettingsFileDefaultExtension = "json";
    private static AppInfo? _instance;
    public readonly string AppParentName = "DealNexaApps";

    /// <summary>
    ///     Private constructor to prevent external instantiation,
    ///     enforcing the Singleton pattern.
    /// </summary>
    /// <param name="appExecutingAssembly">The executing assembly of the application.</param>
    private AppInfo(Assembly appExecutingAssembly) : base(appExecutingAssembly)
    {
    }

    /// <summary>
    ///     Singleton instance of the <see cref="AppInfo" /> class.
    /// </summary>
    public static AppInfo Instance
    {
        get
        {
            if (_instance == null) _instance = new AppInfo(Assembly.GetEntryAssembly()!);

            return _instance;
        }
    }

    public string ApplicationSettingsFileName { get; private set; } = string.Empty;
    public string SharedSettingsFileName { get; private set; } = string.Empty;
    public string CredentialSettingsFileName { get; private set; } = "creds";
    public string OverrideAllSettingsFileNameSuffix { get; private set; } = "override";
    public bool EnableOverrideAllSettingsFile { get; private set; }

    /// <summary>
    ///     Sets the application settings file name with the specified extension.
    /// </summary>
    /// <param name="applicationSettingsFileName">The base name of the settings file.</param>
    /// <param name="fileExtension">The file extension (default is "json").</param>
    /// <returns>The updated <see cref="AppInfo" /> instance for chaining.</returns>
    /// <exception cref="ArgumentException">
    ///     Thrown when <paramref name="applicationSettingsFileName" /> is null, empty, or
    ///     consists only of whitespace.
    /// </exception>
    public AppInfo SetApplicationSettingsFileName(string applicationSettingsFileName,
        string fileExtension = SettingsFileDefaultExtension)
    {
        if (string.IsNullOrWhiteSpace(applicationSettingsFileName))
            throw new ArgumentException("Application settings file name cannot be null or empty.",
                nameof(applicationSettingsFileName));
        ApplicationSettingsFileName = AppendFileExtension(applicationSettingsFileName, fileExtension);
        return this;
    }

    /// <summary>
    ///     Sets the shared settings file name with the specified extension.
    ///     The shared settings file is optional.
    /// </summary>
    /// <param name="sharedSettingsFileName">
    ///     The base name of the shared settings file. Pass null or empty to indicate no
    ///     shared settings file.
    /// </param>
    /// <param name="fileExtension">The file extension (default is "json").</param>
    /// <returns>The updated <see cref="AppInfo" /> instance for chaining.</returns>
    public AppInfo SetSharedSettingsFileName(string? sharedSettingsFileName,
        string fileExtension = SettingsFileDefaultExtension)
    {
        if (string.IsNullOrWhiteSpace(sharedSettingsFileName))
            SharedSettingsFileName = string.Empty;
        else
            SharedSettingsFileName = AppendFileExtension(sharedSettingsFileName, fileExtension);
        return this;
    }

    /// <summary>
    ///     Sets the credential settings file name with the specified extension.
    ///     The credential settings file is optional and defaults to "creds".
    /// </summary>
    /// <param name="credentialSettingsFileName">
    ///     The base name of the credentials file. Pass null or empty to indicate no
    ///     credential settings file.
    /// </param>
    /// <param name="fileExtension">The file extension (default is "json").</param>
    /// <returns>The updated <see cref="AppInfo" /> instance for chaining.</returns>
    public AppInfo SetCredentialSettingsFileName(string? credentialSettingsFileName,
        string fileExtension = SettingsFileDefaultExtension)
    {
        if (string.IsNullOrWhiteSpace(credentialSettingsFileName))
            CredentialSettingsFileName = string.Empty;
        else
            CredentialSettingsFileName = AppendFileExtension(credentialSettingsFileName, fileExtension);
        return this;
    }

    /// <summary>
    ///     Changes the file name suffix for the optional override-all settings file.
    /// </summary>
    /// <param name="overrideAllSettingsFileNameSuffix">The new suffix to be used for override settings.</param>
    /// <returns>The updated <see cref="AppInfo" /> instance for chaining.</returns>
    public AppInfo SetOverrideAllSettingsFileNameSuffix(string overrideAllSettingsFileNameSuffix)
    {
        OverrideAllSettingsFileNameSuffix = overrideAllSettingsFileNameSuffix;
        return this;
    }

    /// <summary>
    ///     Enables or disables the override-all settings file functionality.
    /// </summary>
    /// <param name="enable">True to enable the override-all settings file; otherwise, false.</param>
    /// <returns>The updated <see cref="AppInfo" /> instance for chaining.</returns>
    public AppInfo SetEnableOverrideAllSettingsFile(bool enable)
    {
        EnableOverrideAllSettingsFile = enable;
        return this;
    }

    /// <summary>
    ///     Gets a default application startup message for logging purposes.
    /// </summary>
    /// <returns>A string representing the startup message.</returns>
    public string GetAppStartupMessage()
    {
        return $"**** {_instance!.AppProductName} Version: {_instance.AppVersionString} - Application Starting ****";
    }

    /// <summary>
    ///     Gets the environment details message, including the .NET version and OS description.
    /// </summary>
    /// <returns>A string containing environment details for logging.</returns>
    public string GetAppEnvDetailsMessage()
    {
        return $"Environment: .NET {_instance!.AppDotNetVersion} | {RuntimeInformation.OSDescription}";
    }

    /// <summary>
    ///     Gets a default application termination message for logging purposes.
    /// </summary>
    /// <returns>A string representing the termination message.</returns>
    public string GetAppTerminationMessage()
    {
        return $"**** {_instance!.AppProductName} Version: {_instance.AppVersionString} - Application Terminated ****";
    }

    /// <summary>
    ///     Helper method to append a file extension to a base file name.
    /// </summary>
    /// <param name="baseFileName">The base file name.</param>
    /// <param name="fileExtension">The file extension.</param>
    /// <returns>The file name with the appended extension.</returns>
    private string AppendFileExtension(string baseFileName, string fileExtension)
    {
        fileExtension = fileExtension.TrimStart('.');
        return !string.IsNullOrEmpty(fileExtension) ? $"{baseFileName}.{fileExtension}" : baseFileName;
    }
}
