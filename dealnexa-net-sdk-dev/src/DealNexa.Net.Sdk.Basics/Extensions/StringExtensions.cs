using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace DealNexa.Net.Sdk.Basics.Extensions;

public static class StringExtensions
{
    /// <summary>
    ///     Removes all special characters, including accents, from the given string.
    /// </summary>
    /// <param name="input">The input string to clean.</param>
    /// <returns>A string without special characters and accents.</returns>
    public static string RemoveSpecialCharacters(this string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        // Normalize the string to decompose accented characters into their base forms
        var normalizedString = input.Normalize(NormalizationForm.FormD);

        // Remove accents
        var stringBuilder = new StringBuilder();
        foreach (var c in normalizedString)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark) stringBuilder.Append(c);
        }

        var withoutAccents = stringBuilder.ToString().Normalize(NormalizationForm.FormC);

        // Remove special characters using a regular expression
        var result = Regex.Replace(withoutAccents, @"[^a-zA-Z0-9\s]", string.Empty);

        // Optionally trim leading/trailing spaces
        return result.Trim();
    }

    /// <summary>
    ///     Returns the first <paramref name="charsCount" /> characters of the input string.
    /// </summary>
    /// <param name="input">The input string.</param>
    /// <param name="charsCount">The number of characters to return.</param>
    /// <returns>The first <paramref name="charsCount" /> characters of the input string.</returns>
    public static string GetFirstCharacters(this string input, int charsCount)
    {
        return input.Length <= charsCount ? input : input.Substring(0, charsCount);
    }

    /// <summary>
    ///     Converts a boolean value to "Yes" or "No".
    /// </summary>
    /// <param name="value">The boolean value to convert.</param>
    /// <returns>"Yes" if the value is <c>true</c>; otherwise, "No".</returns>
    public static string ToYesNo(this bool value)
    {
        return value ? "Yes" : "No";
    }
}
