namespace DealNexa.Net.Sdk.Basics.Constants;

/// <summary>
///     Provides constant string values for standard HTTP Content-Type header values.
/// </summary>
public static class ContentTypes
{
    /// <summary>
    ///     Content-Type for JSON data.
    /// </summary>
    /// <remarks>
    ///     Standard MIME type for JSON (JavaScript Object Notation) content.
    ///     Commonly used in REST APIs and modern web services.
    /// </remarks>
    public const string Json = "application/json";

    /// <summary>
    ///     Content-Type for text-based JSON data.
    /// </summary>
    /// <remarks>
    ///     Alternative MIME type for JSON treated as plain text.
    ///     Less common than application/json but still valid.
    /// </remarks>
    public const string TextJson = "text/json";

    /// <summary>
    ///     Content-Type for XML data (application).
    /// </summary>
    /// <remarks>
    ///     Standard MIME type for XML content in application context.
    ///     Preferred for SOAP services and XML-based APIs.
    /// </remarks>
    public const string ApplicationXml = "application/xml";

    /// <summary>
    ///     Content-Type for XML data (text).
    /// </summary>
    /// <remarks>
    ///     Alternative MIME type for XML treated as plain text.
    ///     Commonly used for human-readable XML documents.
    /// </remarks>
    public const string TextXml = "text/xml";

    /// <summary>
    ///     Content-Type for binary data.
    /// </summary>
    /// <remarks>
    ///     Generic MIME type for arbitrary binary data (octet stream).
    ///     Used for file downloads, binary uploads, or when the specific type is unknown.
    /// </remarks>
    public const string Binary = "application/octet-stream";

    /// <summary>
    ///     Content-Type for ZIP archive files.
    /// </summary>
    /// <remarks>
    ///     Standard MIME type for ZIP compressed archive files.
    ///     Used for compressed file transfers and archive downloads.
    /// </remarks>
    public const string Zip = "application/zip";
}
