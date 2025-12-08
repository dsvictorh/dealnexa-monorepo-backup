namespace WebAPI.Validators
{
    public abstract class Validator
    {
        protected static bool Validate<T>(T value, List<string> messages, Action<T, List<string>> onValidate)
        {
            onValidate(value, messages);
            return !messages.Any();
        }
        protected static void Check<T>(T value, List<string> errors, string message, Func<T, bool> validation)
        {
            if (!validation(value))
            {
                errors.Add(message);
            }
        }
    }
}
