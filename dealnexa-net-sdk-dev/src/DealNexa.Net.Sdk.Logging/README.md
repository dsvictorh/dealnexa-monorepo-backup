# DealNexa.Net.Sdk.Logging

Base logging components and configuration abstractions for the DealNexa .NET SDK.

## Overview

`DealNexa.Net.Sdk.Logging` provides a foundation for structured logging with support for multiple output targets including console, file, and Loki. This package contains configuration models and abstractions that can be used with logging implementations like Serilog.

## Features

- **Structured Configuration**: Strongly-typed settings for console, file, and Loki logging
- **Environment Awareness**: Built-in support for application name, environment, and service identification
- **Flexible Log Levels**: Configurable log levels per output target (DEBUG, INFO, WARNING, ERROR)
- **Customizable Formatting**: Support for custom log message formats
- **Console Themes**: Multiple console output themes (Grayscale, Literate, Code)
- **File Rolling**: Configurable file size limits and backup retention
- **Loki Integration**: Ready for Grafana Loki with tenant and authentication support
- **Sensitive Data Redaction**: Automatic redaction of passwords, API keys, tokens, and other confidential information
- **Pattern-Based Protection**: Detection and redaction of sensitive patterns like email addresses and Bearer tokens

## Installation

```bash
dotnet add package DealNexa.Net.Sdk.Logging
```

## Configuration

### LoggingSettings

The main configuration class that contains all logging settings:

```csharp
public class LoggingSettings
{
    public string AppName { get; set; }
    public string AppEnvironment { get; set; }
    public string AppService { get; set; }
    public ConsoleLoggerSettings ConsoleLogger { get; set; }
    public FileLoggerSettings FileLogger { get; set; }
    public LokiLoggerSettings LokiLogger { get; set; }
    public SensitiveDataSettings SensitiveData { get; set; }
}
```

### Console Logger Settings

```csharp
public class ConsoleLoggerSettings
{
    public bool LogEnabled { get; set; }
    public string LogLevel { get; set; } = "INFO";
    public string LogMsgFormat { get; set; }
    public string Theme { get; set; } // "Grayscale", "Literate", "Code"
}
```

### File Logger Settings

```csharp
public class FileLoggerSettings
{
    public bool LogEnabled { get; set; }
    public string LogLevel { get; set; } = "INFO";
    public string LogFolder { get; set; }
    public string LogFileName { get; set; }
    public int LogFileMaxBytes { get; set; } = 5 * 1024 * 1024; // 5 MB
    public int LogFileBackupCount { get; set; } = 10;
}
```

### Loki Logger Settings

```csharp
public class LokiLoggerSettings
{
    public bool LogEnabled { get; set; }
    public string LogLevel { get; set; } = "INFO";
    public string LokiBaseUrl { get; set; }
    public string LokiTenant { get; set; }
    public string LokiCustomHostLabel { get; set; }
    public string LokiUsername { get; set; }
    public string LokiPassword { get; set; }
}
```

### Sensitive Data Settings

```csharp
public class SensitiveDataSettings
{
    public bool Enabled { get; set; } = true;
    public string RedactionText { get; set; } = "***REDACTED***";
    public List<string> PropertyNamesToRedact { get; set; }
    public bool EnablePatternRedactionInStrings { get; set; } = true;
}
```

Default properties that are redacted:

- Authentication: `password`, `pwd`, `pass`, `token`, `access_token`, `refresh_token`, `authorization`, `apiKey`, `secret`, `clientSecret`
- Financial: `creditcard`, `creditcardnumber`, `cardnumber`, `pan`, `cvv`, `cvc`, `iban`, `swift`
- Personal: `ssn`, `sin`
- Session: `sessionid`, `cookie`, `cookies`, `set-cookie`
- Headers: `headers`, `requestheaders`, `responseheaders`

## Usage

Typically used in conjunction with `appsettings.json`:

```json
{
  "Logging": {
    "AppName": "MyApplication",
    "AppEnvironment": "Production",
    "ConsoleLogger": {
      "LogEnabled": true,
      "LogLevel": "INFO",
      "Theme": "Literate"
    },
    "FileLogger": {
      "LogEnabled": true,
      "LogLevel": "DEBUG",
      "LogFolder": "./logs",
      "LogFileName": "app.log"
    },
    "LokiLogger": {
      "LogEnabled": true,
      "LogLevel": "WARNING",
      "LokiBaseUrl": "https://loki.example.com"
    },
    "SensitiveData": {
      "Enabled": true,
      "RedactionText": "[REDACTED]",
      "PropertyNamesToRedact": [
        "password",
        "apiKey",
        "token"
      ],
      "EnablePatternRedactionInStrings": true
    }
  }
}
```

### Sensitive Data Redaction Examples

**Property Name-Based Redaction:**

```csharp
// Before redaction
Log.Information("User logged in with {@Credentials}", new { 
    Username = "john.doe", 
    Password = "secret123" 
});

// After redaction
// User logged in with {Username: "john.doe", Password: "***REDACTED***"}
```

**Pattern-Based Redaction:**

```csharp
// Before redaction
Log.Information("Contact admin at admin@example.com with token Bearer abc123xyz");

// After redaction  
// Contact admin at ***REDACTED*** with token Bearer ***REDACTED***
```

**Using the Sensitive Attribute:**

```csharp
public class UserCredentials
{
    public string Username { get; set; }
    
    [Sensitive]
    public string Password { get; set; }
    
    [Sensitive]
    public string ApiKey { get; set; }
}

Log.Information("Processing {@User}", userCredentials);
// Processing {Username: "john.doe", Password: "***REDACTED***", ApiKey: "***REDACTED***"}
```

## Dependencies

- **Serilog**: Core logging abstraction

## Related Packages

- **DealNexa.Net.Sdk.Logging.Serilog**: Serilog implementation with sensitive data redaction support
