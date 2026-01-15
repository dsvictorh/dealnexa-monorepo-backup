namespace DealNexa.Net.Sdk.Basics.Constants.Defaults;

/// <summary>
///     Provides constant string values for standard date and time format patterns.
/// </summary>
/// <remarks>
///     Contains predefined format strings compatible with DateTime formatting in .NET.
///     These formats follow ISO 8601 standards where applicable for consistency and internationalization.
/// </remarks>
public static class FormatsDefaults
{
    /// <summary>
    ///     Default short date format pattern.
    /// </summary>
    /// <remarks>
    ///     Format: "yyyy-MM-dd" (e.g., 2025-12-06).
    ///     Follows ISO 8601 standard for date representation.
    ///     Suitable for display, logging, and data storage.
    /// </remarks>
    public const string DefaultShortDateFormat = "yyyy-MM-dd";

    /// <summary>
    ///     Default short time format pattern with AM/PM indicator (12-hour clock).
    /// </summary>
    /// <remarks>
    ///     Format: "hh:mm tt" (e.g., 03:45 PM).
    ///     Uses 12-hour clock with AM/PM designator.
    ///     Suitable for user-friendly time display in locales preferring 12-hour format.
    /// </remarks>
    public const string DefaultShortTimeFormat = "hh:mm tt";

    /// <summary>
    ///     Default short time format pattern (24-hour clock).
    /// </summary>
    /// <remarks>
    ///     Format: "HH:mm" (e.g., 15:45).
    ///     Uses 24-hour clock notation.
    ///     Preferred for international applications and when precision without ambiguity is required.
    /// </remarks>
    public const string DefaultShortTimeFormat24 = "HH:mm";

    /// <summary>
    ///     Default date and time format pattern (24-hour clock with seconds).
    /// </summary>
    /// <remarks>
    ///     Format: "yyyy-MM-dd HH:mm:ss" (e.g., 2025-12-06 15:45:30).
    ///     Combines ISO 8601 date with 24-hour time including seconds.
    ///     Ideal for logging, database storage, and technical timestamps.
    /// </remarks>
    public const string DefaultDateAndTimeFormat24 = "yyyy-MM-dd HH:mm:ss";

    /// <summary>
    ///     Default date and time format pattern (12-hour clock with AM/PM indicator and seconds).
    /// </summary>
    /// <remarks>
    ///     Format: "yyyy-MM-dd hh:mm:ss tt" (e.g., 2025-12-06 03:45:30 PM).
    ///     Combines ISO 8601 date with 12-hour time format including seconds.
    ///     Suitable for user-facing displays in contexts preferring 12-hour notation.
    /// </remarks>
    public const string DefaultDateAndTimeFormat = "yyyy-MM-dd hh:mm:ss tt";

    /// <summary>
    ///     Default timestamp format pattern optimized for filenames.
    /// </summary>
    /// <remarks>
    ///     Format: "yyyyMMdd_HHmmss" (e.g., 20251206_154530).
    ///     Compact format without special characters that may cause filesystem issues.
    ///     Ensures chronological sorting when used in filenames.
    ///     Suitable for log files, backups, and timestamped document generation.
    /// </remarks>
    public const string DefaultTimestampFormatForFilename = "yyyyMMdd_HHmmss";
}
