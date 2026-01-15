using DealNexa.Net.Sdk.Service.Extensions;
using Microsoft.Extensions.Configuration;
using Xunit.Abstractions;

namespace DealNexa.Net.Sdk.Service.Tests;

/// <summary>
///     Unit tests for the AppSettingsLoader class and ConfigurationBuilderExtensions
/// </summary>
public class AppSettingsLoaderTests : IDisposable
{
    private readonly List<string> _createdFiles;
    private readonly string _testDirectory;

    /// <summary>
    ///     Initializes the AppSettingsLoaderTests with a temporary test directory
    /// </summary>
    public AppSettingsLoaderTests(ITestOutputHelper output)
    {
        _testDirectory = Path.Combine(Path.GetTempPath(), $"AppSettingsLoaderTests_{Guid.NewGuid()}");
        Directory.CreateDirectory(_testDirectory);
        _createdFiles = new List<string>();
    }

    /// <summary>
    ///     Cleans up test files and directory
    /// </summary>
    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_testDirectory)) Directory.Delete(_testDirectory, true);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }

    [Fact]
    public void AddJsonFileWithSubstitution_BasicJson_LoadsSuccessfully()
    {
        // Arrange
        var jsonFile = CreateTestJsonFile("test.json", @"{
            ""TestKey"": ""TestValue"",
            ""Number"": 42
        }");

        // Act
        var config = new ConfigurationBuilder()
            .SetBasePath(_testDirectory)
            .AddJsonFileWithSubstitution("test.json")
            .Build();

        // Assert
        Assert.Equal("TestValue", config["TestKey"]);
        Assert.Equal("42", config["Number"]);
    }

    [Fact]
    public void AddJsonFileWithSubstitution_WithEnvironmentVariable_SubstitutesCorrectly()
    {
        // Arrange
        var testEnvVar = $"TEST_VAR_{Guid.NewGuid():N}";
        Environment.SetEnvironmentVariable(testEnvVar, "SubstitutedValue");

        try
        {
            var jsonFile = CreateTestJsonFile("test.json", $@"{{
                ""Database"": ""${{  {testEnvVar}  }}"",
                ""Port"": ""8080""
            }}");

            // Act
            var config = new ConfigurationBuilder()
                .SetBasePath(_testDirectory)
                .AddJsonFileWithSubstitution("test.json")
                .Build();

            // Assert
            Assert.Equal("SubstitutedValue", config["Database"]);
            Assert.Equal("8080", config["Port"]);
        }
        finally
        {
            Environment.SetEnvironmentVariable(testEnvVar, null);
        }
    }

    [Fact]
    public void AddJsonFileWithSubstitution_WithDefaultValue_UsesDefault()
    {
        // Arrange
        var nonExistentVar = $"NONEXISTENT_VAR_{Guid.NewGuid():N}";
        var jsonFile = CreateTestJsonFile("test.json", $@"{{
            ""Connection"": ""${{  {nonExistentVar}:-localhost:5432  }}"",
            ""Timeout"": ""30""
        }}");

        // Act
        var config = new ConfigurationBuilder()
            .SetBasePath(_testDirectory)
            .AddJsonFileWithSubstitution("test.json")
            .Build();

        // Assert
        Assert.Equal("localhost:5432", config["Connection"]);
        Assert.Equal("30", config["Timeout"]);
    }

    [Fact]
    public void AddJsonFileWithSubstitution_MissingVariableNoDefault_KeepsOriginal()
    {
        // Arrange
        var nonExistentVar = $"MISSING_VAR_{Guid.NewGuid():N}";
        var jsonFile = CreateTestJsonFile("test.json", $@"{{
            ""Value"": ""${{  {nonExistentVar}  }}""
        }}");

        // Act
        var config = new ConfigurationBuilder()
            .SetBasePath(_testDirectory)
            .AddJsonFileWithSubstitution("test.json")
            .Build();

        // Assert
        Assert.Equal($"${{  {nonExistentVar}  }}", config["Value"]);
    }

    [Fact]
    public void AddJsonFileWithSubstitution_OptionalFileMissing_DoesNotThrow()
    {
        // Act & Assert
        var exception = Record.Exception(() =>
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(_testDirectory)
                .AddJsonFileWithSubstitution("nonexistent.json", true)
                .Build();
        });

        Assert.Null(exception);
    }

    [Fact]
    public void AddJsonFileWithSubstitution_RequiredFileMissing_ThrowsException()
    {
        // Act & Assert
        Assert.Throws<FileNotFoundException>(() =>
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(_testDirectory)
                .AddJsonFileWithSubstitution("nonexistent.json")
                .Build();
        });
    }

    [Fact]
    public void AddJsonFileWithSubstitution_NestedVariables_SubstitutesCorrectly()
    {
        // Arrange
        var envVar1 = $"VAR1_{Guid.NewGuid():N}";
        var envVar2 = $"VAR2_{Guid.NewGuid():N}";
        Environment.SetEnvironmentVariable(envVar1, "Value1");
        Environment.SetEnvironmentVariable(envVar2, "Value2");

        try
        {
            var jsonFile = CreateTestJsonFile("test.json", $@"{{
                ""Config"": {{
                    ""Setting1"": ""${{  {envVar1}  }}"",
                    ""Setting2"": ""${{  {envVar2}  }}""
                }}
            }}");

            // Act
            var config = new ConfigurationBuilder()
                .SetBasePath(_testDirectory)
                .AddJsonFileWithSubstitution("test.json")
                .Build();

            // Assert
            Assert.Equal("Value1", config["Config:Setting1"]);
            Assert.Equal("Value2", config["Config:Setting2"]);
        }
        finally
        {
            Environment.SetEnvironmentVariable(envVar1, null);
            Environment.SetEnvironmentVariable(envVar2, null);
        }
    }

    [Fact]
    public void AddJsonFileWithSubstitution_MultipleVariablesInOneValue_SubstitutesAll()
    {
        // Arrange
        var envVar1 = $"PROTO_{Guid.NewGuid():N}";
        var envVar2 = $"HOST_{Guid.NewGuid():N}";
        Environment.SetEnvironmentVariable(envVar1, "https");
        Environment.SetEnvironmentVariable(envVar2, "example.com");

        try
        {
            var jsonFile = CreateTestJsonFile("test.json", $@"{{
                ""Url"": ""${{  {envVar1}  }}://${{  {envVar2}  }}/api""
            }}");

            // Act
            var config = new ConfigurationBuilder()
                .SetBasePath(_testDirectory)
                .AddJsonFileWithSubstitution("test.json")
                .Build();

            // Assert
            Assert.Equal("https://example.com/api", config["Url"]);
        }
        finally
        {
            Environment.SetEnvironmentVariable(envVar1, null);
            Environment.SetEnvironmentVariable(envVar2, null);
        }
    }

    [Fact]
    public void AddJsonFileWithSubstitution_EmptyJson_LoadsSuccessfully()
    {
        // Arrange
        var jsonFile = CreateTestJsonFile("empty.json", "{}");

        // Act
        var config = new ConfigurationBuilder()
            .SetBasePath(_testDirectory)
            .AddJsonFileWithSubstitution("empty.json")
            .Build();

        // Assert
        Assert.NotNull(config);
    }

    [Fact]
    public void AddJsonFileWithSubstitution_ComplexJson_LoadsCorrectly()
    {
        // Arrange
        var envVar = $"DB_PASS_{Guid.NewGuid():N}";
        Environment.SetEnvironmentVariable(envVar, "secret123");

        try
        {
            var jsonFile = CreateTestJsonFile("complex.json", $@"{{
                ""Logging"": {{
                    ""LogLevel"": {{
                        ""Default"": ""Information"",
                        ""Microsoft"": ""Warning""
                    }}
                }},
                ""ConnectionStrings"": {{
                    ""Default"": ""Server=localhost;Database=test;Password=${{  {envVar}  }}""
                }},
                ""Features"": [""Feature1"", ""Feature2""]
            }}");

            // Act
            var config = new ConfigurationBuilder()
                .SetBasePath(_testDirectory)
                .AddJsonFileWithSubstitution("complex.json")
                .Build();

            // Assert
            Assert.Equal("Information", config["Logging:LogLevel:Default"]);
            Assert.Equal("Warning", config["Logging:LogLevel:Microsoft"]);
            Assert.Contains("secret123", config["ConnectionStrings:Default"]);
            Assert.Equal("Feature1", config["Features:0"]);
        }
        finally
        {
            Environment.SetEnvironmentVariable(envVar, null);
        }
    }

    /// <summary>
    ///     Helper method to create a test JSON file
    /// </summary>
    private string CreateTestJsonFile(string fileName, string content)
    {
        var filePath = Path.Combine(_testDirectory, fileName);
        File.WriteAllText(filePath, content);
        _createdFiles.Add(filePath);
        return filePath;
    }
}
