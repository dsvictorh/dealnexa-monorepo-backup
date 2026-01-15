using System;

namespace DealNexa.Net.Sdk.Logging.Serilog.Sensitive;

/// <summary>
///     Attribute used to mark properties as sensitive so they will be redacted during structured logging.
///     When a property is decorated with this attribute, its value will be replaced with redaction text
///     when the containing object is destructured by Serilog.
///     This is processed by <see cref="MaskingDestructuringPolicy" /> during log event creation.
/// </summary>
/// <remarks>
///     Use this attribute on properties containing sensitive information such as passwords, API keys,
///     personal identifiable information (PII), credit card numbers, or any other confidential data
///     that should not appear in log files.
/// </remarks>
/// <example>
///     <code>
///     public class UserCredentials
///     {
///         public string Username { get; set; }
///         
///         [Sensitive]
///         public string Password { get; set; }
///         
///         [Sensitive]
///         public string ApiKey { get; set; }
///     }
///     </code>
/// </example>
[AttributeUsage(AttributeTargets.Property)]
public sealed class SensitiveAttribute : Attribute
{
}
