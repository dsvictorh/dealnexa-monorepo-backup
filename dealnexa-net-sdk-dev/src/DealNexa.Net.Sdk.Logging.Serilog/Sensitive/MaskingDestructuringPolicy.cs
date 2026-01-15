using System;
using System.Reflection;
using Serilog.Core;
using Serilog.Events;

namespace DealNexa.Net.Sdk.Logging.Serilog.Sensitive;

/// <summary>
///     Serilog destructuring policy that ensures sensitive properties are redacted when objects are destructured.
///     Properties marked with <see cref="SensitiveAttribute" /> or matching sensitive property name patterns
///     are replaced with redaction text during structured logging (e.g., {@User}).
/// </summary>
public sealed class MaskingDestructuringPolicy : IDestructuringPolicy
{
    private readonly SensitiveValueRedactor _redactor;

    /// <summary>
    ///     Initializes a new instance of the <see cref="MaskingDestructuringPolicy" /> class.
    /// </summary>
    /// <param name="redactor">The redactor used to determine which properties are sensitive and what redaction text to use.</param>
    public MaskingDestructuringPolicy(SensitiveValueRedactor redactor)
    {
        _redactor = redactor;
    }

    /// <summary>
    ///     Attempts to destructure an object, redacting any sensitive properties.
    ///     Skips primitive types and common scalars to allow Serilog to handle them normally.
    /// </summary>
    /// <param name="value">The object to destructure.</param>
    /// <param name="propertyValueFactory">Factory for creating property values.</param>
    /// <param name="result">
    ///     The resulting <see cref="LogEventPropertyValue" /> with sensitive properties redacted,
    ///     or null if this policy does not handle the object type.
    /// </param>
    /// <returns>
    ///     True if this policy successfully destructured the object; false to allow Serilog's default destructuring.
    /// </returns>
    public bool TryDestructure(
        object value,
        ILogEventPropertyValueFactory propertyValueFactory,
        out LogEventPropertyValue result)
    {
        result = null!;

        var type = value.GetType();

        // Skip common scalars so Serilog handles them normally.
        if (type.IsPrimitive || value is string || value is DateTime || value is Guid || value is decimal)
            return false;

        var props = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
        if (props.Length == 0)
            return false;

        var logProps = new LogEventProperty[props.Length];

        for (var i = 0; i < props.Length; i++)
        {
            var p = props[i];

            object? propValue = null;
            try
            {
                propValue = p.GetValue(value);
            }
            catch
            {
                /* never fail logging */
            }

            var isSensitive =
                _redactor.IsSensitivePropertyName(p.Name) ||
                p.GetCustomAttribute<SensitiveAttribute>() != null;

            var propLev = isSensitive
                ? new ScalarValue(_redactor.RedactionText)
                : propertyValueFactory.CreatePropertyValue(propValue, true);

            logProps[i] = new LogEventProperty(p.Name, propLev);
        }

        result = new StructureValue(logProps, type.Name);
        return true;
    }
}
