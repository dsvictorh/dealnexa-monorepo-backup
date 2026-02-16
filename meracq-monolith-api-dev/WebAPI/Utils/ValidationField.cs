using BusinessLayer.Extensions;

namespace WebApi.Utils
{
    public static class ValidationField
    {
        public static (string key, string label) Set(string property)
        {
            return (property.ToCamelCase(), property.SplitPascalCase());
        }
    }
}
