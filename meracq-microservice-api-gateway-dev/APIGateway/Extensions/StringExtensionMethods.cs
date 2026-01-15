namespace APIGateway.Extensions
{
    public static class StringExtensionMethods
    {
        public static string SplitPascalCase(this string input)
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

            return result.ToString();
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
