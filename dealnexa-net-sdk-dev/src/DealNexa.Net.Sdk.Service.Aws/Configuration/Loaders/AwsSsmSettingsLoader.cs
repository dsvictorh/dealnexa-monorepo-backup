using Amazon;
using Amazon.SimpleSystemsManagement;
using Amazon.SimpleSystemsManagement.Model;
using DealNexa.Net.Sdk.Service.Abstractions;
using Microsoft.Extensions.Configuration;

namespace DealNexa.Net.Sdk.Service.Aws.Configuration.Loaders;

/// <summary>
///     Loads configuration from AWS Systems Manager (SSM) Parameter Store.
///     Supports hierarchical parameter paths and automatic conversion to .NET configuration format.
/// </summary>
public class AwsSsmSettingsLoader : IConfigurationLoader
{
    private readonly string? _parameterPath;
    private readonly List<string>? _parameterNames;
    private readonly RegionEndpoint? _region;
    private readonly bool _recursive;
    private readonly bool _withDecryption;

    /// <summary>
    ///     Initializes a new instance of the <see cref="AwsSsmSettingsLoader" /> class for loading parameters by path.
    /// </summary>
    /// <param name="parameterPath">
    ///     The path prefix for parameters to load (e.g., "/myapp/production/").
    ///     All parameters under this path will be loaded.
    /// </param>
    /// <param name="recursive">
    ///     If true, loads all parameters in the hierarchy under the specified path.
    ///     If false, only loads parameters at the exact path level.
    /// </param>
    /// <param name="withDecryption">
    ///     If true, decrypts SecureString parameters. Requires appropriate IAM permissions.
    /// </param>
    /// <param name="region">
    ///     The AWS region endpoint. If null, uses the default region from AWS configuration or environment variables.
    /// </param>
    public AwsSsmSettingsLoader(
        string parameterPath,
        bool recursive = true,
        bool withDecryption = true,
        RegionEndpoint? region = null)
    {
        if (string.IsNullOrWhiteSpace(parameterPath))
            throw new ArgumentException("Parameter path cannot be null or empty.", nameof(parameterPath));

        _parameterPath = parameterPath.TrimEnd('/') + "/";
        _recursive = recursive;
        _withDecryption = withDecryption;
        _region = region;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="AwsSsmSettingsLoader" /> class for loading specific parameters by
    ///     name.
    /// </summary>
    /// <param name="parameterNames">
    ///     List of specific parameter names to load (e.g., "/myapp/database/host", "/myapp/database/port").
    /// </param>
    /// <param name="withDecryption">
    ///     If true, decrypts SecureString parameters. Requires appropriate IAM permissions.
    /// </param>
    /// <param name="region">
    ///     The AWS region endpoint. If null, uses the default region from AWS configuration or environment variables.
    /// </param>
    public AwsSsmSettingsLoader(
        List<string> parameterNames,
        bool withDecryption = true,
        RegionEndpoint? region = null)
    {
        if (parameterNames == null || parameterNames.Count == 0)
            throw new ArgumentException("Parameter names list cannot be null or empty.", nameof(parameterNames));

        _parameterNames = parameterNames;
        _withDecryption = withDecryption;
        _region = region;
    }

    /// <summary>
    ///     Builds the application configuration from AWS SSM Parameter Store.
    /// </summary>
    /// <param name="includeEnvironmentVariables">
    ///     If true, environment variables will be added as the final configuration
    ///     source, overriding all other sources.
    /// </param>
    /// <returns>An <see cref="IConfigurationRoot" /> object representing the application configuration.</returns>
    public IConfigurationRoot LoadAndBuildConfiguration(bool includeEnvironmentVariables = true)
    {
        var configurationBuilder = new ConfigurationBuilder();
        var parameters = LoadParametersFromSsm();

        if (parameters.Count > 0) configurationBuilder.AddInMemoryCollection(parameters);

        // Add environment variables last so they override all other sources
        if (includeEnvironmentVariables) configurationBuilder.AddEnvironmentVariables();

        return configurationBuilder.Build();
    }

    /// <summary>
    ///     Extends an existing configuration by adding values from AWS SSM Parameter Store.
    ///     The values from SSM will override values from the existing configuration where keys overlap.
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
        var configurationBuilder = new ConfigurationBuilder()
            .AddConfiguration(existingConfiguration);

        var parameters = LoadParametersFromSsm();

        if (parameters.Count > 0) configurationBuilder.AddInMemoryCollection(parameters);

        // Add environment variables last so they override all other sources
        if (includeEnvironmentVariables) configurationBuilder.AddEnvironmentVariables();

        return configurationBuilder.Build();
    }

    /// <summary>
    ///     Loads parameters from AWS SSM Parameter Store and converts them to configuration key-value pairs.
    /// </summary>
    /// <returns>A dictionary containing the parameter names and values.</returns>
    private Dictionary<string, string?> LoadParametersFromSsm()
    {
        var parameters = new Dictionary<string, string?>();

        using var ssmClient = _region != null
            ? new AmazonSimpleSystemsManagementClient(_region)
            : new AmazonSimpleSystemsManagementClient();

        try
        {
            if (_parameterPath != null)
            {
                // Load parameters by path
                LoadParametersByPath(ssmClient, parameters);
            }
            else if (_parameterNames != null)
            {
                // Load specific parameters by name
                LoadParametersByName(ssmClient, parameters);
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                $"Failed to load parameters from AWS SSM: {ex.Message}",
                ex);
        }

        return parameters;
    }

    /// <summary>
    ///     Loads parameters from SSM by path prefix.
    /// </summary>
    private void LoadParametersByPath(IAmazonSimpleSystemsManagement ssmClient,
        Dictionary<string, string?> parameters)
    {
        string? nextToken = null;

        do
        {
            var request = new GetParametersByPathRequest
            {
                Path = _parameterPath,
                Recursive = _recursive,
                WithDecryption = _withDecryption,
                NextToken = nextToken
            };

            var response = ssmClient.GetParametersByPathAsync(request).GetAwaiter().GetResult();

            foreach (var parameter in response.Parameters)
            {
                var configKey = ConvertParameterNameToConfigKey(parameter.Name);
                parameters[configKey] = parameter.Value;
            }

            nextToken = response.NextToken;
        } while (!string.IsNullOrEmpty(nextToken));
    }

    /// <summary>
    ///     Loads specific parameters from SSM by name.
    /// </summary>
    private void LoadParametersByName(IAmazonSimpleSystemsManagement ssmClient,
        Dictionary<string, string?> parameters)
    {
        // SSM GetParameters API supports up to 10 parameters per request
        const int batchSize = 10;

        for (var i = 0; i < _parameterNames!.Count; i += batchSize)
        {
            var batch = _parameterNames.Skip(i).Take(batchSize).ToList();

            var request = new GetParametersRequest
            {
                Names = batch,
                WithDecryption = _withDecryption
            };

            var response = ssmClient.GetParametersAsync(request).GetAwaiter().GetResult();

            foreach (var parameter in response.Parameters)
            {
                var configKey = ConvertParameterNameToConfigKey(parameter.Name);
                parameters[configKey] = parameter.Value;
            }

            // Log invalid parameters if any
            if (response.InvalidParameters.Count > 0)
                Console.WriteLine(
                    $"Warning: The following SSM parameters were not found: {string.Join(", ", response.InvalidParameters)}");
        }
    }

    /// <summary>
    ///     Converts an SSM parameter name to a .NET configuration key.
    ///     Converts forward slashes to colons and removes the base path prefix if present.
    /// </summary>
    /// <param name="parameterName">The SSM parameter name (e.g., "/myapp/production/Database/Host").</param>
    /// <returns>
    ///     The configuration key (e.g., "Database:Host" if base path is "/myapp/production/",
    ///     or full path converted if no base path).
    /// </returns>
    private string ConvertParameterNameToConfigKey(string parameterName)
    {
        // Remove leading slash
        var key = parameterName.TrimStart('/');

        // If we have a base path, remove it from the parameter name
        if (_parameterPath != null)
        {
            var basePath = _parameterPath.TrimStart('/').TrimEnd('/');
            if (key.StartsWith(basePath + "/", StringComparison.OrdinalIgnoreCase))
                key = key.Substring(basePath.Length + 1);
        }

        // Convert forward slashes to colons for .NET configuration hierarchy
        return key.Replace('/', ':');
    }
}
