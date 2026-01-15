using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;

namespace DealNexa.Net.Sdk.Service.Extensions;

/// <summary>
///     Extension methods for <see cref="IConfigurationBuilder" />.
/// </summary>
public static class ConfigurationBuilderExtensions
{
    /// <summary>
    ///     Adds a JSON file to the configuration builder with environment variable substitution.
    ///     Supports ${VAR_NAME} and ${VAR_NAME:-default} syntax.
    /// </summary>
    /// <param name="builder">The configuration builder.</param>
    /// <param name="fileName">The name of the JSON file.</param>
    /// <param name="optional">Whether the file is optional.</param>
    /// <returns>The configuration builder for chaining.</returns>
    public static IConfigurationBuilder AddJsonFileWithSubstitution(this IConfigurationBuilder builder, string fileName,
        bool optional = false)
    {
        // Get base path from the file provider
        var basePath = string.Empty;
        if (builder.GetFileProvider() is PhysicalFileProvider physicalProvider) basePath = physicalProvider.Root;

        var filePath = string.IsNullOrEmpty(basePath)
            ? fileName
            : Path.Combine(basePath, fileName);

        if (!File.Exists(filePath))
        {
            if (!optional)
                throw new FileNotFoundException($"Required configuration file '{fileName}' was not found.", filePath);
            return builder;
        }

        var jsonContent = File.ReadAllText(filePath);
        var substitutedContent = SubstituteEnvironmentVariables(jsonContent);

        // Parse JSON and add as in-memory collection to avoid temp file issues
        var jsonData = JsonSerializer.Deserialize<Dictionary<string, object>>(substitutedContent);
        if (jsonData != null)
        {
            var flattenedData = FlattenJsonToDictionary(jsonData);
            builder.AddInMemoryCollection(flattenedData);
        }

        return builder;
    }

    /// <summary>
    ///     Flattens a nested JSON object into a flat dictionary with colon-separated keys.
    /// </summary>
    private static Dictionary<string, string?> FlattenJsonToDictionary(Dictionary<string, object> data,
        string prefix = "")
    {
        var result = new Dictionary<string, string?>();

        foreach (var kvp in data)
        {
            var key = string.IsNullOrEmpty(prefix) ? kvp.Key : $"{prefix}:{kvp.Key}";

            if (kvp.Value is JsonElement jsonElement)
            {
                ProcessJsonElement(result, key, jsonElement);
            }
            else if (kvp.Value is Dictionary<string, object> nestedDict)
            {
                var nested = FlattenJsonToDictionary(nestedDict, key);
                foreach (var nestedKvp in nested) result[nestedKvp.Key] = nestedKvp.Value;
            }
            else
            {
                result[key] = kvp.Value?.ToString();
            }
        }

        return result;
    }

    /// <summary>
    ///     Processes a JsonElement and adds it to the result dictionary.
    /// </summary>
    private static void ProcessJsonElement(Dictionary<string, string?> result, string key, JsonElement element)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                var index = 0;
                foreach (var property in element.EnumerateObject())
                {
                    var propertyKey = $"{key}:{property.Name}";
                    ProcessJsonElement(result, propertyKey, property.Value);
                    index++;
                }

                break;

            case JsonValueKind.Array:
                var arrayIndex = 0;
                foreach (var item in element.EnumerateArray())
                {
                    var arrayKey = $"{key}:{arrayIndex}";
                    ProcessJsonElement(result, arrayKey, item);
                    arrayIndex++;
                }

                break;

            case JsonValueKind.String:
                result[key] = element.GetString();
                break;

            case JsonValueKind.Number:
                result[key] = element.GetRawText();
                break;

            case JsonValueKind.True:
            case JsonValueKind.False:
                result[key] = element.GetBoolean().ToString();
                break;

            case JsonValueKind.Null:
                result[key] = null;
                break;
        }
    }

    /// <summary>
    ///     Substitutes environment variables in the format ${VAR_NAME} or ${VAR_NAME:-default}.
    /// </summary>
    /// <param name="content">The content to process.</param>
    /// <returns>The content with environment variables substituted.</returns>
    private static string SubstituteEnvironmentVariables(string content)
    {
        // Pattern matches ${VAR_NAME} or ${VAR_NAME:-default value}
        var pattern = @"\$\{([^}:]+)(?::-(.[^}]*))?\}";

        return Regex.Replace(content, pattern, match =>
        {
            var varName = match.Groups[1].Value.Trim();
            var defaultValue = match.Groups[2].Success ? match.Groups[2].Value.Trim() : null;

            var envValue = Environment.GetEnvironmentVariable(varName);

            if (envValue != null) return envValue;

            if (defaultValue != null) return defaultValue;

            // No value found and no default - leave as is
            return match.Value;
        });
    }
}
