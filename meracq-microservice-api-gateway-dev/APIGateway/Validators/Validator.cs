namespace ApiGateway.Validators
{
    public abstract class Validator
    {
        protected static bool Validate<T>(T value, Dictionary<string, List<string>> messages, Action<T, Dictionary<string, List<string>>> onValidate)
        {
            onValidate(value, messages);
            return messages.Count == 0;
        }
        protected static bool Check<T>(string key, T value, Dictionary<string, List<string>> errors, string message, Func<T, bool> validation)
        {
            var valid = validation(value);
            if (!valid && !errors.TryAdd(key, [message]))
            {
                errors[key].Add(message);
            }

            return valid;
        }
    }
}
