# DealNexa.Net.Sdk.Service.Aws

AWS-specific configuration loaders for the DealNexa .NET SDK Service layer.

## Overview

`DealNexa.Net.Sdk.Service.Aws` provides integration with AWS services for configuration management. This package extends the `DealNexa.Net.Sdk.Service` package with AWS-specific configuration loaders, starting with AWS Systems Manager (SSM) Parameter Store support.

## Features

- **AWS SSM Parameter Store Integration**: Load configuration from AWS Systems Manager Parameter Store
- **Hierarchical Parameter Support**: Load entire parameter hierarchies or specific parameters
- **Automatic Key Conversion**: Converts SSM parameter paths to .NET configuration keys
- **Secure String Support**: Automatically decrypts SecureString parameters
- **Pagination Handling**: Automatically handles large parameter sets
- **Batch Loading**: Efficiently loads multiple specific parameters in batches
- **Region Support**: Configure AWS region or use default from environment
- **Interface Compatible**: Implements `IConfigurationLoader` for seamless integration

## Installation

```bash
dotnet add package DealNexa.Net.Sdk.Service.Aws
```

## Dependencies

- **AWSSDK.SimpleSystemsManagement**: AWS SDK for .NET - SSM client
- **DealNexa.Net.Sdk.Service**: Base service layer utilities

## Prerequisites

- AWS credentials configured (via environment variables, AWS CLI, or IAM role)
- Appropriate IAM permissions for SSM Parameter Store access:
  - `ssm:GetParameter` or `ssm:GetParameters` - for specific parameters
  - `ssm:GetParametersByPath` - for path-based loading
  - `ssm:DescribeParameters` - optional, for parameter discovery
  - `kms:Decrypt` - required if using SecureString parameters

## Configuration

### AWS Credentials

The loader uses standard AWS credential resolution:

1. Environment variables (`AWS_ACCESS_KEY_ID`, `AWS_SECRET_ACCESS_KEY`)
2. AWS credentials file (`~/.aws/credentials`)
3. IAM role (when running on EC2, ECS, Lambda, etc.)

### IAM Policy Example

```json
{
  "Version": "2012-10-17",
  "Statement": [
    {
      "Effect": "Allow",
      "Action": [
        "ssm:GetParameter",
        "ssm:GetParameters",
        "ssm:GetParametersByPath"
      ],
      "Resource": "arn:aws:ssm:us-east-1:123456789012:parameter/myapp/*"
    },
    {
      "Effect": "Allow",
      "Action": "kms:Decrypt",
      "Resource": "arn:aws:kms:us-east-1:123456789012:key/your-kms-key-id"
    }
  ]
}
```

## Usage

### Load Parameters by Path

```csharp
using Amazon;
using DealNexa.Net.Sdk.Service.Aws.Configuration.Loaders;

// Load all parameters under a specific path
var loader = new AwsSsmSettingsLoader(
    parameterPath: "/myapp/production/",
    recursive: true,
    withDecryption: true,
    region: RegionEndpoint.USEast1
);

var config = loader.LoadAndBuildConfiguration();

// Access configuration values
var dbHost = config["Database:Host"];
var dbPort = config["Database:Port"];
```

**SSM Parameter Structure:**
```
/myapp/production/Database/Host = "db.example.com"
/myapp/production/Database/Port = "5432"
/myapp/production/Api/BaseUrl = "https://api.example.com"
```

**Resulting Configuration Keys:**
```
Database:Host
Database:Port
Api:BaseUrl
```

### Load Specific Parameters by Name

```csharp
var loader = new AwsSsmSettingsLoader(
    parameterNames: new List<string>
    {
        "/myapp/database/host",
        "/myapp/database/password",
        "/myapp/api/key",
        "/shared/smtp/server"
    },
    withDecryption: true,
    region: RegionEndpoint.USWest2
);

var config = loader.LoadAndBuildConfiguration();
```

### Extend Existing Configuration

```csharp
using DealNexa.Net.Sdk.Service.Configuration.Loaders;
using DealNexa.Net.Sdk.Service.Aws.Configuration.Loaders;

// Start with JSON configuration
var appSettingsLoader = new AppSettingsLoader();
var baseConfig = appSettingsLoader.LoadAndBuildConfiguration();

// Extend with SSM parameters (SSM values override JSON values)
var ssmLoader = new AwsSsmSettingsLoader("/myapp/production/");
var finalConfig = ssmLoader.ExtendConfiguration(baseConfig);

// Access merged configuration
var setting = finalConfig["MyAppSettings:DatabaseConnection"];
```

### With Microsoft.Extensions.Hosting

```csharp
using DealNexa.Net.Sdk.Service.Aws.Configuration.Loaders;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((context, config) =>
    {
        // Load from SSM Parameter Store
        var ssmLoader = new AwsSsmSettingsLoader(
            parameterPath: $"/myapp/{context.HostingEnvironment.EnvironmentName}/",
            recursive: true
        );
        
        var ssmConfig = ssmLoader.LoadAndBuildConfiguration(includeEnvironmentVariables: false);
        config.AddConfiguration(ssmConfig);
    })
    .ConfigureServices((context, services) =>
    {
        // Bind settings from combined configuration
        services.Configure<MyAppSettings>(context.Configuration.GetSection("MyAppSettings"));
    })
    .Build();

await host.RunAsync();
```

### Without Environment Variables

```csharp
// Load only from SSM, don't include environment variables
var config = loader.LoadAndBuildConfiguration(includeEnvironmentVariables: false);
```

## Advanced Features

### Non-Recursive Path Loading

```csharp
// Only load parameters at the exact path level, not subdirectories
var loader = new AwsSsmSettingsLoader(
    parameterPath: "/myapp/production/",
    recursive: false
);
```

### Without Decryption

```csharp
// Don't decrypt SecureString parameters (useful if you want to decrypt manually)
var loader = new AwsSsmSettingsLoader(
    parameterPath: "/myapp/production/",
    withDecryption: false
);
```

### Using Default Region

```csharp
// Uses default region from environment or AWS config
var loader = new AwsSsmSettingsLoader(
    parameterPath: "/myapp/production/"
    // region parameter omitted
);
```

## Parameter Naming Conventions

### Recommended Structure

```
/[app-name]/[environment]/[section]/[key]
```

**Example:**
```
/myapp/production/Database/Host
/myapp/production/Database/Port
/myapp/production/Database/Name
/myapp/staging/Database/Host
/myapp/staging/Database/Port
```

### Key Conversion Rules

- Leading `/` is removed
- Base path is removed if specified
- Remaining `/` characters are converted to `:`

**Examples:**

| SSM Parameter | Base Path | Configuration Key |
|--------------|-----------|------------------|
| `/myapp/prod/DB/Host` | `/myapp/prod/` | `DB:Host` |
| `/myapp/prod/DB/Host` | *(none)* | `myapp:prod:DB:Host` |
| `/shared/smtp/server` | *(none)* | `shared:smtp:server` |

## Error Handling

The loader throws `InvalidOperationException` in the following cases:

- AWS credentials not configured or invalid
- Insufficient IAM permissions
- Network connectivity issues with AWS
- Invalid parameter paths or names
- KMS decryption failures (for SecureString parameters)

```csharp
try
{
    var config = loader.LoadAndBuildConfiguration();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Failed to load SSM parameters: {ex.Message}");
    // Handle error appropriately
}
```

## Best Practices

1. **Use Path-Based Loading**: For most applications, use path-based loading with a hierarchical structure
2. **Encrypt Sensitive Data**: Use SecureString type for passwords, API keys, and other secrets
3. **Environment-Specific Paths**: Include environment in the path (e.g., `/myapp/production/`)
4. **Enable Decryption**: Keep `withDecryption: true` for SecureString parameters
5. **IAM Least Privilege**: Grant only necessary permissions to specific parameter paths
6. **Handle Missing Parameters**: SSM loader will skip missing parameters when loading by name
7. **Monitor Costs**: SSM Parameter Store has API call limits and costs for advanced parameters

## Performance Considerations

- **Caching**: Consider caching configuration on application startup
- **Batch Size**: When loading by name, parameters are fetched in batches of 10
- **Pagination**: Path-based loading automatically handles pagination for large parameter sets
- **Cold Starts**: Initial AWS SDK setup may add latency to first request

## Related Packages

- **DealNexa.Net.Sdk.Service**: Base service layer utilities and configuration abstractions
- **AWSSDK.SimpleSystemsManagement**: AWS SDK for .NET - Systems Manager client

## License

See the [LICENSE](../../LICENSE) file for details.
