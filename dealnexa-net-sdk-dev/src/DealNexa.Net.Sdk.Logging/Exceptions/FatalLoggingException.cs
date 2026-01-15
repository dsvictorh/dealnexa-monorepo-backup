namespace DealNexa.Net.Sdk.Logging.Exceptions;

/// <summary>
///     Represents a fatal logging configuration exception.
/// </summary>
[Serializable]
public sealed class FatalLoggingException : Exception
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="FatalLoggingException" /> class.
    /// </summary>
    public FatalLoggingException()
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="FatalLoggingException" /> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public FatalLoggingException(string message) : base(message)
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="FatalLoggingException" /> class with a specified error message and a
    ///     reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">
    ///     The exception that is the cause of the current exception, or a null reference if no inner
    ///     exception is specified.
    /// </param>
    public FatalLoggingException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
