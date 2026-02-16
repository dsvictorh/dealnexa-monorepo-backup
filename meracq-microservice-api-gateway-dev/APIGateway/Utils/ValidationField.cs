using ApiGateway.Extensions;

namespace ApiGateway.Utils
{
    public static class ValidationField
    {
        public static (string key, string label) Set(string property)
        {
            return (property.ToCamelCase(), property.SplitPascalCase());
        }
    }
}
