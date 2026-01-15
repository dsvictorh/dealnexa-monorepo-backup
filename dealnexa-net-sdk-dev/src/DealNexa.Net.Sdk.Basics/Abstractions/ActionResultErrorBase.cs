namespace DealNexa.Net.Sdk.Basics.Abstractions;

/// <summary>
///     Represents an action's error reporting object.
/// </summary>
public abstract class ActionResultErrorBase
{
    /// <summary>
    ///     Gets the error exception object.
    /// </summary>
    private readonly Exception? _errorExceptionObject;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ActionResultErrorBase" /> class.
    /// </summary>
    /// <param name="errorCode">The error code or number.</param>
    /// <param name="errorMessage">The error message.</param>
    /// <param name="errorException">The error exception (if applicable).</param>
    /// <exception cref="ArgumentNullException">Thrown when errorCode or errorMessage is null.</exception>
    protected ActionResultErrorBase(string errorCode, string errorMessage, Exception? errorException = null)
    {
        ArgumentNullException.ThrowIfNull(errorCode);
        ArgumentNullException.ThrowIfNull(errorMessage);

        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
        _errorExceptionObject = errorException;
        ErrorException = _errorExceptionObject?.Message ?? string.Empty;
    }

    /// <summary>
    ///     Gets the error code (or number).
    /// </summary>
    public string ErrorCode { get; }

    /// <summary>
    ///     Gets the error message.
    /// </summary>
    public string ErrorMessage { get; }

    /// <summary>
    ///     Gets the error exception message.
    /// </summary>
    public string ErrorException { get; }

    /// <summary>
    ///     Returns the exception object if available.
    /// </summary>
    /// <returns>The exception object.</returns>
    public Exception? GetExceptionObject()
    {
        return _errorExceptionObject;
    }

    /// <summary>
    ///     Returns a string that represents the current object.
    /// </summary>
    /// <returns>A string representation of the current object.</returns>
    public override string ToString()
    {
        return $"{nameof(ActionResultErrorBase)} [" +
               $"{nameof(ErrorCode)}: {ErrorCode}, " +
               $"{nameof(ErrorMessage)}: {ErrorMessage}, " +
               $"{nameof(ErrorException)}: {ErrorException}]";
    }
}
