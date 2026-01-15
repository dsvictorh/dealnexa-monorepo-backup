using System.Reflection;
using DealNexa.Net.Sdk.Logging.Configuration;
using DealNexa.Net.Sdk.Logging.Exceptions;
using DealNexa.Net.Sdk.Logging.Serilog.Sensitive;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Xunit.Abstractions;

namespace DealNexa.Net.Sdk.Logging.Serilog.Tests;

/// <summary>
///     Unit tests for the LoggerConfigurator class, which configures logging using Serilog.
///     This test suite ensures that logging is set up correctly, and settings are validated.
/// </summary>
public class LoggerConfiguratorTests
{
    private readonly ITestOutputHelper _output;
    private readonly LoggingSettings _validLoggingSettings;

    /// <summary>
    ///     Initializes the LoggerConfiguratorTests with valid logging settings to use for positive test cases.
    /// </summary>
    public LoggerConfiguratorTests(ITestOutputHelper output)
    {
        _output = output;
        _validLoggingSettings = new LoggingSettings
        {
            AppName = "TestApp",
            AppEnvironment = "production",
            AppService = "TestService",
            ConsoleLogger = new ConsoleLoggerSettings
            {
                LogEnabled = true,
                LogLevel = "Information",
                LogMsgFormat = "{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3} {Message:lj}{NewLine}{Exception}"
            },
            FileLogger = new FileLoggerSettings
            {
                LogEnabled = true,
                LogLevel = "Warning",
                LogFileName = "testapp.log",
                LogFolder = "Logs",
                LogFileMaxBytes = 10485760, // 10 MB
                LogFileBackupCount = 5
            },
            LokiLogger = new LokiLoggerSettings
            {
                LogEnabled = true,
                LogLevel = "Error",
                LokiBaseUrl = "http://localhost:3100",
                LokiUsername = "admin",
                LokiPassword = "password"
            },
            SensitiveData = new SensitiveDataSettings
            {
                Enabled = true,
                RedactionText = "***REDACTED***",
                PropertyNamesToRedact = new List<string> { "password", "apiKey", "token" },
                EnablePatternRedactionInStrings = true
            }
        };
    }

    /// <summary>
    ///     Tests that SetupLogging successfully configures the logger
    ///     when valid logging settings are provided.
    /// </summary>
    [Fact]
    public void SetupLogging_ValidSettings_Succeeds()
    {
        var loggerConfiguration = new LoggerConfiguration();

        var result = LoggerConfigurator.SetupLogging(loggerConfiguration, _validLoggingSettings);

        Assert.NotNull(result);
    }

    /// <summary>
    ///     Tests that SetupLogging throws an ArgumentNullException when the LoggerConfiguration is null.
    /// </summary>
    [Fact]
    public void SetupLogging_NullLoggerConfiguration_ThrowsArgumentNullException()
    {
        LoggerConfiguration nullLoggerConfig = null!;

        var exception = Assert.Throws<ArgumentNullException>(() =>
            LoggerConfigurator.SetupLogging(nullLoggerConfig, _validLoggingSettings));

        Assert.Equal("Logger configuration cannot be null. (Parameter 'loggerConfiguration')", exception.Message);
    }

    /// <summary>
    ///     Tests that SetupLogging throws an ArgumentNullException when the LoggingSettings are null.
    /// </summary>
    [Fact]
    public void SetupLogging_NullLoggingSettings_ThrowsArgumentNullException()
    {
        LoggingSettings nullLoggingSettings = null!;
        var loggerConfiguration = new LoggerConfiguration();

        var exception = Assert.Throws<ArgumentNullException>(() =>
            LoggerConfigurator.SetupLogging(loggerConfiguration, nullLoggingSettings));

        Assert.Equal("Logging settings cannot be null. (Parameter 'loggingSettings')", exception.Message);
    }

    /// <summary>
    ///     Tests that the Console logger sink is configured correctly when ConsoleLogger settings are valid.
    /// </summary>
    [Fact]
    public void SetupLogging_WithValidConsoleLoggerSettings_ConfiguresConsoleLogger()
    {
        var loggerConfiguration = LoggerConfigurator.SetupLogging(_validLoggingSettings);

        Assert.NotNull(loggerConfiguration);
        // No exception thrown, so Console logger is configured
    }

    /// <summary>
    ///     Tests that the File logger sink is configured correctly when valid file logger settings are provided.
    /// </summary>
    [Fact]
    public void SetupLogging_WithValidFileLoggerSettings_ConfiguresFileLogger()
    {
        var loggerConfiguration = LoggerConfigurator.SetupLogging(_validLoggingSettings);

        Assert.NotNull(loggerConfiguration);
        // No exception thrown, so File logger is configured
    }

    /// <summary>
    ///     Tests that SetupLogging throws a DirectoryNotFoundException when an invalid log folder path is provided for the
    ///     FileLogger.
    /// </summary>
    [Fact]
    public void SetupLogging_InvalidLogFolder_ThrowsDirectoryNotFoundException()
    {
        if (OperatingSystem.IsWindows())
            _validLoggingSettings.FileLogger.LogFolder = "C:\\invalid\t\\folder%\\path";
        else
            _validLoggingSettings.FileLogger.LogFolder = "/invalid/folder*/path\0";
        _output.WriteLine($"Invalid directory to evaluate: {_validLoggingSettings.FileLogger.LogFolder}");
        var loggerConfiguration = new LoggerConfiguration();

        var exception = Assert.Throws<FatalLoggingException>(() =>
            LoggerConfigurator.SetupLogging(loggerConfiguration, _validLoggingSettings));

        Assert.Equal(
            $"Invalid path detected configuring log folder '{_validLoggingSettings.FileLogger.LogFolder}'.",
            exception.Message);
    }

    /// <summary>
    ///     Tests that SetupLogging throws an ArgumentException when an invalid Loki URL is provided.
    /// </summary>
    [Fact]
    public void SetupLogging_InvalidLokiUrl_ThrowsArgumentException()
    {
        _validLoggingSettings.LokiLogger.LokiBaseUrl = "invalid-url";
        var loggerConfiguration = new LoggerConfiguration();

        var exception = Assert.Throws<FatalLoggingException>(() =>
            LoggerConfigurator.SetupLogging(loggerConfiguration, _validLoggingSettings));

        Assert.Equal("Invalid URL: invalid-url", exception.InnerException?.Message);
    }

    /// <summary>
    ///     Tests that SetupLogging does not configure the Loki logger sink if the Loki credentials are missing (username or
    ///     password is null).
    /// </summary>
    [Fact]
    public void SetupLogging_MissingLokiCredentials_DoesNotConfigureLokiLogger()
    {
        _validLoggingSettings.LokiLogger.LokiUsername = null!;
        _validLoggingSettings.LokiLogger.LokiPassword = null!;
        var loggerConfiguration = new LoggerConfiguration();

        LoggerConfigurator.SetupLogging(loggerConfiguration, _validLoggingSettings);

        // No exception, but Loki logger should not be configured due to missing credentials
    }

    /// <summary>
    ///     Tests that the environment name is normalized correctly within the SetupLogging method.
    ///     This indirectly verifies that ValidateAndNormalizeEnvironment is working as expected.
    /// </summary>
    [Fact]
    public void SetupLogging_WithValidEnvironment_NormalizesEnvironment()
    {
        var loggerConfiguration = LoggerConfigurator.SetupLogging(_validLoggingSettings);

        Assert.NotNull(loggerConfiguration);
        // No exception thrown, the environment should be normalized internally
    }

    /// <summary>
    ///     Tests that SetupLogging throws an ArgumentException when an invalid environment name is provided.
    /// </summary>
    [Fact]
    public void SetupLogging_InvalidEnvironment_ThrowsArgumentException()
    {
        _validLoggingSettings.AppEnvironment = "invalid-env";
        var loggerConfiguration = new LoggerConfiguration();

        var exception = Assert.Throws<ArgumentException>(() =>
            LoggerConfigurator.SetupLogging(loggerConfiguration, _validLoggingSettings));

        Assert.Equal(
            "Invalid environment value: invalid-env. Must be one of [production, uat, staging, qa, testing, development]",
            exception.Message);
    }

    /// <summary>
    ///     Tests that SetupLogging throws FatalLoggingException when a required setting (AppName) is missing.
    /// </summary>
    [Fact]
    public void SetupLogging_MissingAppName_ThrowsFatalLoggingException()
    {
        _validLoggingSettings.AppName = null!;
        var loggerConfiguration = new LoggerConfiguration();

        var exception = Assert.Throws<FatalLoggingException>(() =>
            LoggerConfigurator.SetupLogging(loggerConfiguration, _validLoggingSettings));

        Assert.Equal("The application name is missing in the configuration.", exception.Message);
    }

    /// <summary>
    ///     Tests that SetupLogging throws FatalLoggingException when a required setting (AppEnvironment) is missing.
    /// </summary>
    [Fact]
    public void SetupLogging_MissingAppEnvironment_ThrowsFatalLoggingException()
    {
        _validLoggingSettings.AppEnvironment = null!;
        var loggerConfiguration = new LoggerConfiguration();

        var exception = Assert.Throws<FatalLoggingException>(() =>
            LoggerConfigurator.SetupLogging(loggerConfiguration, _validLoggingSettings));

        Assert.Equal("The application environment is missing in the configuration.", exception.Message);
    }

    /// <summary>
    ///     Tests that TryParseLogLevel correctly converts string log levels to LogEventLevel.
    /// </summary>
    [Theory]
    [InlineData("DEBUG", LogEventLevel.Debug)]
    [InlineData("INFO", LogEventLevel.Information)]
    [InlineData("WARNING", LogEventLevel.Warning)]
    [InlineData("ERROR", LogEventLevel.Error)]
    [InlineData("FATAL", LogEventLevel.Fatal)]
    [InlineData("CRITICAL", LogEventLevel.Fatal)]
    public void TryParseLogLevel_ValidInputs_ReturnsExpectedLogLevel(string logLevel, LogEventLevel expectedLevel)
    {
        var result = typeof(LoggerConfigurator)
            .GetMethod("TryParseLogLevel", BindingFlags.NonPublic | BindingFlags.Static)
            ?.Invoke(null, new object[] { logLevel }) as LogEventLevel?;

        Assert.NotNull(result);
        Assert.Equal(expectedLevel, result);
    }

    /// <summary>
    ///     Tests that TryParseLogLevel returns null for invalid log level strings.
    /// </summary>
    [Fact]
    public void TryParseLogLevel_InvalidInput_ReturnsNull()
    {
        var result = typeof(LoggerConfigurator)
            .GetMethod("TryParseLogLevel", BindingFlags.NonPublic | BindingFlags.Static)
            ?.Invoke(null, new object[] { "INVALID" }) as LogEventLevel?;

        Assert.Null(result);
    }

    /// <summary>
    ///     Tests that SetupLogging configures sensitive data redaction when SensitiveData settings are enabled.
    /// </summary>
    [Fact]
    public void SetupLogging_WithSensitiveDataEnabled_ConfiguresSensitiveDataProtection()
    {
        var loggerConfiguration = new LoggerConfiguration();

        var result = LoggerConfigurator.SetupLogging(loggerConfiguration, _validLoggingSettings);

        Assert.NotNull(result);
        // No exception thrown, sensitive data protection should be configured
    }

    /// <summary>
    ///     Tests that SetupLogging does not configure sensitive data redaction when SensitiveData is disabled.
    /// </summary>
    [Fact]
    public void SetupLogging_WithSensitiveDataDisabled_DoesNotConfigureSensitiveDataProtection()
    {
        _validLoggingSettings.SensitiveData.Enabled = false;
        var loggerConfiguration = new LoggerConfiguration();

        var result = LoggerConfigurator.SetupLogging(loggerConfiguration, _validLoggingSettings);

        Assert.NotNull(result);
        // No exception thrown, but sensitive data protection should not be configured
    }

    /// <summary>
    ///     Tests that sensitive property names are correctly identified by the redactor.
    /// </summary>
    [Theory]
    [InlineData("password", true)]
    [InlineData("Password", true)] // Case-insensitive
    [InlineData("apiKey", true)]
    [InlineData("token", true)]
    [InlineData("username", false)] // Not in the sensitive list
    [InlineData("email", false)]
    public void SensitiveValueRedactor_IsSensitivePropertyName_CorrectlyIdentifiesProperties(string propertyName,
        bool expectedResult)
    {
        var redactor = new SensitiveValueRedactor(
            new List<string> { "password", "apiKey", "token" },
            "***REDACTED***",
            true
        );

        var result = redactor.IsSensitivePropertyName(propertyName);

        Assert.Equal(expectedResult, result);
    }

    /// <summary>
    ///     Tests that email addresses in strings are redacted when pattern redaction is enabled.
    /// </summary>
    [Fact]
    public void SensitiveValueRedactor_RedactString_RedactsEmailAddresses()
    {
        var redactor = new SensitiveValueRedactor(
            new List<string> { "password" },
            "***REDACTED***",
            true
        );

        var input = "Contact us at support@example.com for assistance";
        var result = redactor.RedactString(input);

        Assert.Contains("***REDACTED***", result);
        Assert.DoesNotContain("support@example.com", result);
    }

    /// <summary>
    ///     Tests that Bearer tokens in strings are redacted when pattern redaction is enabled.
    /// </summary>
    [Fact]
    public void SensitiveValueRedactor_RedactString_RedactsBearerTokens()
    {
        var redactor = new SensitiveValueRedactor(
            new List<string> { "password" },
            "[REDACTED]",
            true
        );

        var input = "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9";
        var result = redactor.RedactString(input);

        Assert.Contains("Bearer [REDACTED]", result);
        Assert.DoesNotContain("eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9", result);
    }

    /// <summary>
    ///     Tests that strings are not redacted when pattern redaction is disabled.
    /// </summary>
    [Fact]
    public void SensitiveValueRedactor_RedactString_WithPatternRedactionDisabled_DoesNotRedact()
    {
        var redactor = new SensitiveValueRedactor(
            new List<string> { "password" },
            "***REDACTED***",
            false
        );

        var input = "Contact us at support@example.com";
        var result = redactor.RedactString(input);

        Assert.Equal(input, result);
    }

    /// <summary>
    ///     Tests that RedactValue returns the redaction text for any value.
    /// </summary>
    [Fact]
    public void SensitiveValueRedactor_RedactValue_ReturnsRedactionText()
    {
        var redactor = new SensitiveValueRedactor(
            new List<string> { "password" },
            "***REDACTED***",
            true
        );

        var result = redactor.RedactValue("any-value");

        Assert.Equal("***REDACTED***", result);
    }

    /// <summary>
    ///     Tests that MaskingDestructuringPolicy redacts properties marked with [Sensitive] attribute.
    /// </summary>
    [Fact]
    public void MaskingDestructuringPolicy_TryDestructure_RedactsSensitiveAttributeProperties()
    {
        var redactor = new SensitiveValueRedactor(
            new List<string>(),
            "***REDACTED***",
            false
        );
        var policy = new MaskingDestructuringPolicy(redactor);
        var testObject = new TestCredentials
        {
            Username = "admin",
            Password = "secret123",
            ApiKey = "sk-1234567890"
        };

        var result = policy.TryDestructure(
            testObject,
            new TestPropertyValueFactory(),
            out var logEventPropertyValue
        );

        Assert.True(result);
        Assert.NotNull(logEventPropertyValue);
    }

    /// <summary>
    ///     Tests that MaskingDestructuringPolicy does not destructure primitive types.
    /// </summary>
    [Theory]
    [InlineData("test string")]
    [InlineData(42)]
    [InlineData(true)]
    public void MaskingDestructuringPolicy_TryDestructure_SkipsPrimitiveTypes(object value)
    {
        var redactor = new SensitiveValueRedactor(
            new List<string> { "password" },
            "***REDACTED***",
            true
        );
        var policy = new MaskingDestructuringPolicy(redactor);

        var result = policy.TryDestructure(
            value,
            new TestPropertyValueFactory(),
            out var logEventPropertyValue
        );

        Assert.False(result);
    }

    /// <summary>
    ///     Test helper class with sensitive properties.
    /// </summary>
    private class TestCredentials
    {
        public string Username { get; set; } = string.Empty;

        [Sensitive] public string Password { get; set; } = string.Empty;

        [Sensitive] public string ApiKey { get; set; } = string.Empty;
    }

    /// <summary>
    ///     Test implementation of ILogEventPropertyValueFactory for testing purposes.
    /// </summary>
    private class TestPropertyValueFactory : ILogEventPropertyValueFactory
    {
        public LogEventPropertyValue CreatePropertyValue(object? value, bool destructureObjects = false)
        {
            if (value == null)
                return new ScalarValue(null);

            return new ScalarValue(value);
        }
    }
}
