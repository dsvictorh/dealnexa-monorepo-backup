using DealNexa.Net.Sdk.Service.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DealNexa.Net.Sdk.Service.Extensions;

/// <summary>
///     Provides extension methods for <see cref="IServiceCollection" />.
/// </summary>
public static class SimpleServiceConfigurationExtensions
{
    /// <summary>
    ///     Resolves a service of type <typeparamref name="T" /> from the service collection.
    /// </summary>
    /// <typeparam name="T">The type of service to resolve.</typeparam>
    /// <param name="services">The service collection to resolve from.</param>
    /// <returns>The resolved service instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="services" /> is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the service cannot be resolved.</exception>
    /// <remarks>
    ///     This method builds a <see cref="ServiceProvider" /> each time it's called, which can be expensive.
    ///     Use sparingly, primarily for configuration or startup scenarios. For runtime service resolution,
    ///     prefer dependency injection through constructors.
    /// </remarks>
    public static T ResolveService<T>(this IServiceCollection services) where T : class
    {
        ArgumentNullException.ThrowIfNull(services);

        using var provider = services.BuildServiceProvider();
        return provider.GetRequiredService<T>();
    }

    /// <summary>
    ///     Retrieves the configuration found for a given configuration section name.
    /// </summary>
    /// <param name="configuration">The configuration object.</param>
    /// <param name="configSectionName">The section to look for.</param>
    /// <typeparam name="TConfig">The resultant type.</typeparam>
    /// <returns>The configuration object of type <typeparamref name="TConfig" />.</returns>
    /// <exception cref="ArgumentNullException">Thrown when configuration or configSectionName is null.</exception>
    /// <exception cref="ConfigurationException">Thrown when configuration section is not found or cannot be bound.</exception>
    public static TConfig GetSectionConfig<TConfig>(this IConfiguration configuration,
        string configSectionName) where TConfig : class
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentException.ThrowIfNullOrWhiteSpace(configSectionName);

        try
        {
            var configSection = configuration.GetSection(configSectionName);
            if (!configSection.Exists())
                throw new ConfigurationException(
                    $"Configuration section '{configSectionName}' not found.");

            return configSection.Get<TConfig>()
                   ?? throw new ConfigurationException(
                       $"Failed to bind configuration section '{configSectionName}' to type '{typeof(TConfig).Name}'.");
        }
        catch (ConfigurationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new ConfigurationException(
                $"Exception occurred when loading configuration values from section '{configSectionName}'.",
                ex);
        }
    }

    /// <summary>
    ///     Adds the given configuration section into the service collection.
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configSectionName">(Optional) Config section name. Defaults to the type name.</param>
    /// <typeparam name="TConfig">Config type</typeparam>
    /// <returns>Config type object result</returns>
    /// <exception cref="ArgumentNullException">Thrown when services is null.</exception>
    /// <exception cref="ConfigurationException">Thrown when configuration section is not found.</exception>
    public static TConfig AddCustomConfiguration<TConfig>(
        this IServiceCollection services,
        string? configSectionName = null)
        where TConfig : class, new()
    {
        ArgumentNullException.ThrowIfNull(services);

        using var serviceProvider = services.BuildServiceProvider();
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();
        var sectionName = string.IsNullOrWhiteSpace(configSectionName) ? typeof(TConfig).Name : configSectionName;

        if (!configuration.HasConfigurationSection(sectionName))
            throw new ConfigurationException(
                $"Configuration section '{sectionName}' not found for type '{typeof(TConfig).Name}'.");

        var configSettings = new TConfig();
        configuration.Bind(sectionName, configSettings);
        services.AddSingleton(configSettings);
        return configSettings;
    }

    /// <summary>
    ///     Try to add the given configuration section into the service collection.
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configSettings">Out parameter for the config settings.</param>
    /// <param name="configSectionName">(Optional) Config section name. Defaults to the type name.</param>
    /// <typeparam name="TConfig">Config type</typeparam>
    /// <returns>True if successfully added, false if section not found.</returns>
    public static bool TryAddCustomConfiguration<TConfig>(
        this IServiceCollection services,
        out TConfig? configSettings,
        string? configSectionName = null)
        where TConfig : class, new()
    {
        ArgumentNullException.ThrowIfNull(services);

        try
        {
            using var serviceProvider = services.BuildServiceProvider();
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();
            var sectionName = string.IsNullOrWhiteSpace(configSectionName) ? typeof(TConfig).Name : configSectionName;

            if (!configuration.HasConfigurationSection(sectionName))
            {
                configSettings = null;
                return false;
            }

            configSettings = new TConfig();
            configuration.Bind(sectionName, configSettings);
            services.AddSingleton(configSettings);
            return true;
        }
        catch
        {
            configSettings = null;
            return false;
        }
    }

    /// <summary>
    ///     Checks if the given configuration section exists in the configuration object.
    /// </summary>
    /// <param name="configuration">Configuration object.</param>
    /// <param name="configSectionName">Configuration section name to look for.</param>
    /// <returns>True if the configuration section is found.</returns>
    /// <exception cref="ArgumentNullException">Thrown when configuration or configSectionName is null.</exception>
    public static bool HasConfigurationSection(this IConfiguration configuration, string configSectionName)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentException.ThrowIfNullOrWhiteSpace(configSectionName);

        var section = configuration.GetSection(configSectionName);
        return section.Exists();
    }
}
