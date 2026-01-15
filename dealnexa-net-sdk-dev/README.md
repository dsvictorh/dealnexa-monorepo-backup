# DealNexa SDK for .NET

[![.NET Version](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)

A comprehensive .NET SDK providing essential utilities, structured logging, and foundational components for building robust applications.

## Overview

The DealNexa .NET SDK is a collection of packages designed to streamline .NET development with reusable components, utilities, and logging infrastructure. Built for .NET 10.0+, it provides cross-platform support and follows modern .NET best practices.

## Packages

### DealNexa.Net.Sdk.Basics

Basic components and utilities for the DealNexa .NET SDK.

**Features:**

- Cross-platform path validation
- Platform-aware file system utilities
- Character and length validation
- Existence verification for paths

**Installation:**

```bash
dotnet add package DealNexa.Net.Sdk.Basics --source https://nuget.pkg.github.com/deal-nexa/index.json
```

[View Documentation](src/DealNexa.Net.Sdk.Basics/README.md)

### DealNexa.Net.Sdk.Logging

Base logging components and configuration abstractions for structured logging.

**Features:**

- Strongly-typed logging configuration
- Support for multiple output targets (console, file, Loki)
- Environment-aware settings
- Configurable log levels and formatting
- Console themes support

**Installation:**

```bash
dotnet add package DealNexa.Net.Sdk.Logging --source https://nuget.pkg.github.com/deal-nexa/index.json
```

[View Documentation](src/DealNexa.Net.Sdk.Logging/README.md)

### DealNexa.Net.Sdk.Logging.Serilog

Serilog implementation for structured logging with console, file, and Grafana Loki outputs.

**Features:**

- Complete Serilog integration
- Multiple output targets with independent configuration
- File rolling with size limits and retention
- Grafana Loki integration with automatic labeling
- Console themes (Literate, Code, Grayscale)
- Environment normalization and validation

**Installation:**

```bash
dotnet add package DealNexa.Net.Sdk.Logging.Serilog --source https://nuget.pkg.github.com/deal-nexa/index.json
```

[View Documentation](src/DealNexa.Net.Sdk.Logging.Serilog/README.md)

## Quick Start

### Basic Usage Example

```csharp
using DealNexa.Net.Sdk.Basics.IO;

// Validate file paths
bool isValid = PathValidator.IsValidPath(@"C:\temp\file.txt");
bool exists = PathValidator.IsValidPath(@"C:\temp\file.txt", checkIfExists: true);
```

### Logging Setup Example

```csharp
using DealNexa.Net.Sdk.Logging.Configuration;
using DealNexa.Net.Sdk.Logging.Serilog;
using Serilog;

var loggingSettings = new LoggingSettings
{
    AppName = "MyApp",
    AppEnvironment = "Production",
    ConsoleLogger = new ConsoleLoggerSettings
    {
        LogEnabled = true,
        LogLevel = "Information",
        Theme = "Literate"
    }
};

var loggerConfiguration = LoggerConfigurator.SetupLogging(loggingSettings);
Log.Logger = loggerConfiguration.CreateLogger();

Log.Information("Application started successfully");
```

## Requirements

- **.NET 10.0** or higher
- **Windows**, **Linux**, or **macOS**

## Project Structure

```text
dealnexa-net-sdk/
├── src/
│   ├── DealNexa.Net.Sdk.Basics/              # Basic utilities and helpers
│   ├── DealNexa.Net.Sdk.Logging/             # Logging configuration abstractions
│   └── DealNexa.Net.Sdk.Logging.Serilog/     # Serilog implementation
├── tests/
│   └── DealNexa.Net.Sdk.Logging.Serilog.Tests/
├── samples/
│   └── DealNexa.Net.Sdk.Logging.Serilog.Sample/
├── build-filter.slnf                  # Solution filter for builds
└── DealNexa.Net.Sdk.slnx              # Main solution
```

## Building from Source

### Prerequisites

- .NET 10.0 SDK
- Visual Studio 2022+ or Visual Studio Code (optional)

### Clone and Build

```bash
# Clone the repository
git clone https://github.com/deal-nexa/dealnexa-net-sdk.git
cd dealnexa-net-sdk

# Restore dependencies
dotnet restore

# Build the solution
dotnet build DealNexa.Net.Sdk.slnx --configuration Release

# Run tests
dotnet test DealNexa.Net.Sdk.slnx --configuration Release
```

### Build Specific Projects

```bash
# Build using solution filter (excludes tests)
dotnet build build-filter.slnf --configuration Release

# Pack NuGet packages
dotnet pack build-filter.slnf --configuration Release --output ./packages
```

## Running Samples

```bash
cd samples/DealNexa.Net.Sdk.Logging.Serilog.Sample
dotnet run
```

## Contributing

Contributions are welcome! Please feel free to submit issues, feature requests, or pull requests.

### Development Workflow

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/your-feature`)
3. Commit your changes (`git commit -am 'Add new feature'`)
4. Push to the branch (`git push origin feature/your-feature`)
5. Open a Pull Request

### Coding Standards

- Follow standard C# coding conventions
- Include XML documentation for public APIs
- Write unit tests for new functionality
- Ensure all tests pass before submitting PRs

## Support

For issues, questions, or feature requests, please open an issue on GitHub.
