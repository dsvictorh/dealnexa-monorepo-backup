using System.Reflection;

namespace DealNexa.Net.Sdk.Service.Abstractions;

public abstract class AppSettingsBase : IAppSettings
{
    public string AppName { get; set; } = string.Empty;
    public string AppService { get; set; } = string.Empty;
    public string AppEnvironment { get; set; } = string.Empty;
    public string ConnectionName { get; set; } = string.Empty;

    public virtual bool Validate(bool throwExceptions = false)
    {
        if (string.IsNullOrEmpty(AppName))
        {
            if (throwExceptions) throw new ArgumentException("AppName is required.");
            return false;
        }

        if (string.IsNullOrEmpty(AppEnvironment))
        {
            if (throwExceptions) throw new ArgumentException("AppEnvironment is required.");
            return false;
        }

        return true;
    }

    /// <summary>
    ///     Generates a dictionary containing all property names and their corresponding values.
    /// </summary>
    /// <returns>A dictionary of property names and their values.</returns>
    public Dictionary<string, object> ToDictionary()
    {
        var propertyDictionary = new Dictionary<string, object>();
        var type = GetType();

        // Get all public instance properties
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var property in properties)
        {
            // Get the property name and value
            var propertyName = property.Name;
            var propertyValue = property.GetValue(this) ?? string.Empty;

            propertyDictionary[propertyName] = propertyValue;
        }

        return propertyDictionary;
    }
}
