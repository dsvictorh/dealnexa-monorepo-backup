using Microsoft.Extensions.Configuration;

namespace DealNexa.Net.Sdk.Service.Abstractions;

/// <summary>
///     Defines a contract for application configuration providers that build application configuration.
/// </summary>
public interface IConfigurationLoader
{
    /// <summary>
    ///     Builds the application configuration from multiple sources.
    /// </summary>
    /// <param name="includeEnvironmentVariables">
    ///     If true, environment variables will be added as the final configuration
    ///     source, overriding all other sources.
    /// </param>
    /// <returns>An <see cref="IConfigurationRoot" /> object representing the application configuration.</returns>
    IConfigurationRoot LoadAndBuildConfiguration(bool includeEnvironmentVariables = true);

    /// <summary>
    ///     Extends an existing configuration by adding additional sources to it.
    /// </summary>
    /// <param name="existingConfiguration">The existing configuration root to extend.</param>
    /// <param name="includeEnvironmentVariables">
    ///     If true, environment variables will be added as the final configuration
    ///     source, overriding all other sources.
    /// </param>
    /// <returns>A new <see cref="IConfigurationRoot" /> object with the extended configuration.</returns>
    IConfigurationRoot ExtendConfiguration(IConfigurationRoot existingConfiguration,
        bool includeEnvironmentVariables = true);
}
