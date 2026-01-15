namespace DealNexa.Net.Sdk.Logging.Configuration;

/// <summary>
///     Configuration settings for redacting sensitive data from log events.
///     Controls property name-based and pattern-based redaction to protect confidential information in logs.
/// </summary>
public sealed class SensitiveDataSettings
{
    /// <summary>
    ///     Gets or sets a value indicating whether sensitive data redaction is enabled.
    ///     When true, sensitive properties and patterns are automatically redacted in log output.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets the text used to replace sensitive values during redaction.
    ///     Default value is "***REDACTED***".
    /// </summary>
    public string RedactionText { get; set; } = "***REDACTED***";

    /// <summary>
    ///     Gets or sets the list of property names that should always be redacted (case-insensitive).
    ///     Applies to structured log properties such as {Password}, {Token}, and {ApiKey}.
    ///     Default list includes common sensitive property names like passwords, tokens, credit cards, and session
    ///     identifiers.
    /// </summary>
    public List<string> PropertyNamesToRedact { get; set; } = new()
    {
        "authorization", "apiKey", "secret", "clientSecret",
        "creditcard", "creditcardnumber", "cardnumber", "pan",
        "cvv", "cvc",
        "headers", "requestheaders", "responseheaders",
        "iban", "swift",
        "password", "pwd", "pass",
        "sessionid", "cookie", "cookies", "set-cookie",
        "ssn", "sin",
        "token", "access_token", "refresh_token"
    };

    /// <summary>
    ///     Gets or sets a value indicating whether pattern-based redaction is enabled for string values.
    ///     When true, common sensitive patterns (email addresses, Bearer tokens) are detected and redacted within string
    ///     content.
    ///     This provides additional protection but is not a substitute for explicit property name redaction.
    /// </summary>
    public bool EnablePatternRedactionInStrings { get; set; } = true;
}
