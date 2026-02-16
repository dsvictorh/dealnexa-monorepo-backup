using BusinessLayer.Extensions;

namespace BusinessLayer.Utils
{
    public static class ValidationField
    {
        public static (string key, string label) Set(string property, string? removeFromLabel = null)
        {
            var label = property.SplitPascalCase();

            if (!string.IsNullOrWhiteSpace(removeFromLabel))
            { 
                label = label.Replace(removeFromLabel, "", StringComparison.OrdinalIgnoreCase).Trim();
            }

            return (property.ToCamelCase(), $"{label[0]}{label[1..].ToLower()}");
        }
    }
}
