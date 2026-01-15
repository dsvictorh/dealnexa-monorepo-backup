using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace DealNexa.Net.Sdk.Basics.Extensions;

/// <summary>
///     Provides extension methods for enumeration utilities.
/// </summary>
public static class EnumerationExtensions
{
    /// <summary>
    ///     Retrieves the description of the enumeration value from the <see cref="DescriptionAttribute" />,
    ///     or the enumeration name if no description is available.
    /// </summary>
    /// <param name="enumeration">The <see cref="Enum" /> value to get the description from.</param>
    /// <returns>
    ///     The description of the enumeration if specified; otherwise, the string representation of the enumeration.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="enumeration" /> is null.</exception>
    public static string GetDescription(this Enum enumeration)
    {
        ArgumentNullException.ThrowIfNull(enumeration);

        var name = enumeration.ToString();
        var description = enumeration.GetType().GetField(name)?.GetDescription();
        return !string.IsNullOrWhiteSpace(description) ? description : name;
    }

    /// <summary>
    ///     Gets the enumeration constant for the specified value, if defined, or a default value.
    /// </summary>
    /// <typeparam name="T">The type of enumeration.</typeparam>
    /// <param name="value">The value to convert to an enumeration constant.</param>
    /// <param name="defaultValue">The value to return if the enumeration value is not found.</param>
    /// <returns>The enumeration value if found; otherwise, the default value.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value" /> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <typeparamref name="T" /> is not an enum.</exception>
    /// <remarks>
    ///     If a default value is not defined, the first enumeration value will be used.
    /// </remarks>
    public static T GetEnumValueOrDefault<T>(this object value, object? defaultValue = null) where T : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(value);
        return (T)value.GetEnumValueOrDefault(typeof(T), defaultValue)!;
    }

    /// <summary>
    ///     Gets the enumeration constant for the specified value, if defined, or a default value.
    /// </summary>
    /// <param name="value">The value to convert to an enumeration constant.</param>
    /// <param name="type">The <see cref="Type" /> of the enumeration.</param>
    /// <param name="defaultValue">The value to return if the enumeration value is not found.</param>
    /// <returns>The enumeration value if found; otherwise, the default value.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="type" /> or <paramref name="value" /> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="type" /> is not an enum.</exception>
    /// <remarks>
    ///     If a default value is not defined, the first enumeration value will be used.
    /// </remarks>
    public static object? GetEnumValueOrDefault(this object value, Type type, object? defaultValue = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(type);

        if (!type.IsEnum) throw new ArgumentException("Type must be an enum.", nameof(type));

        if (Enum.IsDefined(type, value)) return value;

        return defaultValue ?? Enum.GetValues(type).GetValue(0);
    }

    /// <summary>
    ///     Compares the string representation of the enum description to the specified value.
    /// </summary>
    /// <param name="enumerator">The enumeration value to compare.</param>
    /// <param name="enumeratorDescription">The string to compare to the enum description.</param>
    /// <returns><c>true</c> if the enum description matches the specified string; otherwise, <c>false</c>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when any parameter is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="enumeratorDescription" /> is empty or whitespace.</exception>
    public static bool EnumDescriptionEqualsTo(this Enum enumerator, string enumeratorDescription)
    {
        ArgumentNullException.ThrowIfNull(enumerator);
        ArgumentException.ThrowIfNullOrWhiteSpace(enumeratorDescription);

        return string.Equals(enumerator.GetDescription(), enumeratorDescription,
            StringComparison.InvariantCultureIgnoreCase);
    }

    /// <summary>
    ///     Gets the enumeration of the specified <typeparamref name="T" /> whose description matches the specified string.
    /// </summary>
    /// <typeparam name="T">The type of enumeration.</typeparam>
    /// <param name="description">The description to be used for lookup of the enumeration.</param>
    /// <param name="ignoreCase"><c>true</c> to ignore case during the comparison; otherwise, <c>false</c>.</param>
    /// <returns>An enumeration of the specified <typeparamref name="T" /> if a match is found; otherwise, <c>null</c>.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="description" /> is null, empty, or whitespace.</exception>
    public static T? ParseEnumFromDescription<T>(this string description, bool ignoreCase = false)
        where T : struct, Enum
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);

        var comparisonType = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

        foreach (var value in Enum.GetValues<T>())
            if (string.Equals(description, value.GetDescription(), comparisonType))
                return value;

        return null;
    }

    /// <summary>
    ///     Gets the enumeration value with the specified name.
    /// </summary>
    /// <typeparam name="T">The type of enumeration.</typeparam>
    /// <param name="name">The name to search for.</param>
    /// <param name="ignoreCase"><c>true</c> to ignore case during the comparison; otherwise, <c>false</c>.</param>
    /// <returns>
    ///     The enumeration constant associated with the specified <paramref name="name" />, or <c>null</c>
    ///     if no matching enumerated value was found.
    /// </returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="name" /> is null, empty, or whitespace.</exception>
    public static T? ParseEnumFromName<T>(this string name, bool ignoreCase = false) where T : struct, Enum
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (Enum.TryParse<T>(name, ignoreCase, out var result)) return result;

        return null;
    }

    /// <summary>
    ///     Retrieves a formatted name of the enumeration value for visual display.
    /// </summary>
    /// <param name="enumeration">The <see cref="Enum" /> value to format.</param>
    /// <returns>A formatted enumeration name for visual display.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="enumeration" /> is null.</exception>
    public static string GetFormattedName(this Enum enumeration)
    {
        ArgumentNullException.ThrowIfNull(enumeration);

        var image = new StringBuilder();
        var name = enumeration.ToString();

        if (string.IsNullOrEmpty(name)) return string.Empty;

        var chars = name.AsSpan();

        for (var i = 0; i < chars.Length; i++)
        {
            var letter = chars[i];

            // Create word spaces at every capital letter
            if (char.IsUpper(letter) && image.Length > 0)
            {
                // Check for all caps sequence (e.g., ID)
                if (char.IsUpper(chars[i - 1]))
                {
                    // Look ahead for proper breaking point
                    if (i + 1 < chars.Length && char.IsLower(chars[i + 1])) image.Append(' ');
                }
                else
                {
                    image.Append(' ');
                }
            }

            image.Append(letter);
        }

        return image.ToString();
    }

    /// <summary>
    ///     Retrieves a custom attribute from the specified enumeration value.
    /// </summary>
    /// <typeparam name="TAttribute">The type of attribute to retrieve.</typeparam>
    /// <param name="value">The enumeration value to get the attribute from.</param>
    /// <returns>The attribute if found; otherwise, <c>null</c>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value" /> is null.</exception>
    public static TAttribute? GetAttribute<TAttribute>(this Enum value)
        where TAttribute : Attribute
    {
        ArgumentNullException.ThrowIfNull(value);

        var enumType = value.GetType();
        var name = Enum.GetName(enumType, value);

        if (name is null) return null;

        var fieldInfo = enumType.GetField(name);
        return fieldInfo?.GetCustomAttribute<TAttribute>(false);
    }

    /// <summary>
    ///     Retrieves the description from a field, using the <see cref="DescriptionAttribute" /> if present.
    /// </summary>
    /// <param name="value">The field information to retrieve the description from.</param>
    /// <returns>The description or an empty string if no description is present.</returns>
    private static string GetDescription(this FieldInfo? value)
    {
        if (value is not null && value.TryGetAttribute(out DescriptionAttribute? descriptionAttribute))
            return descriptionAttribute?.Description ?? string.Empty;

        return string.Empty;
    }

    /// <summary>
    ///     Returns all values from an enumeration.
    /// </summary>
    /// <typeparam name="T">The type of enumeration.</typeparam>
    /// <returns>An enumerable collection of all enumeration values.</returns>
    public static IEnumerable<T> GetValues<T>() where T : struct, Enum
    {
        return Enum.GetValues<T>();
    }

    /// <summary>
    ///     Retrieves the descriptions of all values in an enumeration.
    /// </summary>
    /// <param name="enumerableType">The type of the enumeration.</param>
    /// <returns>A collection of descriptions for all enumeration values.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="enumerableType" /> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="enumerableType" /> is not an enum.</exception>
    public static IEnumerable<string> GetDescriptions(Type enumerableType)
    {
        ArgumentNullException.ThrowIfNull(enumerableType);

        if (!enumerableType.IsEnum) throw new ArgumentException("Type must be an enum.", nameof(enumerableType));

        return Enum.GetValues(enumerableType)
            .Cast<Enum>()
            .Select(value => value.GetDescription());
    }

    /// <summary>
    ///     Converts the specified enum to its byte representation.
    /// </summary>
    /// <param name="enum">The enum to convert.</param>
    /// <param name="formatProvider">The format provider (optional).</param>
    /// <returns>The byte value of the enum.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="enum" /> is null.</exception>
    /// <exception cref="InvalidCastException">Thrown when the underlying type of the enum is not byte.</exception>
    public static byte ToByte(this Enum @enum, IFormatProvider? formatProvider = null)
    {
        return (byte)ConvertEnum(@enum, typeof(byte), formatProvider);
    }

    /// <summary>
    ///     Converts the specified enum to its short representation.
    /// </summary>
    /// <param name="enum">The enum to convert.</param>
    /// <param name="formatProvider">The format provider (optional).</param>
    /// <returns>The short value of the enum.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="enum" /> is null.</exception>
    /// <exception cref="InvalidCastException">Thrown when the underlying type of the enum is not short.</exception>
    public static short ToShort(this Enum @enum, IFormatProvider? formatProvider = null)
    {
        return (short)ConvertEnum(@enum, typeof(short), formatProvider);
    }

    /// <summary>
    ///     Converts the specified enum to its int representation.
    /// </summary>
    /// <param name="enum">The enum to convert.</param>
    /// <param name="formatProvider">The format provider (optional).</param>
    /// <returns>The int value of the enum.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="enum" /> is null.</exception>
    /// <exception cref="InvalidCastException">Thrown when the underlying type of the enum is not int.</exception>
    public static int ToInt(this Enum @enum, IFormatProvider? formatProvider = null)
    {
        return (int)ConvertEnum(@enum, typeof(int), formatProvider);
    }

    /// <summary>
    ///     Converts the specified enum to its long representation.
    /// </summary>
    /// <param name="enum">The enum to convert.</param>
    /// <param name="formatProvider">The format provider (optional).</param>
    /// <returns>The long value of the enum.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="enum" /> is null.</exception>
    /// <exception cref="InvalidCastException">Thrown when the underlying type of the enum is not long.</exception>
    public static long ToLong(this Enum @enum, IFormatProvider? formatProvider = null)
    {
        return (long)ConvertEnum(@enum, typeof(long), formatProvider);
    }

    /// <summary>
    ///     Converts an enum to a specific numeric type.
    /// </summary>
    /// <param name="enum">The enum to convert.</param>
    /// <param name="targetType">The target numeric type.</param>
    /// <param name="formatProvider">The format provider (optional).</param>
    /// <returns>The numeric value of the enum.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="enum" /> or <paramref name="targetType" /> is null.</exception>
    /// <exception cref="InvalidCastException">Thrown when the underlying type of the enum does not match the target type.</exception>
    private static object ConvertEnum(Enum @enum, Type targetType, IFormatProvider? formatProvider)
    {
        ArgumentNullException.ThrowIfNull(@enum);
        ArgumentNullException.ThrowIfNull(targetType);

        var underlyingType = Enum.GetUnderlyingType(@enum.GetType());

        if (underlyingType != targetType)
            throw new InvalidCastException(
                $"The underlying type of {@enum.GetType().Name} is {underlyingType.Name}, not {targetType.Name}.");

        return Convert.ChangeType(@enum, targetType, formatProvider ?? CultureInfo.InvariantCulture);
    }
}
