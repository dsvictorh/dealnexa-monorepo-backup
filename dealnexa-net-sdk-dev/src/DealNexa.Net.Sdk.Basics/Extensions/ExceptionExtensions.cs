using System.Diagnostics.CodeAnalysis;
using System.Runtime.ExceptionServices;
using System.Text;

namespace DealNexa.Net.Sdk.Basics.Extensions;

/// <summary>
///     Provides extension methods for exception handling and analysis.
/// </summary>
public static class ExceptionExtensions
{
    /// <summary>
    ///     Indicates whether a specified exception object is of type <typeparamref name="TException" />
    ///     or inherits from it.
    /// </summary>
    /// <param name="exception">The exception object to test.</param>
    /// <typeparam name="TException">The exception type to evaluate.</typeparam>
    /// <returns>
    ///     <see langword="true" /> if the exception is of the requested type or inherits from it; otherwise,
    ///     <see langword="false" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="exception" /> is <see langword="null" />.</exception>
    public static bool IsExceptionTypeOf<TException>(this Exception exception) where TException : Exception
    {
        ArgumentNullException.ThrowIfNull(exception);
        return exception is TException;
    }

    /// <summary>
    ///     Gets the innermost exception from a nested exception chain.
    /// </summary>
    /// <param name="exception">The exception to analyze.</param>
    /// <returns>The innermost exception, or the original exception if no inner exceptions exist.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="exception" /> is <see langword="null" />.</exception>
    public static Exception GetInnermostException(this Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        var current = exception;
        while (current.InnerException is not null) current = current.InnerException;

        return current;
    }

    /// <summary>
    ///     Gets all exceptions in the exception chain, from outermost to innermost.
    /// </summary>
    /// <param name="exception">The exception to analyze.</param>
    /// <returns>An enumerable collection of exceptions in the chain.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="exception" /> is <see langword="null" />.</exception>
    public static IEnumerable<Exception> GetExceptionChain(this Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        var current = exception;
        while (current is not null)
        {
            yield return current;
            current = current.InnerException;
        }
    }

    /// <summary>
    ///     Gets all error messages from the exception chain, concatenated with a specified separator.
    /// </summary>
    /// <param name="exception">The exception to analyze.</param>
    /// <param name="separator">The separator to use between messages. Defaults to " --> ".</param>
    /// <returns>A string containing all messages from the exception chain.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="exception" /> is <see langword="null" />.</exception>
    public static string GetFullMessage(this Exception exception, string separator = " --> ")
    {
        ArgumentNullException.ThrowIfNull(exception);
        ArgumentNullException.ThrowIfNull(separator);

        var messages = exception.GetExceptionChain()
            .Select(ex => ex.Message)
            .Where(msg => !string.IsNullOrWhiteSpace(msg));

        return string.Join(separator, messages);
    }

    /// <summary>
    ///     Gets detailed information about the exception including type, message, and stack trace for all exceptions in the
    ///     chain.
    /// </summary>
    /// <param name="exception">The exception to analyze.</param>
    /// <returns>A formatted string with detailed exception information.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="exception" /> is <see langword="null" />.</exception>
    public static string GetDetailedMessage(this Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        var builder = new StringBuilder();
        var exceptionChain = exception.GetExceptionChain().ToList();

        for (var i = 0; i < exceptionChain.Count; i++)
        {
            var ex = exceptionChain[i];

            if (i > 0)
            {
                builder.AppendLine();
                builder.AppendLine("--- Inner Exception ---");
            }

            builder.AppendLine($"Type: {ex.GetType().FullName}");
            builder.AppendLine($"Message: {ex.Message}");

            if (!string.IsNullOrWhiteSpace(ex.StackTrace))
            {
                builder.AppendLine("Stack Trace:");
                builder.AppendLine(ex.StackTrace);
            }

            // Handle AggregateException specially
            if (ex is AggregateException aggregateEx && aggregateEx.InnerExceptions.Count > 0)
            {
                builder.AppendLine($"Aggregate Exception with {aggregateEx.InnerExceptions.Count} inner exception(s):");
                for (var j = 0; j < aggregateEx.InnerExceptions.Count; j++)
                    builder.AppendLine(
                        $"  [{j + 1}] {aggregateEx.InnerExceptions[j].GetType().Name}: {aggregateEx.InnerExceptions[j].Message}");
            }
        }

        return builder.ToString();
    }

    /// <summary>
    ///     Determines whether the exception or any exception in its chain is of the specified type.
    /// </summary>
    /// <typeparam name="TException">The exception type to search for.</typeparam>
    /// <param name="exception">The exception to analyze.</param>
    /// <returns>
    ///     <see langword="true" /> if any exception in the chain is of type <typeparamref name="TException" />; otherwise,
    ///     <see langword="false" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="exception" /> is <see langword="null" />.</exception>
    public static bool ContainsException<TException>(this Exception exception) where TException : Exception
    {
        ArgumentNullException.ThrowIfNull(exception);
        return exception.GetExceptionChain().Any(ex => ex is TException);
    }

    /// <summary>
    ///     Tries to find an exception of the specified type in the exception chain.
    /// </summary>
    /// <typeparam name="TException">The exception type to search for.</typeparam>
    /// <param name="exception">The exception to analyze.</param>
    /// <param name="foundException">
    ///     When this method returns, contains the found exception if successful; otherwise,
    ///     <see langword="null" />.
    /// </param>
    /// <returns>
    ///     <see langword="true" /> if an exception of type <typeparamref name="TException" /> was found; otherwise,
    ///     <see langword="false" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="exception" /> is <see langword="null" />.</exception>
    public static bool TryFindException<TException>(this Exception exception,
        [NotNullWhen(true)] out TException? foundException)
        where TException : Exception
    {
        ArgumentNullException.ThrowIfNull(exception);

        foundException = exception.GetExceptionChain().OfType<TException>().FirstOrDefault();
        return foundException is not null;
    }

    /// <summary>
    ///     Flattens an <see cref="AggregateException" /> and returns all inner exceptions.
    /// </summary>
    /// <param name="exception">The aggregate exception to flatten.</param>
    /// <returns>An enumerable collection of all inner exceptions.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="exception" /> is <see langword="null" />.</exception>
    public static IEnumerable<Exception> FlattenAggregateException(this AggregateException exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        foreach (var innerException in exception.InnerExceptions)
            if (innerException is AggregateException innerAggregate)
                foreach (var flattenedException in innerAggregate.FlattenAggregateException())
                    yield return flattenedException;
            else
                yield return innerException;
    }

    /// <summary>
    ///     Rethrows an exception while preserving its original stack trace.
    /// </summary>
    /// <param name="exception">The exception to rethrow.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="exception" /> is <see langword="null" />.</exception>
    /// <remarks>
    ///     This method uses <see cref="ExceptionDispatchInfo" /> to preserve the original stack trace,
    ///     which is useful when catching and rethrowing exceptions in a way that maintains debugging information.
    /// </remarks>
    [DoesNotReturn]
    public static void Rethrow(this Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);
        ExceptionDispatchInfo.Capture(exception).Throw();
    }

    /// <summary>
    ///     Creates a dictionary containing all exception data properties.
    /// </summary>
    /// <param name="exception">The exception to extract data from.</param>
    /// <returns>A dictionary containing all data key-value pairs from the exception.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="exception" /> is <see langword="null" />.</exception>
    public static Dictionary<object, object?> GetExceptionData(this Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        var data = new Dictionary<object, object?>();

        foreach (var key in exception.Data.Keys)
            if (key is not null)
                data[key] = exception.Data[key];

        return data;
    }

    /// <summary>
    ///     Determines whether the exception is considered a fatal exception that should not be caught.
    /// </summary>
    /// <param name="exception">The exception to evaluate.</param>
    /// <returns>
    ///     <see langword="true" /> if the exception is fatal (e.g., <see cref="OutOfMemoryException" />,
    ///     <see cref="StackOverflowException" />);
    ///     otherwise, <see langword="false" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="exception" /> is <see langword="null" />.</exception>
    /// <remarks>
    ///     Fatal exceptions typically indicate unrecoverable errors and should generally not be caught.
    ///     This includes: <see cref="OutOfMemoryException" />, <see cref="StackOverflowException" />,
    ///     <see cref="AccessViolationException" />, and <see cref="AppDomainUnloadedException" />.
    /// </remarks>
    public static bool IsFatalException(this Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        return exception is OutOfMemoryException
            or StackOverflowException
            or AccessViolationException
            or AppDomainUnloadedException;
    }
}
