namespace DealNexa.Net.Sdk.Basics.Sys;

public static class FilePathUtils
{
    /// <summary>
    ///     Validates whether the provided path is valid based on the following checks:
    ///     - Contains no invalid characters.
    ///     - Length of the path does not exceed system-defined maximum (based on OS).
    ///     - Optional check to verify if the path exists on the system.
    /// </summary>
    /// <param name="path">The file or directory path to validate.</param>
    /// <param name="checkIfExists">Set to true to check if the path exists on the file system.</param>
    /// <returns>True if the path is valid, otherwise false.</returns>
    public static bool IsValidPath(string path, bool checkIfExists = false)
    {
        if (string.IsNullOrWhiteSpace(path)) return false;

        // Get invalid characters based on the OS
        var invalidChars = GetInvalidPathCharsForPlatform();
        if (path.IndexOfAny(invalidChars) >= 0) return false;

        // Check path length based on the platform
        var maxPathLength = GetMaxPathLengthForPlatform();
        if (path.Length >= maxPathLength) return false;

        // Optional: Check if the path exists
        if (checkIfExists) return Directory.Exists(path) || File.Exists(path);

        return true;
    }

    /// <summary>
    ///     Makes sure path is not suffixed with <see cref="Path.DirectorySeparatorChar" /> or
    ///     <see cref="Path.AltDirectorySeparatorChar" />.
    /// </summary>
    /// <param name="filePath">The file path to be unsuffixed.</param>
    /// <returns>Unsuffixed path.</returns>
    public static string RemovePathSuffix(string filePath)
    {
        if (string.IsNullOrEmpty(filePath))
        {
            filePath = string.Empty;
        }
        else
        {
            var suffixChar = filePath[filePath.Length - 1];

            while ((suffixChar == Path.DirectorySeparatorChar || suffixChar == Path.AltDirectorySeparatorChar) &&
                   filePath.Length > 0)
            {
                filePath = filePath.Substring(0, filePath.Length - 1);

                if (filePath.Length > 0) suffixChar = filePath[filePath.Length - 1];
            }
        }

        return filePath;
    }

    /// <summary>
    ///     Gets the extension from the specified file path.
    /// </summary>
    /// <param name="filePath">The file path from which the extension is to be obtained.</param>
    /// <returns>File extension.</returns>
    public static string GetExtension(string filePath)
    {
        return Path.GetExtension(RemovePathSuffix(filePath));
    }

    /// <summary>
    ///     Gets the file name without extension from the specified file path.
    /// </summary>
    /// <param name="filePath">The file path from which the file name is to be obtained.</param>
    /// <returns>File name without the extension if the file path has it; otherwise empty string.</returns>
    public static string GetFileNameWithoutExtension(string filePath)
    {
        return Path.GetFileNameWithoutExtension(RemovePathSuffix(filePath));
    }

    /// <summary>
    ///     Gets the invalid path characters for the current platform.
    /// </summary>
    /// <returns>An array of invalid path characters.</returns>
    private static char[] GetInvalidPathCharsForPlatform()
    {
        if (IsWindows())
            return Path.GetInvalidPathChars();
        // On Unix-like systems (Linux, macOS), there are fewer invalid characters
        // Only '/' and null characters are invalid in Unix-like systems
        return new[] { '\0', '/' };
    }

    /// <summary>
    ///     Returns the maximum valid path length based on the platform.
    /// </summary>
    /// <returns>The maximum path length allowed by the platform.</returns>
    private static int GetMaxPathLengthForPlatform()
    {
        if (IsWindows())
            // Typical max path length for Windows
            return 260;
        // On Linux/macOS, the typical maximum path length is 4096 characters
        return 4096;
    }

    /// <summary>
    ///     Determines if the current platform is Windows.
    /// </summary>
    /// <returns>True if the platform is Windows, otherwise false.</returns>
    private static bool IsWindows()
    {
        return Environment.OSVersion.Platform == PlatformID.Win32NT ||
               Environment.OSVersion.Platform == PlatformID.Win32Windows;
    }
}
