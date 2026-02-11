# DealNexa.Net.Sdk.Service

Service layer utilities and abstractions for building robust .NET applications with configuration management and dependency injection support.

## Overview

`DealNexa.Net.Sdk.Service` provides comprehensive service layer components and utilities for building robust .NET applications. This package includes application settings management with validation support, pluggable configuration loaders with multi-source support (JSON files, environment variables, .env/.properties files), service collection extensions for dependency injection, environment utilities for runtime detection, and application information utilities. It integrates seamlessly with Microsoft.Extensions.* libraries and includes built-in Serilog logging configuration.

## Features

- **Application Settings Management**: Base classes and interfaces (`IAppSettings`, `AppSettingsBase`) with built-in validation
- **Pluggable Configuration System**: Interface-based configuration loaders (`IConfigurationLoader`) supporting multiple formats
- **Multi-Source Configuration**: Load configuration from shared, application-specific, credentials, and override files
- **JSON Configuration with Variable Substitution**: Support for `${ENV_VAR}` and `${ENV_VAR:-default}` syntax in JSON files
- **Environment File Support**: Parse .env and .properties files with multi-line values, escape sequences, and variable expansion
- **Service Collection Extensions**: Helper methods for binding settings, configuring logging, and resolving services
- **Environment Detection**: Runtime environment detection (Development, Staging, Production) with hostname and .NET version retrieval
- **Application Info Singleton**: Access application metadata, assembly information, and settings file management
- **Configuration Providers**: Centralized configuration loading with hierarchical override support
- **Exception Handling**: Custom `ConfigurationException` for configuration-related errors
- **DI Integration**: Seamless integration with Microsoft.Extensions.DependencyInjection

## Installation

```bash
dotnet add package DealNexa.Net.Sdk.Service
```

## Dependencies

- **Microsoft.Extensions.Configuration.Abstractions**: Configuration abstraction layer
- **Microsoft.Extensions.Configuration.Binder**: Configuration binding to objects
- **Microsoft.Extensions.Configuration.EnvironmentVariables**: Environment variable configuration source
- **Microsoft.Extensions.Configuration.Json**: JSON configuration file support
- **Microsoft.Extensions.DependencyInjection**: Dependency injection container
- **Microsoft.Extensions.DependencyInjection.Abstractions**: DI abstraction layer
- **Microsoft.Extensions.FileProviders.Physical**: Physical file provider for configuration
- **Microsoft.Extensions.Hosting.Abstractions**: Hosting abstraction layer
- **Microsoft.Extensions.Options.ConfigurationExtensions**: Options pattern support
- **System.Text.Json**: JSON parsing and serialization
- **DealNexa.Net.Sdk.Logging**: Logging configuration models
- **DealNexa.Net.Sdk.Logging.Serilog**: Serilog implementation

## Configuration

### appsettings.json

```json
{
  "MyAppSettings": {
    "AppName": "MyApplication",
    "AppService": "MyService",
    "AppEnvironment": "Production",
    "ConnectionName": "DefaultConnection",
    "DatabaseConnection": "Server=localhost;Database=mydb;",
    "MaxRetries": 3,
    "TimeoutSeconds": 30
  }
}
```

### appsettings.json with Variable Substitution

```json
{
  "MyAppSettings": {
    "AppName": "MyApplication",
    "DatabaseHost": "${DB_HOST:-localhost}",
    "DatabasePort": "${DB_PORT:-5432}",
    "DatabaseConnection": "Server=${DB_HOST:-localhost};Port=${DB_PORT:-5432};Database=mydb;",
    "ApiUrl": "${API_BASE_URL}/api/v1"
  }
}
```

Variables are substituted from environment variables using the syntax:

- `${VAR_NAME}` - Substitutes with environment variable value
- `${VAR_NAME:-default}` - Substitutes with environment variable value, or uses default if not found

### Shared Settings (appsettings.shared.json)

```json
{
  "MyAppSettings": {
    "AppName": "MyApplication",
    "AppService": "MyService"
  }
}
```

### Credentials (creds.json)

```json
{
  "MyAppSettings": {
    "DatabaseConnection": "Server=prod-server;Database=prod-db;User=admin;Password=secret;"
  }
}
```

### Environment Variables (.env file)

```env
# Database configuration
DB_HOST=localhost
DB_PORT=5432
DB_NAME=mydb

# API configuration
API_BASE_URL=https://api.example.com
API_KEY=your-api-key-here

# Multi-line values (quoted)
PRIVATE_KEY="-----BEGIN RSA PRIVATE KEY-----
MIIEpAIBAAKCAQEA
-----END RSA PRIVATE KEY-----"

# Variable expansion
DATABASE_URL=${DB_HOST}:${DB_PORT}/${DB_NAME}
API_ENDPOINT=${API_BASE_URL}/v1

# With defaults
TIMEOUT=${REQUEST_TIMEOUT:-30}
```

Features supported in .env files:

- Comments (lines starting with `#`)
- Quoted values (single or double quotes)
- Multi-line quoted values
- Escape sequences (`\n`, `\r`, `\t`, `\\`, `\"`, `\'`)
- Variable expansion (`${VAR_NAME}`)
- Default values (`${VAR_NAME:-default}`)
- Spaces in values

## Usage

### Basic Setup with Microsoft.Extensions.Hosting

```csharp
using DealNexa.Net.Sdk.Service.Abstractions;
using DealNexa.Net.Sdk.Service.Configuration.Loaders;
using DealNexa.Net.Sdk.Service.Extensions;
using DealNexaLibs.Core.Utils;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// Configure AppInfo for settings file management
AppInfo.Instance
    .SetApplicationSettingsFileName("appsettings", "json")
    .SetSharedSettingsFileName("appsettings.shared.json")
    .SetCredentialSettingsFileName("creds.json")
    .EnableOverrideFile(true);

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        // Load configuration from multiple sources using the loader
        var loader = new AppSettingsLoader();
        var configuration = loader.LoadAndBuildConfiguration();

        // Bind application settings
        services.BindApplicationSettings<MyAppSettings>(configuration);

        // Add logging services with Serilog
        services.AddLoggingServices<MyAppSettings>(configuration);

        // Register your services
        services.AddTransient<IMyService, MyService>();
    })
    .Build();

await host.RunAsync();
```

### Standalone Configuration Loading

```csharp
using DealNexa.Net.Sdk.Service.Configuration.Loaders;
using DealNexaLibs.Core.Utils;
using Microsoft.Extensions.Configuration;

// Configure settings file names
AppInfo.Instance
    .SetApplicationSettingsFileName("appsettings", "json")
    .SetSharedSettingsFileName("appsettings.shared.json");

// Load configuration using the loader
var loader = new AppSettingsLoader();
var configuration = loader.LoadAndBuildConfiguration();

// Access configuration values
var appName = configuration["MyAppSettings:AppName"];
var environment = configuration["MyAppSettings:AppEnvironment"];
```

### Custom Base Path

`AppSettingsLoader` provides an overload to specify a custom base path when needed:

```csharp
using DealNexa.Net.Sdk.Service.Configuration.Loaders;

var loader = new AppSettingsLoader();

// Use default behavior (AppInfo.Instance.AppBasePath)
var defaultConfig = loader.LoadAndBuildConfiguration();

// Override with custom base path (useful for testing or special scenarios)
var customConfig = loader.LoadAndBuildConfiguration(
    includeEnvironmentVariables: true,
    basePath: @"C:\CustomConfigPath"
);

// Extend configuration with custom base path
var extendedConfig = loader.ExtendConfiguration(
    existingConfiguration: defaultConfig,
    includeEnvironmentVariables: true,
    basePath: @"C:\AlternativePath"
);
```

**When to use custom base paths:**
- Unit testing with test-specific configuration files
- Loading configuration from network drives or alternate locations
- Multi-tenant scenarios with separate configuration directories

### Loading Environment Files (.env)

```csharp
using DealNexa.Net.Sdk.Service.Configuration.Loaders;
using Microsoft.Extensions.Configuration;

// Load .env file
var envLoader = new KeyValueSettingsFileLoader(".env");
var configuration = envLoader.LoadAndBuildConfiguration();

// Access environment variables
var dbHost = configuration["DB_HOST"];
var dbPort = configuration["DB_PORT"];
var databaseUrl = configuration["DATABASE_URL"]; // Expanded from ${DB_HOST}:${DB_PORT}

// Load .properties file with custom comment prefix
var propsLoader = new KeyValueSettingsFileLoader("app.properties", commentPrefix: ';');
var propsConfig = propsLoader.LoadAndBuildConfiguration();

// Extend existing configuration with .env file
var baseConfig = new AppSettingsLoader().LoadAndBuildConfiguration();
var extendedConfig = envLoader.ExtendConfiguration(baseConfig);
```

### Using Multiple Configuration Loaders

```csharp
using DealNexa.Net.Sdk.Service.Abstractions;
using DealNexa.Net.Sdk.Service.Configuration.Loaders;

// Start with base JSON configuration
IConfigurationLoader jsonLoader = new AppSettingsLoader();
var config = jsonLoader.LoadAndBuildConfiguration();

// Extend with environment file
IConfigurationLoader envLoader = new KeyValueSettingsFileLoader(".env");
config = envLoader.ExtendConfiguration(config);

// Extend with additional properties file
IConfigurationLoader propsLoader = new KeyValueSettingsFileLoader("custom.properties");
config = propsLoader.ExtendConfiguration(config);

// Configuration priority: custom.properties > .env > JSON files > environment variables
```

### Custom Application Settings

```csharp
using DealNexa.Net.Sdk.Service.Abstractions;

public class MyAppSettings : AppSettingsBase
{
    public string DatabaseConnection { get; set; } = string.Empty;
    public int MaxRetries { get; set; }
    public int TimeoutSeconds { get; set; }

    public override bool Validate(bool throwExceptions = false)
    {
        // Validate base properties (AppName, AppEnvironment)
        if (!base.Validate(throwExceptions))
            return false;

        if (string.IsNullOrEmpty(DatabaseConnection))
        {
            if (throwExceptions) 
                throw new ArgumentException("DatabaseConnection is required.");
            return false;
        }

        if (MaxRetries < 0)
        {
            if (throwExceptions)
                throw new ArgumentException("MaxRetries must be non-negative.");
            return false;
        }

        return true;
    }
}
```

### Using Application Settings in Services

```csharp
using Microsoft.Extensions.Options;

public class MyService : IMyService
{
    private readonly MyAppSettings _settings;
    private readonly ILogger<MyService> _logger;

    public MyService(IOptions<MyAppSettings> settings, ILogger<MyService> logger)
    {
        _settings = settings.Value;
        _logger = logger;

        // Validate settings on initialization
        if (!_settings.Validate(throwExceptions: true))
        {
            throw new InvalidOperationException("Invalid application settings");
        }
    }

    public async Task ProcessAsync()
    {
        _logger.LogInformation("Processing with timeout: {Timeout}s", _settings.TimeoutSeconds);
        
        // Use settings
        var connection = _settings.DatabaseConnection;
        var retries = _settings.MaxRetries;
        
        // Your logic here
    }
}
```

### Environment Detection and Utilities

```csharp
using DealNexa.Net.Sdk.Service.Utils;

public class StartupService
{
    public void Initialize()
    {
        // Check current environment
        if (EnvironmentUtils.IsProduction())
        {
            Console.WriteLine("Running in production mode");
        }
        else if (EnvironmentUtils.IsDevelopment())
        {
            Console.WriteLine("Running in development mode");
        }

        // Get environment information
        var envName = EnvironmentUtils.RuntimeEnvironment;
        var hostname = EnvironmentUtils.HostName;
        var dotnetVersion = EnvironmentUtils.DotNetVersion;

        Console.WriteLine($"Environment: {envName}");
        Console.WriteLine($"Host: {hostname}");
        Console.WriteLine($".NET Version: {dotnetVersion}");

        // Check if environment variables are available
        if (EnvironmentUtils.IsRuntimeEnvironmentAvailable)
        {
            Console.WriteLine("Runtime environment is configured");
        }

        if (EnvironmentUtils.IsHostNameAvailable)
        {
            Console.WriteLine("Hostname is available");
        }
    }
}
```

### Resolving Services from Service Collection

```csharp
using DealNexa.Net.Sdk.Service.Extensions;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

// Register services
services.AddTransient<IMyService, MyService>();
services.AddSingleton<IConfiguration>(configuration);

// Resolve a service (use sparingly, primarily for configuration/startup)
var myService = services.ResolveService<IMyService>();

// Better: Build the provider and create a scope
using var serviceProvider = services.BuildServiceProvider();
using var scope = serviceProvider.CreateScope();
var scopedService = scope.ServiceProvider.GetRequiredService<IMyService>();
```

### Retrieving Configuration Sections

```csharp
using DealNexa.Net.Sdk.Service.Extensions;
using DealNexa.Net.Sdk.Service.Configuration.Loaders;
using Microsoft.Extensions.Configuration;

var loader = new AppSettingsLoader();
var configuration = loader.LoadAndBuildConfiguration();

// Get strongly-typed configuration section
var mySettings = configuration.GetSectionConfig<MyAppSettings>("MyAppSettings");

// Validate the settings
if (mySettings.Validate(throwExceptions: true))
{
    Console.WriteLine($"App: {mySettings.AppName}");
    Console.WriteLine($"Environment: {mySettings.AppEnvironment}");
}
```

### Using AppInfo Singleton

```csharp
using DealNexaLibs.Core.Utils;

// Configure AppInfo at application startup
AppInfo.Instance
    .SetApplicationSettingsFileName("appsettings", "json")
    .SetSharedSettingsFileName("appsettings.shared.json")
    .SetCredentialSettingsFileName("creds.json")
    .SetOverrideAllSettingsFileNameSuffix("override")
    .EnableOverrideFile(true);

// Access application information
var appName = AppInfo.Instance.AppName;
var appVersion = AppInfo.Instance.AppVersion;
var basePath = AppInfo.Instance.AppBasePath; // Smart path resolution (see below)
var settingsFile = AppInfo.Instance.ApplicationSettingsFileName;

// Display startup information
var startupMessage = AppInfo.Instance.GetAppStartupMsg();
Console.WriteLine(startupMessage);

// Display termination message when shutting down
var terminationMessage = AppInfo.Instance.GetAppTerminationMsg();
Console.WriteLine(terminationMessage);
```

#### AppBasePath Smart Behavior

`AppInfo.Instance.AppBasePath` intelligently determines the base path based on the runtime context:

- **Development/Debug Mode**: Returns the current working directory (project root) when the assembly is in `bin\Debug` or `bin\Release`
- **Production Mode**: Returns the assembly location directory when it matches the current directory
- **Design-Time Tools** (e.g., EF Core Scaffold-DbContext): Returns the current directory (project root)

This ensures configuration files are found correctly in all scenarios without manual intervention.

## Configuration Options

### AppSettingsBase Properties

Required base properties for all application settings:

- `AppName` (string): Application name identifier
- `AppService` (string): Service name (optional)
- `AppEnvironment` (string): Environment name (Development, Staging, Production, etc.)
- `ConnectionName` (string): Connection identifier (optional)

### Configuration File Loading Order

Configuration sources are loaded in the following order (later sources override earlier ones):

1. **Shared Settings** (`appsettings.shared.json`): Common settings across environments
2. **Application Settings** (`appsettings.json`): Environment-specific settings
3. **Credentials** (`creds.json`): Sensitive credentials and connection strings
4. **Override File** (`appsettings.override.json`): Local development overrides (when enabled)
5. **Environment Variables**: System environment variables (when `includeEnvironmentVariables` is true)

**JSON Variable Substitution**: All JSON files support variable substitution with `${VAR_NAME}` or `${VAR_NAME:-default}` syntax. Variables are resolved from environment variables at load time.

**.env File Loading**: When using `KeyValueSettingsFileLoader`, variables are expanded in the following priority:

1. Variables defined within the same .env file
2. System environment variables
3. Default values specified in `${VAR:-default}` syntax

**Note**: Environment variables always have the highest priority when included, allowing runtime overrides of any configuration value.

### Environment Detection

Supported environment names:

- `Development` → Detected as Development environment
- `Staging` → Detected as Staging environment
- `Production` → Detected as Production environment
- `QA` / `Testing` → Detected as QA environment
- `UAT` → Detected as UAT environment

Environment detection methods:

- `EnvironmentUtils.IsDevelopment()`: Returns true if environment is Development
- `EnvironmentUtils.IsStaging()`: Returns true if environment is Staging
- `EnvironmentUtils.IsProduction()`: Returns true if environment is Production

### AppInfo Configuration Methods

- `SetApplicationSettingsFileName(name, extension)`: Set main settings file
- `SetSharedSettingsFileName(fileName)`: Set shared settings file
- `SetCredentialSettingsFileName(fileName)`: Set credentials file
- `SetOverrideAllSettingsFileNameSuffix(suffix)`: Set override file suffix
- `EnableOverrideFile(enable)`: Enable/disable override file loading

## Error Handling

The package throws `ConfigurationException` in the following cases:

- Missing required configuration section
- Configuration section binding failure
- Invalid configuration values
- Missing required settings (when validation is enforced)

Example error handling:

```csharp
try
{
    var settings = configuration.GetSectionConfig<MyAppSettings>("MyAppSettings");
    settings.Validate(throwExceptions: true);
}
catch (ConfigurationException ex)
{
    Console.WriteLine($"Configuration error: {ex.Message}");
    // Handle configuration error
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Validation error: {ex.Message}");
    // Handle validation error
}
```

## Advanced Features

### Implementing Custom Configuration Loaders

Create custom configuration loaders by implementing the `IConfigurationLoader` interface:

```csharp
using DealNexa.Net.Sdk.Service.Abstractions;
using Microsoft.Extensions.Configuration;

public class XmlConfigurationLoader : IConfigurationLoader
{
    private readonly string _filePath;
    
    public XmlConfigurationLoader(string filePath)
    {
        _filePath = filePath;
    }

    public IConfigurationRoot LoadAndBuildConfiguration(bool includeEnvironmentVariables = true)
    {
        var builder = new ConfigurationBuilder();
        
        // Add your custom configuration source
        builder.AddXmlFile(_filePath, optional: false, reloadOnChange: true);
        
        if (includeEnvironmentVariables)
        {
            builder.AddEnvironmentVariables();
        }
        
        return builder.Build();
    }

    public IConfigurationRoot ExtendConfiguration(
        IConfigurationRoot existingConfiguration, 
        bool includeEnvironmentVariables = true)
    {
        var builder = new ConfigurationBuilder();
        
        // Add existing configuration
        builder.AddConfiguration(existingConfiguration);
        
        // Add your custom source
        builder.AddXmlFile(_filePath, optional: false, reloadOnChange: true);
        
        if (includeEnvironmentVariables)
        {
            builder.AddEnvironmentVariables();
        }
        
        return builder.Build();
    }
}
```

### Variable Substitution in JSON

JSON files loaded through `AppSettingsLoader` automatically support variable substitution:

```json
{
  "Database": {
    "Host": "${DB_HOST:-localhost}",
    "Port": "${DB_PORT:-5432}",
    "ConnectionString": "Server=${DB_HOST:-localhost};Port=${DB_PORT:-5432};Database=${DB_NAME}"
  },
  "Api": {
    "BaseUrl": "${API_BASE_URL}",
    "Timeout": "${API_TIMEOUT:-30}"
  }
}
```

The substitution process:

1. Scans JSON values for `${VAR}` or `${VAR:-default}` patterns
2. Looks up environment variables
3. Replaces with environment variable value or uses default
4. Loads the substituted configuration into memory

### Advanced .env File Features

**Escape Sequences** (in unquoted values):

```env
PATH=C:\\Program Files\\MyApp
MESSAGE=Line 1\nLine 2
TABS=Column1\tColumn2\tColumn3
```

**Escape Sequences in Quoted Values**:

```env
JSON_DATA="{\"key\": \"value\", \"nested\": {\"item\": \"data\"}}"
CERTIFICATE="-----BEGIN CERTIFICATE-----\nMIIB...\n-----END CERTIFICATE-----"
```

**Variable Expansion**:

```env
# Define base values
PROTOCOL=https
DOMAIN=api.example.com
PORT=8443

# Expand into composite values
BASE_URL=${PROTOCOL}://${DOMAIN}:${PORT}
API_V1=${BASE_URL}/v1
API_V2=${BASE_URL}/v2

# With environment variable fallback
EXTERNAL_API=${EXTERNAL_URL:-https://fallback.example.com}
```

**Multi-line Values**:

```env
# Multi-line private key
PRIVATE_KEY="-----BEGIN PRIVATE KEY-----
MIIEvQIBADANBgkqhkiG9w0BAQEFAASCBKcwggSjAgEAAoIBAQC...
...
-----END PRIVATE KEY-----"

# Multi-line SQL query
SQL_QUERY="SELECT u.id, u.name, o.order_id
FROM users u
INNER JOIN orders o ON u.id = o.user_id
WHERE u.status = 'active'"
```

### Controlling Environment Variable Inclusion

Both configuration loaders support the `includeEnvironmentVariables` parameter:

```csharp
// Load without environment variables
var loader = new AppSettingsLoader();
var config = loader.LoadAndBuildConfiguration(includeEnvironmentVariables: false);

// Load with environment variables (default)
var configWithEnv = loader.LoadAndBuildConfiguration(includeEnvironmentVariables: true);

// Extend configuration without adding environment variables
var extended = loader.ExtendConfiguration(config, includeEnvironmentVariables: false);
```

**Use Cases**:

- Set to `false` for unit testing to avoid environment variable interference
- Set to `false` when you want strict configuration from files only
- Set to `true` (default) for production deployments with environment-based overrides

### Settings Validation Without Exceptions

```csharp
var settings = configuration.GetSectionConfig<MyAppSettings>("MyAppSettings");

if (!settings.Validate(throwExceptions: false))
{
    // Handle validation failure gracefully
    Console.WriteLine("Settings validation failed");
    // Apply default values or exit gracefully
}
```

### Converting Settings to Dictionary

```csharp
var settings = configuration.GetSectionConfig<MyAppSettings>("MyAppSettings");
var settingsDict = settings.ToDictionary();

foreach (var kvp in settingsDict)
{
    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
}
```

### Multi-Environment Configuration

```json
// appsettings.json
{
  "MyAppSettings": {
    "AppName": "MyApp",
    "AppEnvironment": "Development",
    "DatabaseConnection": "Server=${DB_HOST:-localhost};Database=dev-db;"
  }
}

// appsettings.Production.json
{
  "MyAppSettings": {
    "AppEnvironment": "Production",
    "DatabaseConnection": "Server=${DB_HOST};Database=prod-db;"
  }
}
```

## API Reference

### IConfigurationLoader Interface

```csharp
public interface IConfigurationLoader
{
    /// <summary>
    /// Loads and builds a new configuration from the source
    /// </summary>
    /// <param name="includeEnvironmentVariables">Whether to include system environment variables</param>
    /// <returns>Configuration root with loaded settings</returns>
    IConfigurationRoot LoadAndBuildConfiguration(bool includeEnvironmentVariables = true);

    /// <summary>
    /// Extends an existing configuration with additional sources
    /// </summary>
    /// <param name="existingConfiguration">The existing configuration to extend</param>
    /// <param name="includeEnvironmentVariables">Whether to include system environment variables</param>
    /// <returns>Extended configuration root</returns>
    IConfigurationRoot ExtendConfiguration(
        IConfigurationRoot existingConfiguration, 
        bool includeEnvironmentVariables = true);
}
```

### AppSettingsLoader

Loads JSON configuration files with variable substitution support.

```csharp
public class AppSettingsLoader : IConfigurationLoader
{
    public AppSettingsLoader();
    
    // Interface implementation
    public IConfigurationRoot LoadAndBuildConfiguration(bool includeEnvironmentVariables = true);
    public IConfigurationRoot ExtendConfiguration(
        IConfigurationRoot existingConfiguration, 
        bool includeEnvironmentVariables = true);
    
    // Overloads with custom base path
    public IConfigurationRoot LoadAndBuildConfiguration(
        bool includeEnvironmentVariables, 
        string? basePath);
    public IConfigurationRoot ExtendConfiguration(
        IConfigurationRoot existingConfiguration, 
        bool includeEnvironmentVariables, 
        string? basePath);
}
```

**Features**:

- Loads appsettings.shared.json, appsettings.json, creds.json, and override files
- Supports `${VAR}` and `${VAR:-default}` variable substitution in JSON
- Respects AppInfo configuration for file names and paths
- Optional environment variable inclusion
- Optional custom base path for configuration file resolution

**Parameters**:

- `includeEnvironmentVariables`: If true, adds system environment variables as final configuration source
- `basePath`: Optional custom base path for locating configuration files. If null, uses `AppInfo.Instance.AppBasePath`

### KeyValueSettingsFileLoader

Loads .env and .properties files with advanced parsing capabilities.

```csharp
public class KeyValueSettingsFileLoader : IConfigurationLoader
{
    public KeyValueSettingsFileLoader(
        string filePath, 
        bool optional = false, 
        char commentPrefix = '#');
        
    public IConfigurationRoot LoadAndBuildConfiguration(bool includeEnvironmentVariables = true);
    public IConfigurationRoot ExtendConfiguration(
        IConfigurationRoot existingConfiguration, 
        bool includeEnvironmentVariables = true);
}
```

**Parameters**:

- `filePath`: Path to the .env or .properties file
- `optional`: If true, missing files won't throw exceptions
- `commentPrefix`: Character used for comment lines (default: `#`)

**Features**:

- Supports single and multi-line quoted values
- Processes escape sequences: `\n`, `\r`, `\t`, `\\`, `\"`, `\'`
- Variable expansion with `${VAR}` and `${VAR:-default}`
- Inline comments support
- Spaces in values
- Priority: file variables > environment variables > defaults
