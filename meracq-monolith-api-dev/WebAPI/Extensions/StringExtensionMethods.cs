namespace WebApi.Extensions
{
    public static class StringExtensionMethods
    {
        public static string ResultLabel(this string input, bool toCapital = true)
        {
            if (string.IsNullOrWhiteSpace(input))
            { 
                return input;
            }

            return input.Replace("Result", "").SplitLabel(toCapital);
        }

        public static string SplitLabel(this string input, bool toCapital = false)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            var result = new System.Text.StringBuilder();
            foreach (char c in input)
            {
                if (char.IsUpper(c) && result.Length > 0)
                {
                    result.Append(' ');
                }
                result.Append(c);
            }

            if (toCapital)
            {
                return result.ToString().ToCapital();
            }

            return result.ToString().ToLower();
        }

        public static string ToCapital(this string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            if (input.Length == 1)
            {
                return input.ToUpperInvariant();
            }

            return char.ToUpperInvariant(input[0]) + input[1..].ToLowerInvariant();
        }

        public static string ToCamelCase(this string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            if (input.Length == 1)
            {
                return input.ToLowerInvariant();
            }

            return char.ToLowerInvariant(input[0]) + input[1..];
        }
    }
}
