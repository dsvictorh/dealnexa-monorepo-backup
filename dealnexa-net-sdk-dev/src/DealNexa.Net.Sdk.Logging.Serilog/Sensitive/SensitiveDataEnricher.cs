using System.Collections.Generic;
using Serilog.Core;
using Serilog.Events;

namespace DealNexa.Net.Sdk.Logging.Serilog.Sensitive;

/// <summary>
///     Serilog log event enricher that redacts sensitive properties directly on the log event before it reaches any sink.
///     This enricher performs two types of redaction: property name-based redaction and pattern-based redaction within
///     string values.
///     Works in conjunction with <see cref="SensitiveValueRedactor" /> to identify and mask sensitive information.
/// </summary>
/// <remarks>
///     The enricher operates in two phases:
///     <list type="number">
///         <item>
///             <description>
///                 Deterministic redaction: Properties with names matching sensitive patterns (e.g., "Password", "ApiKey")
///                 are replaced with redaction text.
///             </description>
///         </item>
///         <item>
///             <description>
///                 Pattern-based redaction: String property values are scanned for sensitive patterns
///                 (e.g., credit card numbers, email addresses) and redacted accordingly.
///             </description>
///         </item>
///     </list>
/// </remarks>
public sealed class SensitiveDataEnricher : ILogEventEnricher
{
    private readonly SensitiveValueRedactor _redactor;

    /// <summary>
    ///     Initializes a new instance of the <see cref="SensitiveDataEnricher" /> class.
    /// </summary>
    /// <param name="redactor">The redactor used to identify and mask sensitive data in log events.</param>
    public SensitiveDataEnricher(SensitiveValueRedactor redactor)
    {
        _redactor = redactor;
    }

    /// <summary>
    ///     Enriches the log event by redacting sensitive properties and string patterns.
    ///     This method is called for each log event before it is written to any sink.
    /// </summary>
    /// <param name="logEvent">The log event to enrich with sensitive data redaction.</param>
    /// <param name="propertyFactory">Factory for creating log event properties (not used in this implementation).</param>
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        if (logEvent.Properties.Count == 0)
            return;

        var updates = new Dictionary<string, LogEventPropertyValue>();

        foreach (var kvp in logEvent.Properties)
        {
            var propName = kvp.Key;

            // Deterministic: redact by property name
            if (_redactor.IsSensitivePropertyName(propName))
            {
                updates[propName] = new ScalarValue(_redactor.RedactionText);
                continue;
            }

            // Optional safety net: redact patterns inside string values
            if (kvp.Value is ScalarValue sv && sv.Value is string str)
            {
                var redacted = _redactor.RedactString(str);
                if (redacted != str)
                    updates[propName] = new ScalarValue(redacted);
            }
        }

        foreach (var u in updates)
            logEvent.AddOrUpdateProperty(new LogEventProperty(u.Key, u.Value));
    }
}
