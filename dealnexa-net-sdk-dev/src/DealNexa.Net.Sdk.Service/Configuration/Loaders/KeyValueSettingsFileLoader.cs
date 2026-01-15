using System.Text;
using System.Text.RegularExpressions;
using DealNexa.Net.Sdk.Service.Abstractions;
using Microsoft.Extensions.Configuration;

namespace DealNexa.Net.Sdk.Service.Configuration.Provider;

/// <summary>
///     Loads configuration from key-value files such as .env or .properties files.
/// </summary>
public class KeyValueSettingsFileLoader : IConfigurationLoader
{
    private readonly char _commentPrefix;
    private readonly string _filePath;
    private readonly bool _optional;

    /// <summary>
    ///     Initializes a new instance of the <see cref="KeyValueSettingsFileLoader" /> class.
    /// </summary>
    /// <param name="filePath">The path to the key-value file.</param>
    /// <param name="optional">Whether the file is optional. If false and file doesn't exist, an exception will be thrown.</param>
    /// <param name="commentPrefix">The character that indicates a comment line. Defaults to '#'.</param>
    public KeyValueSettingsFileLoader(string filePath, bool optional = true, char commentPrefix = '#')
    {
        _filePath = filePath;
        _optional = optional;
        _commentPrefix = commentPrefix;
    }

    /// <summary>
    ///     Builds the application configuration from a key-value file.
    /// </summary>
    /// <param name="includeEnvironmentVariables">
    ///     If true, environment variables will be added as the final configuration
    ///     source, overriding all other sources.
    /// </param>
    /// <returns>An <see cref="IConfigurationRoot" /> object representing the application configuration.</returns>
    public IConfigurationRoot LoadAndBuildConfiguration(bool includeEnvironmentVariables = true)
    {
        var configurationBuilder = new ConfigurationBuilder();
        var keyValuePairs = ParseKeyValueFile(_filePath);

        if (keyValuePairs.Count > 0) configurationBuilder.AddInMemoryCollection(keyValuePairs);

        // Add environment variables last so they override all other sources
        if (includeEnvironmentVariables) configurationBuilder.AddEnvironmentVariables();

        return configurationBuilder.Build();
    }

    /// <summary>
    ///     Extends an existing configuration by adding values from a key-value file.
    ///     The values from the file will override values from the existing configuration where keys overlap.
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

        var keyValuePairs = ParseKeyValueFile(_filePath);

        if (keyValuePairs.Count > 0) configurationBuilder.AddInMemoryCollection(keyValuePairs);

        // Add environment variables last so they override all other sources
        if (includeEnvironmentVariables) configurationBuilder.AddEnvironmentVariables();

        return configurationBuilder.Build();
    }

    /// <summary>
    ///     Parses a key-value file into a dictionary.
    ///     Supports multi-line quoted values, escaped characters, and spaces in values.
    /// </summary>
    /// <param name="filePath">The path to the file to parse.</param>
    /// <returns>A dictionary containing the parsed key-value pairs.</returns>
    private Dictionary<string, string?> ParseKeyValueFile(string filePath)
    {
        var keyValuePairs = new Dictionary<string, string?>();

        if (!File.Exists(filePath))
        {
            if (!_optional) throw new FileNotFoundException($"Required key-value file '{filePath}' was not found.");
            return keyValuePairs;
        }

        var lines = File.ReadAllLines(filePath);
        var i = 0;

        while (i < lines.Length)
        {
            var line = lines[i];
            var trimmedLine = line.Trim();

            // Skip empty lines and comments
            if (string.IsNullOrWhiteSpace(trimmedLine) || trimmedLine.StartsWith(_commentPrefix))
            {
                i++;
                continue;
            }

            // Find the first '=' separator
            var separatorIndex = trimmedLine.IndexOf('=');
            if (separatorIndex <= 0)
            {
                // Skip lines without '=' or with '=' at the start
                i++;
                continue;
            }

            var key = trimmedLine.Substring(0, separatorIndex).Trim();
            var valueStart = trimmedLine.Substring(separatorIndex + 1);

            // Parse the value (may span multiple lines if quoted)
            var (value, linesConsumed) = ParseValue(lines, i, valueStart);
            i += linesConsumed;

            keyValuePairs[key] = value;
        }

        // Expand variable references in values
        ExpandVariableReferences(keyValuePairs);

        return keyValuePairs;
    }

    /// <summary>
    ///     Parses a value, handling quotes, multi-line values, and escape sequences.
    /// </summary>
    /// <param name="lines">All lines from the file.</param>
    /// <param name="currentLineIndex">The current line index.</param>
    /// <param name="valueStart">The value portion after the '=' on the current line.</param>
    /// <returns>A tuple containing the parsed value and the number of lines consumed.</returns>
    private (string? value, int linesConsumed) ParseValue(string[] lines, int currentLineIndex, string valueStart)
    {
        var trimmedValue = valueStart.TrimStart();

        // Check if value is quoted
        if (trimmedValue.Length > 0 && (trimmedValue[0] == '"' || trimmedValue[0] == '\''))
        {
            var quoteChar = trimmedValue[0];
            return ParseQuotedValue(lines, currentLineIndex, valueStart, quoteChar);
        }

        // Unquoted value - trim trailing whitespace, process escape sequences, preserve internal spaces
        var unquotedValue = valueStart.TrimStart();

        // Find end of value (comment or end of line)
        var commentIndex = unquotedValue.IndexOf(_commentPrefix);
        if (commentIndex > 0)
            unquotedValue = unquotedValue.Substring(0, commentIndex).TrimEnd();
        else
            unquotedValue = unquotedValue.TrimEnd();

        // Process escape sequences in unquoted values
        var processedValue = ProcessEscapeSequences(unquotedValue);

        return (processedValue, 1);
    }

    /// <summary>
    ///     Parses a quoted value that may span multiple lines.
    /// </summary>
    /// <param name="lines">All lines from the file.</param>
    /// <param name="currentLineIndex">The current line index.</param>
    /// <param name="valueStart">The value portion after the '=' on the current line.</param>
    /// <param name="quoteChar">The quote character (' or ").</param>
    /// <returns>A tuple containing the parsed value and the number of lines consumed.</returns>
    private (string? value, int linesConsumed) ParseQuotedValue(string[] lines, int currentLineIndex, string valueStart,
        char quoteChar)
    {
        var result = new StringBuilder();
        var lineIndex = currentLineIndex;
        var startPos = valueStart.IndexOf(quoteChar) + 1;
        var currentLine = valueStart;
        var foundClosingQuote = false;

        while (lineIndex < lines.Length)
        {
            var searchStart = lineIndex == currentLineIndex ? startPos : 0;
            var lineToSearch = lineIndex == currentLineIndex ? currentLine : lines[lineIndex];

            for (var i = searchStart; i < lineToSearch.Length; i++)
            {
                var ch = lineToSearch[i];

                // Check for escape character
                if (ch == '\\' && i + 1 < lineToSearch.Length)
                {
                    var nextChar = lineToSearch[i + 1];
                    // Process escape sequence
                    switch (nextChar)
                    {
                        case 'n':
                            result.Append('\n');
                            i++;
                            break;
                        case 'r':
                            result.Append('\r');
                            i++;
                            break;
                        case 't':
                            result.Append('\t');
                            i++;
                            break;
                        case '\\':
                            result.Append('\\');
                            i++;
                            break;
                        case '"':
                            result.Append('"');
                            i++;
                            break;
                        case '\'':
                            result.Append('\'');
                            i++;
                            break;
                        default:
                            // Unknown escape - keep the backslash
                            result.Append(ch);
                            break;
                    }
                }
                else if (ch == quoteChar)
                {
                    // Found closing quote
                    foundClosingQuote = true;
                    return (result.ToString(), lineIndex - currentLineIndex + 1);
                }
                else
                {
                    result.Append(ch);
                }
            }

            // If we haven't found the closing quote, add a newline and continue to next line
            if (!foundClosingQuote)
            {
                lineIndex++;
                if (lineIndex < lines.Length) result.Append('\n');
            }
        }

        // Reached end of file without closing quote - return what we have
        return (result.ToString(), lineIndex - currentLineIndex);
    }

    /// <summary>
    ///     Processes escape sequences in unquoted values.
    /// </summary>
    /// <param name="value">The value to process.</param>
    /// <returns>The value with escape sequences processed.</returns>
    private string ProcessEscapeSequences(string value)
    {
        if (string.IsNullOrEmpty(value) || !value.Contains('\\')) return value;

        var result = new StringBuilder();

        for (var i = 0; i < value.Length; i++)
            if (value[i] == '\\' && i + 1 < value.Length)
            {
                var nextChar = value[i + 1];
                switch (nextChar)
                {
                    case 'n':
                        result.Append('\n');
                        i++;
                        break;
                    case 'r':
                        result.Append('\r');
                        i++;
                        break;
                    case 't':
                        result.Append('\t');
                        i++;
                        break;
                    case '\\':
                        result.Append('\\');
                        i++;
                        break;
                    default:
                        // Unknown escape - keep the backslash
                        result.Append(value[i]);
                        break;
                }
            }
            else
            {
                result.Append(value[i]);
            }

        return result.ToString();
    }

    /// <summary>
    ///     Expands variable references in the format ${VAR_NAME} within values.
    ///     First checks if the variable exists in the current key-value pairs, then checks environment variables.
    /// </summary>
    /// <param name="keyValuePairs">The dictionary of key-value pairs to process.</param>
    private void ExpandVariableReferences(Dictionary<string, string?> keyValuePairs)
    {
        var maxIterations = 10; // Prevent infinite loops in circular references
        var changed = true;
        var iteration = 0;

        while (changed && iteration < maxIterations)
        {
            changed = false;
            iteration++;

            // Create a list of keys to avoid modifying collection while iterating
            var keys = keyValuePairs.Keys.ToList();

            foreach (var key in keys)
            {
                var value = keyValuePairs[key];
                if (string.IsNullOrEmpty(value) || !value.Contains("${")) continue;

                var expandedValue = ExpandVariableReferencesInString(value, keyValuePairs);
                if (expandedValue != value)
                {
                    keyValuePairs[key] = expandedValue;
                    changed = true;
                }
            }
        }
    }

    /// <summary>
    ///     Expands variable references in a single string value.
    /// </summary>
    /// <param name="value">The value to expand.</param>
    /// <param name="keyValuePairs">The dictionary of available variables.</param>
    /// <returns>The value with variables expanded.</returns>
    private string ExpandVariableReferencesInString(string value, Dictionary<string, string?> keyValuePairs)
    {
        var pattern = @"\$\{([^}:]+)(?::-(.[^}]*))?\}";

        return Regex.Replace(value, pattern, match =>
        {
            var varName = match.Groups[1].Value.Trim();
            var defaultValue = match.Groups[2].Success ? match.Groups[2].Value : null;

            // First, check if the variable exists in the current key-value pairs
            if (keyValuePairs.TryGetValue(varName, out var keyValue) && keyValue != null) return keyValue;

            // Then, check environment variables
            var envValue = Environment.GetEnvironmentVariable(varName);
            if (envValue != null) return envValue;

            // Use default value if provided
            if (defaultValue != null) return defaultValue;

            // No value found - leave as is
            return match.Value;
        });
    }
}
