# DealNexa.Net.Sdk.Logging.Serilog

Serilog implementation for structured logging with support for console, file, and Grafana Loki outputs.

## Overview

`DealNexa.Net.Sdk.Logging.Serilog` provides a complete Serilog-based logging implementation that uses the configuration models from `DealNexa.Net.Sdk.Logging`. This package simplifies the setup of structured logging with multiple output targets including console with themes, file with rolling capabilities, and Grafana Loki for centralized log aggregation.

## Features

- **Multiple Output Targets**: Console, file, and Grafana Loki sinks
- **Console Themes**: Support for Literate, Code, and Grayscale themes
- **File Rolling**: Automatic log file rotation based on size with configurable retention
- **Grafana Loki Integration**: Built-in support for centralized logging with automatic labeling
- **Sensitive Data Redaction**: Automatic protection of passwords, API keys, tokens, and confidential information
- **Pattern-Based Security**: Detection and redaction of sensitive patterns in log messages (emails, Bearer tokens)
- **Attribute-Based Redaction**: Use `[Sensitive]` attribute to mark properties for automatic redaction
- **Environment Normalization**: Automatic environment name validation and normalization
- **Flexible Log Levels**: Independent log level configuration per sink
- **Host Detection**: Automatic hostname and IP address detection for Loki labels
- **Credential Support**: Basic authentication support for Loki endpoints
- **Multi-Tenant Support**: Tenant identification for multi-tenant Loki setups
- **Path Validation**: Cross-platform file path validation for log directories

## Installation

```bash
dotnet add package DealNexa.Net.Sdk.Logging.Serilog
```

## Dependencies

- **Serilog**: Core logging framework
- **Serilog.Expressions**: Expression-based formatting
- **Serilog.Extensions.Logging**: Microsoft.Extensions.Logging integration
- **Serilog.Settings.Configuration**: Configuration binding support
- **Serilog.Sinks.Console**: Console output sink
- **Serilog.Sinks.File**: File output sink
- **Serilog.Sinks.Grafana.Loki**: Grafana Loki integration
- **DealNexa.Net.Sdk.Basics**: Path validation utilities
- **DealNexa.Net.Sdk.Logging**: Configuration models

## Configuration

### appsettings.json

```json
{
  "Logging": {
    "AppName": "MyApplication",
    "AppEnvironment": "Production",
    "AppService": "MyService",
    "ConsoleLogger": {
      "LogEnabled": true,
      "LogLevel": "Information",
      "LogMsgFormat": "{@t:yyyy-MM-dd HH:mm:ss.fff} [{@l:u4}] [{SourceContext}] {@m:lj}\n{@x}",
      "Theme": "Literate"
    },
    "FileLogger": {
      "LogEnabled": true,
      "LogLevel": "Debug",
      "LogFileName": "app.log",
      "LogFolder": "./logs",
      "LogFileMaxBytes": 10485760,
      "LogFileBackupCount": 5
    },
    "LokiLogger": {
      "LogEnabled": true,
      "LogLevel": "Warning",
      "LokiBaseUrl": "https://loki.example.com",
      "LokiTenant": "tenant-id",
      "LokiUsername": "username",
      "LokiPassword": "password",
      "LokiCustomHostLabel": ""
    },
    "SensitiveData": {
      "Enabled": true,
      "RedactionText": "***REDACTED***",
      "PropertyNamesToRedact": [
        "password",
        "token",
        "apiKey",
        "secret"
      ],
      "EnablePatternRedactionInStrings": true
    }
  }
}
```

## Usage

### Basic Setup with Microsoft.Extensions.Hosting

```csharp
using DealNexa.Net.Sdk.Logging.Configuration;
using DealNexa.Net.Sdk.Logging.Serilog;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((context, config) =>
    {
        config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
    })
    .ConfigureServices((context, services) =>
    {
        // Bind logging settings from configuration
        var loggingSettings = new LoggingSettings();
        context.Configuration.GetSection("Logging").Bind(loggingSettings);

        // Configure Serilog using LoggerConfigurator
        var loggerConfiguration = new LoggerConfiguration();
        LoggerConfigurator.SetupLogging(loggerConfiguration, loggingSettings);
        Log.Logger = loggerConfiguration.CreateLogger();

        // Register Serilog with Microsoft.Extensions.Logging
        services.AddLogging(loggingBuilder =>
        {
            loggingBuilder.ClearProviders();
            loggingBuilder.AddSerilog(Log.Logger, dispose: true);
        });
    })
    .Build();

await host.RunAsync();
```

### Standalone Setup

```csharp
using DealNexa.Net.Sdk.Logging.Configuration;
using DealNexa.Net.Sdk.Logging.Serilog;
using Serilog;

var loggingSettings = new LoggingSettings
{
    AppName = "MyApp",
    AppEnvironment = "Development",
    ConsoleLogger = new ConsoleLoggerSettings
    {
        LogEnabled = true,
        LogLevel = "Information",
        Theme = "Literate"
    },
    FileLogger = new FileLoggerSettings
    {
        LogEnabled = true,
        LogLevel = "Debug",
        LogFolder = "./logs",
        LogFileName = "app.log"
    }
};

var loggerConfiguration = LoggerConfigurator.SetupLogging(loggingSettings);
Log.Logger = loggerConfiguration.CreateLogger();

// Use the logger
Log.Information("Application started");
Log.Warning("This is a warning");
Log.Error("This is an error");

Log.CloseAndFlush();
```

### Using with ILogger\<T\>

```csharp
public class MyService
{
    private readonly ILogger<MyService> _logger;

    public MyService(ILogger<MyService> logger)
    {
        _logger = logger;
    }

    public void DoWork()
    {
        _logger.LogInformation("Starting work");
        
        try
        {
            // Your logic here
            _logger.LogDebug("Processing data");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while processing");
        }
    }
}
```

## Sensitive Data Protection

The logging system automatically protects sensitive information through multiple mechanisms:

1. **Property Name Matching**: Properties with sensitive names (e.g., `Password`, `ApiKey`, `Token`) are automatically redacted
2. **Pattern Detection**: Email addresses and Bearer tokens are detected and redacted in string values
3. **Attribute-Based**: Use `[Sensitive]` attribute to explicitly mark properties for redaction

### Redaction Configuration

Enable and configure sensitive data redaction in `appsettings.json`:

```json
{
  "Logging": {
    "SensitiveData": {
      "Enabled": true,
      "RedactionText": "[REDACTED]",
      "PropertyNamesToRedact": [
        "password", "pwd", "pass",
        "token", "access_token", "refresh_token",
        "authorization", "apiKey", "secret", "clientSecret",
        "ssn", "sin",
        "creditcard", "cvv", "cvc",
        "sessionid", "cookie"
      ],
      "EnablePatternRedactionInStrings": true
    }
  }
}
```

### Usage Examples

**Property Name-Based Redaction:**

```csharp
// Structured logging with sensitive properties
Log.Information("User authenticated: {@LoginData}", new 
{ 
    Username = "john.doe",
    Password = "secret123",  // Will be redacted
    Timestamp = DateTime.Now 
});

// Output: User authenticated: {Username: "john.doe", Password: "***REDACTED***", Timestamp: "2025-12-17 10:30:00"}
```

**Using the Sensitive Attribute:**

```csharp
using DealNexa.Net.Sdk.Logging.Serilog.Sensitive;

public class UserCredentials
{
    public string Username { get; set; }
    
    [Sensitive]
    public string Password { get; set; }
    
    [Sensitive]
    public string ApiKey { get; set; }
    
    public DateTime LastLogin { get; set; }
}

var credentials = new UserCredentials 
{ 
    Username = "admin", 
    Password = "P@ssw0rd",
    ApiKey = "sk-1234567890",
    LastLogin = DateTime.Now
};

Log.Information("Processing credentials: {@Credentials}", credentials);
// Output: Processing credentials: {Username: "admin", Password: "***REDACTED***", ApiKey: "***REDACTED***", LastLogin: "2025-12-17 10:30:00"}
```

**Pattern-Based Redaction:**

```csharp
// Email addresses and Bearer tokens are automatically detected
Log.Information("Contact support at support@example.com");
// Output: Contact support at ***REDACTED***

Log.Information("Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...");
// Output: Authorization: Bearer ***REDACTED***

// Combined in a single message
Log.Information("User john@example.com authenticated with token Bearer abc123xyz");
// Output: User ***REDACTED*** authenticated with token Bearer ***REDACTED***
```

**Disabling Redaction for Testing:**

```csharp
var loggingSettings = new LoggingSettings
{
    // ... other settings ...
    SensitiveData = new SensitiveDataSettings
    {
        Enabled = false  // Disable for local development/testing
    }
};
```

### Security Best Practices

- **Always Enable in Production**: Keep `SensitiveData.Enabled = true` for production environments
- **Custom Property Names**: Add application-specific sensitive property names to `PropertyNamesToRedact`
- **Use the Attribute**: Apply `[Sensitive]` attribute to properties containing confidential data
- **Review Logs**: Periodically audit log outputs to ensure no sensitive data is leaking
- **Pattern Redaction**: Keep `EnablePatternRedactionInStrings = true` as a safety net

## Configuration Options

### Log Levels

Supported log levels (case-insensitive):

- `VERBOSE` / `DEBUG`
- `INFO` / `INFORMATION`
- `WARNING`
- `ERROR`
- `CRITICAL` / `FATAL`

### Console Themes

Available console themes:

- `Literate`: Rich, colorful output for development
- `Code`: Code-style formatting with syntax highlighting
- `Grayscale`: Monochrome output for production environments

### Environment Normalization

The configurator automatically normalizes environment names:

- `Production` → `prod`
- `Staging` → `stg`
- `Development` → `dev`
- `QA` / `Testing` → `qa`
- `UAT` → `uat`

### Loki Labels

Automatically applied Loki labels:

- `host`: Hostname or IP address
- `application`: Application name (from AppName)
- `environment`: Normalized environment name
- `service`: Service name (optional, from AppService)

## Error Handling

The configurator throws `FatalLoggingException` in the following cases:

- Missing required settings (AppName, AppEnvironment)
- Invalid environment name
- Invalid Loki URL
- Invalid file path for log directory
- Loki initialization failure (when enforced)

## Advanced Features

### Custom Host Label

Override automatic host detection:

```json
"LokiLogger": {
  "LokiCustomHostLabel": "custom-host-name"
}
```

### File Rolling Configuration

```json
"FileLogger": {
  "LogFileMaxBytes": 10485760,    // 10 MB
  "LogFileBackupCount": 5          // Keep 5 backup files
}
```

### Custom Message Format

```json
"ConsoleLogger": {
  "LogMsgFormat": "{@t:HH:mm:ss} [{@l}] {@m}\n{@x}"
}
```

## API Reference

### LoggerConfigurator

The main class for configuring Serilog with the DealNexa settings.

```csharp
public static class LoggerConfigurator
{
    public static LoggerConfiguration SetupLogging(LoggingSettings settings);
    public static LoggerConfiguration SetupLogging(
        LoggerConfiguration loggerConfiguration, 
        LoggingSettings settings);
}
```

### Sensitive Data Components

#### SensitiveAttribute

```csharp
[AttributeUsage(AttributeTargets.Property)]
public sealed class SensitiveAttribute : Attribute { }
```

#### SensitiveValueRedactor

```csharp
public sealed class SensitiveValueRedactor
{
    public SensitiveValueRedactor(
        IEnumerable<string> propertyNamesToRedact, 
        string redactionText, 
        bool patternRedaction);
    
    public bool IsSensitivePropertyName(string name);
    public string RedactString(string value);
    public object RedactValue(object? value);
}
```

#### MaskingDestructuringPolicy

```csharp
public sealed class MaskingDestructuringPolicy : IDestructuringPolicy
{
    public MaskingDestructuringPolicy(SensitiveValueRedactor redactor);
    public bool TryDestructure(
        object value, 
        ILogEventPropertyValueFactory propertyValueFactory, 
        out LogEventPropertyValue result);
}
```

#### SensitiveDataEnricher

```csharp
public sealed class SensitiveDataEnricher : ILogEventEnricher
{
    public SensitiveDataEnricher(SensitiveValueRedactor redactor);
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory);
}
```

## Related Packages

- **DealNexa.Net.Sdk.Logging**: Base configuration models and abstractions
- **DealNexa.Net.Sdk.Basics**: Shared utilities and path validation
