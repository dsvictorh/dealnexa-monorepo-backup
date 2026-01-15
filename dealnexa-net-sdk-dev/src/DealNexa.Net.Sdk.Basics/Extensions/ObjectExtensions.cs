using System.Reflection;

namespace DealNexa.Net.Sdk.Basics.Extensions;

/// <summary>
///     Provides extension methods for object and reflection utilities.
/// </summary>
public static class ObjectExtensions
{
    /// <summary>
    ///     Determines whether a specified object implements <typeparamref name="TInterface" />.
    /// </summary>
    /// <param name="classObject">The object to test.</param>
    /// <typeparam name="TInterface">The interface type to check.</typeparam>
    /// <returns><c>true</c> if the object implements the specified interface; otherwise, <c>false</c>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="classObject" /> is null.</exception>
    public static bool ImplementsInterface<TInterface>(this object classObject) where TInterface : class
    {
        ArgumentNullException.ThrowIfNull(classObject);
        return classObject is TInterface;
    }

    /// <summary>
    ///     Determines whether a specified object has the given attribute type.
    /// </summary>
    /// <param name="classObject">The object to test.</param>
    /// <typeparam name="TAttributeType">The attribute type to check.</typeparam>
    /// <returns><c>true</c> if the object has the specified attribute; otherwise, <c>false</c>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="classObject" /> is null.</exception>
    public static bool HasAttribute<TAttributeType>(this object classObject)
        where TAttributeType : Attribute
    {
        ArgumentNullException.ThrowIfNull(classObject);
        return classObject.GetType().IsDefined(typeof(TAttributeType), true);
    }

    /// <summary>
    ///     Determines whether a specified object's property value equals the given value.
    /// </summary>
    /// <param name="classObject">The object to test.</param>
    /// <param name="propertyName">The name of the property to evaluate.</param>
    /// <param name="propertyValue">The value to compare against.</param>
    /// <returns><c>true</c> if the property value equals the specified value; otherwise, <c>false</c>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when any parameter is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="propertyName" /> is empty or whitespace.</exception>
    public static bool IsPropertyEqualsTo(this object classObject, string propertyName, object propertyValue)
    {
        ArgumentNullException.ThrowIfNull(classObject);
        ArgumentException.ThrowIfNullOrWhiteSpace(propertyName);
        ArgumentNullException.ThrowIfNull(propertyValue);

        var type = classObject.GetType();
        if (!type.IsClass) return false;

        var property = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
        if (property is null || !property.CanRead) return false;

        // Type compatibility check
        if (!property.PropertyType.IsAssignableFrom(propertyValue.GetType())) return false;

        var targetPropertyValue = property.GetValue(classObject);
        return Equals(targetPropertyValue, propertyValue);
    }

    /// <summary>
    ///     Attempts to get the specified <paramref name="attribute" /> from a <see cref="MemberInfo" /> object.
    /// </summary>
    /// <param name="member">The <see cref="MemberInfo" /> object to search.</param>
    /// <param name="attribute">The <see cref="Attribute" /> that was found, if any.</param>
    /// <returns><c>true</c> if <paramref name="attribute" /> was found; otherwise <c>false</c>.</returns>
    /// <typeparam name="TMemberInfo"><see cref="MemberInfo" /> or derived type.</typeparam>
    /// <typeparam name="TAttribute">The type of <see cref="Attribute" /> to retrieve.</typeparam>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="member" /> is null.</exception>
    /// <remarks>
    ///     If multiple attributes of the same type exist, only the first one is returned.
    /// </remarks>
    public static bool TryGetAttribute<TMemberInfo, TAttribute>(this TMemberInfo member, out TAttribute? attribute)
        where TMemberInfo : MemberInfo
        where TAttribute : Attribute
    {
        ArgumentNullException.ThrowIfNull(member);

        attribute = member.GetCustomAttribute<TAttribute>(true);
        return attribute is not null;
    }

    /// <summary>
    ///     Attempts to get all instances of the specified <paramref name="attributes" /> from a <see cref="MemberInfo" />
    ///     object.
    /// </summary>
    /// <param name="member">The <see cref="MemberInfo" /> object to search.</param>
    /// <param name="attributes">The array of <see cref="Attribute" /> objects that were found, if any.</param>
    /// <returns><c>true</c> if any <paramref name="attributes" /> were found; otherwise <c>false</c>.</returns>
    /// <typeparam name="TMemberInfo"><see cref="MemberInfo" /> or derived type.</typeparam>
    /// <typeparam name="TAttribute">The type of <see cref="Attribute" /> to retrieve.</typeparam>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="member" /> is null.</exception>
    public static bool TryGetAttributes<TMemberInfo, TAttribute>(this TMemberInfo member,
        out TAttribute[]? attributes)
        where TMemberInfo : MemberInfo
        where TAttribute : Attribute
    {
        ArgumentNullException.ThrowIfNull(member);

        var customAttributes = member.GetCustomAttributes<TAttribute>(true).ToArray();

        if (customAttributes.Length > 0)
        {
            attributes = customAttributes;
            return true;
        }

        attributes = null;
        return false;
    }

    /// <summary>
    ///     Attempts to get the specified <paramref name="attribute" /> from a <see cref="MemberInfo" /> object.
    /// </summary>
    /// <param name="member">The <see cref="MemberInfo" /> object to search.</param>
    /// <param name="attributeType">The actual type of the <see cref="Attribute" /> to look for.</param>
    /// <param name="attribute">The <see cref="Attribute" /> that was found, if any.</param>
    /// <returns><c>true</c> if <paramref name="attribute" /> was found; otherwise <c>false</c>.</returns>
    /// <typeparam name="TMemberInfo"><see cref="MemberInfo" /> or derived type.</typeparam>
    /// <exception cref="ArgumentNullException">Thrown when any parameter is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="attributeType" /> is not an Attribute type.</exception>
    /// <remarks>
    ///     If multiple attributes of the same type exist, only the first one is returned.
    /// </remarks>
    public static bool TryGetAttribute<TMemberInfo>(this TMemberInfo member, Type attributeType,
        out Attribute? attribute)
        where TMemberInfo : MemberInfo
    {
        ArgumentNullException.ThrowIfNull(member);
        ArgumentNullException.ThrowIfNull(attributeType);

        if (!typeof(Attribute).IsAssignableFrom(attributeType))
            throw new ArgumentException($"Type '{attributeType.Name}' must be assignable to Attribute.",
                nameof(attributeType));

        attribute = member.GetCustomAttribute(attributeType, true);
        return attribute is not null;
    }

    /// <summary>
    ///     Attempts to get all instances of the specified <paramref name="attributes" /> from a <see cref="MemberInfo" />
    ///     object.
    /// </summary>
    /// <param name="member">The <see cref="MemberInfo" /> object to search.</param>
    /// <param name="attributeType">The actual type of the <see cref="Attribute" /> objects to look for.</param>
    /// <param name="attributes">The array of <see cref="Attribute" /> objects that were found, if any.</param>
    /// <returns><c>true</c> if any <paramref name="attributes" /> were found; otherwise <c>false</c>.</returns>
    /// <typeparam name="TMemberInfo"><see cref="MemberInfo" /> or derived type.</typeparam>
    /// <exception cref="ArgumentNullException">Thrown when any parameter is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="attributeType" /> is not an Attribute type.</exception>
    public static bool TryGetAttributes<TMemberInfo>(this TMemberInfo member, Type attributeType,
        out Attribute[]? attributes)
        where TMemberInfo : MemberInfo
    {
        ArgumentNullException.ThrowIfNull(member);
        ArgumentNullException.ThrowIfNull(attributeType);

        if (!typeof(Attribute).IsAssignableFrom(attributeType))
            throw new ArgumentException($"Type '{attributeType.Name}' must be assignable to Attribute.",
                nameof(attributeType));

        var customAttributes = member.GetCustomAttributes(attributeType, true)
            .Cast<Attribute>()
            .ToArray();

        if (customAttributes.Length > 0)
        {
            attributes = customAttributes;
            return true;
        }

        attributes = null;
        return false;
    }
}
