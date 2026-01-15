namespace DealNexa.Net.Sdk.Basics.Constants;

/// <summary>
///     Provides constant string values for standard text encoding type names.
/// </summary>
public static class EncodingTypes
{
    /// <summary>
    ///     UTF-8 encoding name value.
    /// </summary>
    /// <remarks>
    ///     UTF-8 is the most common encoding for web and modern applications.
    ///     It uses 1-4 bytes per character and is backward compatible with ASCII.
    /// </remarks>
    public const string UTF8 = "utf-8";

    /// <summary>
    ///     UTF-16 encoding name value.
    /// </summary>
    /// <remarks>
    ///     UTF-16 uses 2 or 4 bytes per character. Common in Windows and .NET internal string representation.
    /// </remarks>
    public const string UTF16 = "utf-16";

    /// <summary>
    ///     UTF-32 encoding name value.
    /// </summary>
    /// <remarks>
    ///     UTF-32 uses exactly 4 bytes per character, making it easier to index but less space-efficient.
    /// </remarks>
    public const string UTF32 = "utf-32";

    /// <summary>
    ///     Unicode encoding name value (UTF-16 Little Endian).
    /// </summary>
    /// <remarks>
    ///     In .NET, "unicode" typically refers to UTF-16 Little Endian encoding.
    /// </remarks>
    public const string Unicode = "unicode";

    /// <summary>
    ///     ASCII encoding name value.
    /// </summary>
    /// <remarks>
    ///     ASCII uses 1 byte per character and supports only 128 characters (0-127).
    ///     Suitable only for basic English text without special characters.
    /// </remarks>
    public const string ASCII = "ascii";
}
