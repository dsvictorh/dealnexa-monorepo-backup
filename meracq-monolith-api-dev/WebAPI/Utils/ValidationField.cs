using WebApi.Extensions;

namespace WebApi.Utils
{
    public static class ValidationField
    {
        public static (string key, string label) Set(string property, string[]? removeFromLabel = null, bool toCapital = true)
        {
            var label = property;
            foreach (var remove in removeFromLabel ?? [])
            { 
                label = label.Replace(remove, "");        
            }

            return (property.ToCamelCase(), label.SplitLabel(toCapital));
        }
    }
}
