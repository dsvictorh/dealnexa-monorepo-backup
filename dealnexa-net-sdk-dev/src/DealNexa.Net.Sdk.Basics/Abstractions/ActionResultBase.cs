namespace DealNexa.Net.Sdk.Basics.Abstractions;

/// <summary>
///     Represents the result of an action with success status and error tracking.
/// </summary>
public class ActionResultBase
{
    /// <summary>
    ///     Gets or initializes a value indicating whether the action succeeded.
    /// </summary>
    public bool Succeeded { get; init; }

    /// <summary>
    ///     Gets the list of errors. Initialized to an empty list.
    /// </summary>
    public IReadOnlyList<ActionResultErrorBase> Errors { get; init; } = [];

    /// <summary>
    ///     Determines if there are any errors reported in this action result.
    /// </summary>
    public bool HasErrors => Errors.Count > 0;

    /// <summary>
    ///     Creates a successful action result.
    /// </summary>
    /// <returns>An <see cref="ActionResultBase" /> with <see cref="Succeeded" /> set to true.</returns>
    public static ActionResultBase Success()
    {
        return new ActionResultBase { Succeeded = true };
    }

    /// <summary>
    ///     Creates a failed action result with the specified errors.
    /// </summary>
    /// <param name="errors">The errors that occurred.</param>
    /// <returns>An <see cref="ActionResultBase" /> with <see cref="Succeeded" /> set to false.</returns>
    public static ActionResultBase Failure(params ActionResultErrorBase[] errors)
    {
        return new ActionResultBase { Succeeded = false, Errors = errors };
    }
}
