namespace DealNexa.Net.Sdk.Service.Abstractions;

/// <summary>
///     Interface representing application settings with validation functionality.
/// </summary>
public interface IAppSettings
{
    /// <summary>
    ///     Validates the current settings.
    /// </summary>
    /// <param name="throwExceptions">
    ///     If true, exceptions are thrown for validation failures; otherwise, validation errors are
    ///     silently handled.
    /// </param>
    /// <returns>True if the settings are valid, otherwise false.</returns>
    bool Validate(bool throwExceptions = false);
}
