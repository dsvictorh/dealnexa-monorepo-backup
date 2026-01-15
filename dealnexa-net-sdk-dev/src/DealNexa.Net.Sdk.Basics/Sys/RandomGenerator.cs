using System.Security.Cryptography;

namespace DealNexa.Net.Sdk.Basics.Sys;

/// <summary>
///     Provides cryptographically secure random number and string generation utilities.
/// </summary>
/// <remarks>
///     This class uses <see cref="RandomNumberGenerator" /> for cryptographically secure random values,
///     making it suitable for security-sensitive operations like token generation, passwords, and codes.
/// </remarks>
public static class RandomGenerator
{
    private const string AlphanumericChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
    private const string NumericChars = "0123456789";
    private const string AlphabeticChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
    private const string UppercaseChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string LowercaseChars = "abcdefghijklmnopqrstuvwxyz";

    /// <summary>
    ///     Generates a new random numeric code within the specified range.
    /// </summary>
    /// <param name="fromNumber">The inclusive lower bound of the random number.</param>
    /// <param name="toNumber">The inclusive upper bound of the random number.</param>
    /// <param name="outputStringFormat">The format string for the output (Example: "D5" -> 5 digits). Defaults to "D".</param>
    /// <returns>A formatted string representing the random numeric code.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown when <paramref name="fromNumber" /> is greater than <paramref name="toNumber" />.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    ///     Thrown when <paramref name="outputStringFormat" /> is <see langword="null" />.
    /// </exception>
    public static string GenerateRandomNumericCode(int fromNumber, int toNumber, string outputStringFormat = "D")
    {
        ArgumentNullException.ThrowIfNull(outputStringFormat);

        if (fromNumber > toNumber)
            throw new ArgumentOutOfRangeException(nameof(fromNumber),
                $"fromNumber ({fromNumber}) must be less than or equal to toNumber ({toNumber}).");

        var randomNumber = GetSecureRandomInt32(fromNumber, toNumber);
        return randomNumber.ToString(outputStringFormat);
    }

    /// <summary>
    ///     Generates a cryptographically secure random integer within the specified range.
    /// </summary>
    /// <param name="minValue">The inclusive lower bound of the random number.</param>
    /// <param name="maxValue">The inclusive upper bound of the random number.</param>
    /// <returns>A random integer between <paramref name="minValue" /> and <paramref name="maxValue" /> (inclusive).</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown when <paramref name="minValue" /> is greater than <paramref name="maxValue" />.
    /// </exception>
    public static int GetSecureRandomInt32(int minValue, int maxValue)
    {
        if (minValue > maxValue)
            throw new ArgumentOutOfRangeException(nameof(minValue),
                $"minValue ({minValue}) must be less than or equal to maxValue ({maxValue}).");

        if (minValue == maxValue) return minValue;

        // Use modern RandomNumberGenerator.GetInt32 (available in .NET 6+)
        // This is cryptographically secure and handles the range correctly
        return RandomNumberGenerator.GetInt32(minValue, maxValue + 1);
    }

    /// <summary>
    ///     Generates a cryptographically secure random alphanumeric string of the specified length.
    /// </summary>
    /// <param name="length">The length of the string to generate.</param>
    /// <returns>A random alphanumeric string containing uppercase, lowercase, and numeric characters.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown when <paramref name="length" /> is less than or equal to zero.
    /// </exception>
    public static string GenerateRandomAlphanumericString(int length)
    {
        if (length <= 0) throw new ArgumentOutOfRangeException(nameof(length), "Length must be greater than zero.");

        return GenerateRandomString(length, AlphanumericChars);
    }

    /// <summary>
    ///     Generates a cryptographically secure random numeric string of the specified length.
    /// </summary>
    /// <param name="length">The length of the string to generate.</param>
    /// <returns>A random string containing only numeric characters (0-9).</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown when <paramref name="length" /> is less than or equal to zero.
    /// </exception>
    public static string GenerateRandomNumericString(int length)
    {
        if (length <= 0) throw new ArgumentOutOfRangeException(nameof(length), "Length must be greater than zero.");

        return GenerateRandomString(length, NumericChars);
    }

    /// <summary>
    ///     Generates a cryptographically secure random alphabetic string of the specified length.
    /// </summary>
    /// <param name="length">The length of the string to generate.</param>
    /// <returns>A random string containing only alphabetic characters (uppercase and lowercase).</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown when <paramref name="length" /> is less than or equal to zero.
    /// </exception>
    public static string GenerateRandomAlphabeticString(int length)
    {
        if (length <= 0) throw new ArgumentOutOfRangeException(nameof(length), "Length must be greater than zero.");

        return GenerateRandomString(length, AlphabeticChars);
    }

    /// <summary>
    ///     Generates a cryptographically secure random string of the specified length using a custom character set.
    /// </summary>
    /// <param name="length">The length of the string to generate.</param>
    /// <param name="allowedCharacters">The set of characters to use for generation.</param>
    /// <returns>A random string composed of characters from <paramref name="allowedCharacters" />.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown when <paramref name="length" /> is less than or equal to zero.
    /// </exception>
    /// <exception cref="ArgumentException">
    ///     Thrown when <paramref name="allowedCharacters" /> is <see langword="null" />, empty, or whitespace.
    /// </exception>
    public static string GenerateRandomString(int length, string allowedCharacters)
    {
        if (length <= 0) throw new ArgumentOutOfRangeException(nameof(length), "Length must be greater than zero.");

        ArgumentException.ThrowIfNullOrWhiteSpace(allowedCharacters);

        Span<char> result = stackalloc char[length];
        var charSetLength = allowedCharacters.Length;

        for (var i = 0; i < length; i++)
        {
            var randomIndex = RandomNumberGenerator.GetInt32(0, charSetLength);
            result[i] = allowedCharacters[randomIndex];
        }

        return new string(result);
    }

    /// <summary>
    ///     Generates a cryptographically secure random GUID.
    /// </summary>
    /// <returns>A new random <see cref="Guid" />.</returns>
    /// <remarks>
    ///     This method uses <see cref="Guid.NewGuid" />, which provides cryptographically strong random values.
    /// </remarks>
    public static Guid GenerateRandomGuid()
    {
        return Guid.NewGuid();
    }

    /// <summary>
    ///     Generates a cryptographically secure random byte array of the specified size.
    /// </summary>
    /// <param name="size">The number of bytes to generate.</param>
    /// <returns>A byte array filled with cryptographically secure random values.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown when <paramref name="size" /> is less than or equal to zero.
    /// </exception>
    public static byte[] GenerateRandomBytes(int size)
    {
        if (size <= 0) throw new ArgumentOutOfRangeException(nameof(size), "Size must be greater than zero.");

        return RandomNumberGenerator.GetBytes(size);
    }

    /// <summary>
    ///     Generates a cryptographically secure random boolean value.
    /// </summary>
    /// <returns><see langword="true" /> or <see langword="false" /> with equal probability.</returns>
    public static bool GenerateRandomBoolean()
    {
        return RandomNumberGenerator.GetInt32(0, 2) == 1;
    }

    /// <summary>
    ///     Generates a cryptographically secure random double value between 0.0 (inclusive) and 1.0 (exclusive).
    /// </summary>
    /// <returns>A random double value in the range [0.0, 1.0).</returns>
    public static double GenerateRandomDouble()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(sizeof(ulong));
        var randomULong = BitConverter.ToUInt64(randomBytes, 0);
        return (randomULong >> 11) * (1.0 / (1UL << 53));
    }

    /// <summary>
    ///     Generates a cryptographically secure random double value within the specified range.
    /// </summary>
    /// <param name="minValue">The inclusive lower bound of the random number.</param>
    /// <param name="maxValue">The exclusive upper bound of the random number.</param>
    /// <returns>A random double value in the range [<paramref name="minValue" />, <paramref name="maxValue" />).</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown when <paramref name="minValue" /> is greater than or equal to <paramref name="maxValue" />.
    /// </exception>
    public static double GenerateRandomDouble(double minValue, double maxValue)
    {
        if (minValue >= maxValue)
            throw new ArgumentOutOfRangeException(nameof(minValue),
                $"minValue ({minValue}) must be less than maxValue ({maxValue}).");

        var randomValue = GenerateRandomDouble();
        return minValue + randomValue * (maxValue - minValue);
    }

    /// <summary>
    ///     Generates a cryptographically secure random hexadecimal string of the specified length.
    /// </summary>
    /// <param name="length">The length of the hexadecimal string to generate (must be even).</param>
    /// <returns>A random hexadecimal string in lowercase.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown when <paramref name="length" /> is less than or equal to zero or is not an even number.
    /// </exception>
    public static string GenerateRandomHexString(int length)
    {
        if (length <= 0 || length % 2 != 0)
            throw new ArgumentOutOfRangeException(nameof(length),
                "Length must be a positive even number.");

        var bytes = RandomNumberGenerator.GetBytes(length / 2);
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    /// <summary>
    ///     Shuffles an array in place using the Fisher-Yates algorithm with cryptographically secure random values.
    /// </summary>
    /// <typeparam name="T">The type of elements in the array.</typeparam>
    /// <param name="array">The array to shuffle.</param>
    /// <exception cref="ArgumentNullException">
    ///     Thrown when <paramref name="array" /> is <see langword="null" />.
    /// </exception>
    public static void Shuffle<T>(T[] array)
    {
        ArgumentNullException.ThrowIfNull(array);

        var n = array.Length;
        for (var i = n - 1; i > 0; i--)
        {
            var j = RandomNumberGenerator.GetInt32(0, i + 1);
            (array[i], array[j]) = (array[j], array[i]);
        }
    }

    /// <summary>
    ///     Shuffles a list in place using the Fisher-Yates algorithm with cryptographically secure random values.
    /// </summary>
    /// <typeparam name="T">The type of elements in the list.</typeparam>
    /// <param name="list">The list to shuffle.</param>
    /// <exception cref="ArgumentNullException">
    ///     Thrown when <paramref name="list" /> is <see langword="null" />.
    /// </exception>
    public static void Shuffle<T>(IList<T> list)
    {
        ArgumentNullException.ThrowIfNull(list);

        var n = list.Count;
        for (var i = n - 1; i > 0; i--)
        {
            var j = RandomNumberGenerator.GetInt32(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
