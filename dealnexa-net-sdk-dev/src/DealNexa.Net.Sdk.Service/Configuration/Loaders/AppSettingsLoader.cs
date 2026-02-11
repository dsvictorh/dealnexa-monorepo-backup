using DealNexa.Net.Sdk.Service.Abstractions;
using DealNexa.Net.Sdk.Service.Extensions;
using DealNexaLibs.Core.Utils;
using Microsoft.Extensions.Configuration;

namespace DealNexa.Net.Sdk.Service.Configuration.Provider;

public class AppSettingsLoader : IConfigurationLoader
{
    /// <summary>
    ///     Builds the application configuration from multiple sources, such as JSON files.
    ///     Supports variable substitution using ${VAR_NAME} or ${VAR_NAME:-default} syntax in JSON files.
    /// </summary>
    /// <param name="includeEnvironmentVariables">
    ///     If true, environment variables will be added as the final configuration
    ///     source, overriding all other sources.
    /// </param>
    /// <returns>An <see cref="IConfigurationRoot" /> object representing the application configuration.</returns>
    public IConfigurationRoot LoadAndBuildConfiguration(bool includeEnvironmentVariables = true)
    {
        return LoadAndBuildConfiguration(includeEnvironmentVariables, null);
    }

    /// <summary>
    ///     Extends an existing configuration by adding the same sources used in LoadAndBuildConfiguration.
    ///     The new sources will override values from the existing configuration where keys overlap.
    ///     Supports variable substitution using ${VAR_NAME} or ${VAR_NAME:-default} syntax in JSON files.
    /// </summary>
    /// <param name="existingConfiguration">The existing configuration root to extend.</param>
    /// <param name="includeEnvironmentVariables">
    ///     If true, environment variables will be added as the final configuration
    ///     source, overriding all other sources.
    /// </param>
    /// <returns>A new <see cref="IConfigurationRoot" /> object with the extended configuration.</returns>
    public IConfigurationRoot ExtendConfiguration(IConfigurationRoot existingConfiguration,
        bool includeEnvironmentVariables = true)
    {
        return ExtendConfiguration(existingConfiguration, includeEnvironmentVariables, null);
    }

    /// <summary>
    ///     Builds the application configuration from multiple sources, such as JSON files.
    ///     Supports variable substitution using ${VAR_NAME} or ${VAR_NAME:-default} syntax in JSON files.
    /// </summary>
    /// <param name="includeEnvironmentVariables">
    ///     If true, environment variables will be added as the final configuration
    ///     source, overriding all other sources.
    /// </param>
    /// <param name="basePath">
    ///     Optional base path for configuration file resolution. If not provided, uses AppInfo.Instance.AppBasePath.
    /// </param>
    /// <returns>An <see cref="IConfigurationRoot" /> object representing the application configuration.</returns>
    public IConfigurationRoot LoadAndBuildConfiguration(bool includeEnvironmentVariables, string? basePath)
    {
        // Retrieve file name without extension and file extension from the AppInfo instance
        var appSettingsFileNameWithoutExtension =
            Path.GetFileNameWithoutExtension(AppInfo.Instance.ApplicationSettingsFileName);
        var appSettingsFileExtension = Path.GetExtension(AppInfo.Instance.ApplicationSettingsFileName).TrimStart('.');

        // Use provided basePath or fallback to AppInfo.Instance.AppBasePath
        var configBasePath = basePath ?? AppInfo.Instance.AppBasePath;

        // Build the configuration from shared, application, credentials, and optional override settings files
        var configurationBuilder = new ConfigurationBuilder()
            .SetBasePath(configBasePath);

        // Add JSON files with variable substitution
        configurationBuilder.AddJsonFileWithSubstitution(AppInfo.Instance.SharedSettingsFileName, true);
        configurationBuilder.AddJsonFileWithSubstitution(AppInfo.Instance.ApplicationSettingsFileName);
        configurationBuilder.AddJsonFileWithSubstitution(AppInfo.Instance.CredentialSettingsFileName, true);

        if (AppInfo.Instance.EnableOverrideAllSettingsFile)
        {
            var overrideFileName =
                $"{appSettingsFileNameWithoutExtension}.{AppInfo.Instance.OverrideAllSettingsFileNameSuffix}.{appSettingsFileExtension}";
            configurationBuilder.AddJsonFileWithSubstitution(overrideFileName, true);
        }

        // Add environment variables last so they override all other sources
        if (includeEnvironmentVariables) configurationBuilder.AddEnvironmentVariables();

        return configurationBuilder.Build();
    }

    /// <summary>
    ///     Extends an existing configuration by adding the same sources used in LoadAndBuildConfiguration.
    ///     The new sources will override values from the existing configuration where keys overlap.
    ///     Supports variable substitution using ${VAR_NAME} or ${VAR_NAME:-default} syntax in JSON files.
    /// </summary>
    /// <param name="existingConfiguration">The existing configuration root to extend.</param>
    /// <param name="includeEnvironmentVariables">
    ///     If true, environment variables will be added as the final configuration
    ///     source, overriding all other sources.
    /// </param>
    /// <param name="basePath">
    ///     Optional base path for configuration file resolution. If not provided, uses AppInfo.Instance.AppBasePath.
    /// </param>
    /// <returns>A new <see cref="IConfigurationRoot" /> object with the extended configuration.</returns>
    public IConfigurationRoot ExtendConfiguration(IConfigurationRoot existingConfiguration,
        bool includeEnvironmentVariables, string? basePath)
    {
        // Retrieve file name without extension and file extension from the AppInfo instance
        var appSettingsFileNameWithoutExtension =
            Path.GetFileNameWithoutExtension(AppInfo.Instance.ApplicationSettingsFileName);
        var appSettingsFileExtension = Path.GetExtension(AppInfo.Instance.ApplicationSettingsFileName).TrimStart('.');

        // Use provided basePath or fallback to AppInfo.Instance.AppBasePath
        var configBasePath = basePath ?? AppInfo.Instance.AppBasePath;

        // Start with existing configuration and add new sources
        var configurationBuilder = new ConfigurationBuilder()
            .AddConfiguration(existingConfiguration)
            .SetBasePath(configBasePath);

        // Add JSON files with variable substitution
        configurationBuilder.AddJsonFileWithSubstitution(AppInfo.Instance.SharedSettingsFileName, true);
        configurationBuilder.AddJsonFileWithSubstitution(AppInfo.Instance.ApplicationSettingsFileName);
        configurationBuilder.AddJsonFileWithSubstitution(AppInfo.Instance.CredentialSettingsFileName, true);

        if (AppInfo.Instance.EnableOverrideAllSettingsFile)
        {
            var overrideFileName =
                $"{appSettingsFileNameWithoutExtension}.{AppInfo.Instance.OverrideAllSettingsFileNameSuffix}.{appSettingsFileExtension}";
            configurationBuilder.AddJsonFileWithSubstitution(overrideFileName, true);
        }

        // Add environment variables last so they override all other sources
        if (includeEnvironmentVariables) configurationBuilder.AddEnvironmentVariables();

        return configurationBuilder.Build();
    }
}
