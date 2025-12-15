using Microsoft.Extensions.Logging;

namespace DealNexa.Net.Sdk.Topic.Client
{
    internal static class TopicClientLogger
    {
        private static readonly Dictionary<LogLevel, ConsoleColor> _logColors = new Dictionary<LogLevel, ConsoleColor> {
            [LogLevel.Information] = ConsoleColor.Green,
            [LogLevel.Warning] = ConsoleColor.Yellow,
            [LogLevel.Error] = ConsoleColor.DarkMagenta,
            [LogLevel.Critical] = ConsoleColor.DarkRed,
        };

        internal static void Log(string message, ILogger? logger, LogLevel logLevel = LogLevel.Debug)
        { 
            if (logger?.IsEnabled(logLevel) ?? false)
            { 
                logger.Log(logLevel, "{message}", message);
            }

            if (!TopicClientLogger._logColors.TryGetValue(logLevel, out ConsoleColor color))
            { 
                color = Console.ForegroundColor;
            }

            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}
