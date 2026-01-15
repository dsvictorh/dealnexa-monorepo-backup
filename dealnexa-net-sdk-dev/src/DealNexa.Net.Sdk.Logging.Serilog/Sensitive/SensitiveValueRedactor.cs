using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace DealNexa.Net.Sdk.Logging.Serilog.Sensitive;

/// <summary>
///     Central redaction service that identifies and masks sensitive data in log messages and properties.
///     Provides deterministic, unit-test friendly redaction through property name matching and pattern-based detection.
///     Used by <see cref="SensitiveDataEnricher" /> and <see cref="MaskingDestructuringPolicy" /> to protect sensitive
///     information.
/// </summary>
/// <remarks>
///     The redactor supports two types of redaction:
///     <list type="number">
///         <item>
///             <description>
///                 Property name-based: Matches property names against a configured set of sensitive names
///                 (case-insensitive comparison).
///             </description>
///         </item>
///         <item>
///             <description>
///                 Pattern-based: Scans string values for sensitive patterns such as email addresses
///                 and Bearer tokens using regular expressions.
///             </description>
///         </item>
///     </list>
/// </remarks>
public sealed class SensitiveValueRedactor
{
    private static readonly Regex EmailRegex = new(
        @"(?i)\b[A-Z0-9._%+\-]+@[A-Z0-9.\-]+\.[A-Z]{2,}\b",
        RegexOptions.Compiled);

    // Simple pattern to catch typical Bearer tokens in text.
    private static readonly Regex BearerRegex = new(
        @"(?i)\bBearer\s+[A-Za-z0-9\-._~+/]+=*\b",
        RegexOptions.Compiled);

    private readonly HashSet<string> _names;
    private readonly bool _patternRedaction;

    /// <summary>
    ///     Initializes a new instance of the <see cref="SensitiveValueRedactor" /> class.
    /// </summary>
    /// <param name="propertyNamesToRedact">Collection of property names that should be redacted (case-insensitive).</param>
    /// <param name="redactionText">
    ///     The text to use when redacting sensitive values. Defaults to "***REDACTED***" if null or
    ///     empty.
    /// </param>
    /// <param name="patternRedaction">If true, enables pattern-based redaction of emails and Bearer tokens in string values.</param>
    public SensitiveValueRedactor(IEnumerable<string> propertyNamesToRedact, string redactionText,
        bool patternRedaction)
    {
        _names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var n in propertyNamesToRedact)
            if (!string.IsNullOrWhiteSpace(n))
                _names.Add(n.Trim());

        RedactionText = string.IsNullOrWhiteSpace(redactionText) ? "***REDACTED***" : redactionText;
        _patternRedaction = patternRedaction;
    }

    /// <summary>
    ///     Gets the text used to replace sensitive values during redaction.
    /// </summary>
    public string RedactionText { get; }

    /// <summary>
    ///     Determines whether the specified property name should be redacted.
    /// </summary>
    /// <param name="name">The property name to check.</param>
    /// <returns>True if the property name matches a configured sensitive name (case-insensitive); otherwise, false.</returns>
    public bool IsSensitivePropertyName(string name)
    {
        return !string.IsNullOrWhiteSpace(name) && _names.Contains(name);
    }

    /// <summary>
    ///     Redacts sensitive patterns (email addresses and Bearer tokens) from a string value.
    ///     This method only operates if pattern-based redaction is enabled.
    /// </summary>
    /// <param name="value">The string value to scan and redact.</param>
    /// <returns>
    ///     The input string with sensitive patterns replaced by redaction text,
    ///     or the original string if pattern redaction is disabled or the value is null/empty.
    /// </returns>
    public string RedactString(string value)
    {
        if (string.IsNullOrEmpty(value) || !_patternRedaction)
            return value;

        var redacted = EmailRegex.Replace(value, RedactionText);
        redacted = BearerRegex.Replace(redacted, $"Bearer {RedactionText}");
        return redacted;
    }

    /// <summary>
    ///     Redacts a value by replacing it entirely with redaction text.
    ///     This method performs complete value redaction to avoid partial information leaks.
    /// </summary>
    /// <param name="value">The value to redact (can be of any type).</param>
    /// <returns>The redaction text as an object.</returns>
    /// <remarks>
    ///     This method performs full value replacement. For partial masking strategies
    ///     (e.g., showing last 4 digits), a separate redaction strategy would need to be implemented.
    /// </remarks>
    public object RedactValue(object? value)
    {
        // We redact the whole value, regardless of type, to avoid partial leaks.
        // If you want "last 4 digits" style masking, we can add a separate strategy later.
        return RedactionText;
    }
}
