using BusinessLayer.Extensions;

namespace BusinessLayer.Utils
{
    public static class Validation
    {
        public static (string key, string label) Set(string property)
        {
            return (property.ToCamelCase(), property.SplitPascalCase());
        }
    }
}
