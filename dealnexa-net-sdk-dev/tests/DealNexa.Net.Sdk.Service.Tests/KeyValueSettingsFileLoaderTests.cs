using DealNexa.Net.Sdk.Service.Configuration.Provider;
using Microsoft.Extensions.Configuration;
using Xunit.Abstractions;

namespace DealNexa.Net.Sdk.Service.Tests;

/// <summary>
///     Unit tests for the KeyValueSettingsFileLoader class
/// </summary>
public class KeyValueSettingsFileLoaderTests : IDisposable
{
    private readonly List<string> _createdFiles;
    private readonly ITestOutputHelper _output;
    private readonly string _testDirectory;

    public KeyValueSettingsFileLoaderTests(ITestOutputHelper output)
    {
        _output = output;
        _testDirectory = Path.Combine(Path.GetTempPath(), $"KeyValueSettingsFileLoaderTests_{Guid.NewGuid()}");
        Directory.CreateDirectory(_testDirectory);
        _createdFiles = new List<string>();
    }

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
    public void LoadAndBuildConfiguration_BasicKeyValue_LoadsSuccessfully()
    {
        // Arrange
        var envFile = CreateTestEnvFile("test.env", @"
KEY1=value1
KEY2=value2
NUMBER=42
");

        // Act
        var loader = new KeyValueSettingsFileLoader(envFile);
        var config = loader.LoadAndBuildConfiguration(false);

        // Assert
        Assert.Equal("value1", config["KEY1"]);
        Assert.Equal("value2", config["KEY2"]);
        Assert.Equal("42", config["NUMBER"]);
    }

    [Fact]
    public void LoadAndBuildConfiguration_WithComments_SkipsComments()
    {
        // Arrange
        var envFile = CreateTestEnvFile("test.env", @"
# This is a comment
KEY1=value1
# Another comment
KEY2=value2
");

        // Act
        var loader = new KeyValueSettingsFileLoader(envFile);
        var config = loader.LoadAndBuildConfiguration(false);

        // Assert
        Assert.Equal("value1", config["KEY1"]);
        Assert.Equal("value2", config["KEY2"]);
    }

    [Fact]
    public void LoadAndBuildConfiguration_WithEmptyLines_HandlesCorrectly()
    {
        // Arrange
        var envFile = CreateTestEnvFile("test.env", @"
KEY1=value1

KEY2=value2

");

        // Act
        var loader = new KeyValueSettingsFileLoader(envFile);
        var config = loader.LoadAndBuildConfiguration(false);

        // Assert
        Assert.Equal("value1", config["KEY1"]);
        Assert.Equal("value2", config["KEY2"]);
    }

    [Fact]
    public void LoadAndBuildConfiguration_QuotedValues_RemovesQuotes()
    {
        // Arrange
        var envFile = CreateTestEnvFile("test.env", @"
KEY1=""quoted value""
KEY2='single quoted'
KEY3=unquoted
");

        // Act
        var loader = new KeyValueSettingsFileLoader(envFile);
        var config = loader.LoadAndBuildConfiguration(false);

        // Assert
        Assert.Equal("quoted value", config["KEY1"]);
        Assert.Equal("single quoted", config["KEY2"]);
        Assert.Equal("unquoted", config["KEY3"]);
    }

    [Fact]
    public void LoadAndBuildConfiguration_MultiLineQuoted_HandlesCorrectly()
    {
        // Arrange
        var envFile = CreateTestEnvFile("test.env", @"
PRIVATE_KEY=""-----BEGIN RSA PRIVATE KEY-----
MIIEpAIBAAKCAQEA
-----END RSA PRIVATE KEY-----""
KEY2=normal
");

        // Act
        var loader = new KeyValueSettingsFileLoader(envFile);
        var config = loader.LoadAndBuildConfiguration(false);

        // Assert
        Assert.Contains("BEGIN RSA PRIVATE KEY", config["PRIVATE_KEY"]);
        Assert.Contains("END RSA PRIVATE KEY", config["PRIVATE_KEY"]);
        Assert.Contains("\n", config["PRIVATE_KEY"]);
        Assert.Equal("normal", config["KEY2"]);
    }

    [Fact]
    public void LoadAndBuildConfiguration_EscapedCharacters_ProcessesCorrectly()
    {
        // Arrange
        var envFile = CreateTestEnvFile("test.env", @"
MESSAGE=Hello\nWorld
PATH=C:\\Users\\Test
TAB=Item1\tItem2
BACKSLASH=Test\\Value
");

        // Act
        var loader = new KeyValueSettingsFileLoader(envFile);
        var config = loader.LoadAndBuildConfiguration(false);

        // Assert
        Assert.Contains("\n", config["MESSAGE"]);
        Assert.Contains("\\", config["PATH"]);
        Assert.Contains("\t", config["TAB"]);
        Assert.Contains("\\", config["BACKSLASH"]);
    }

    [Fact]
    public void LoadAndBuildConfiguration_EscapedCharactersInQuoted_ProcessesCorrectly()
    {
        // Arrange
        var envFile = CreateTestEnvFile("test.env", @"
MESSAGE=""Line1\nLine2""
QUOTE=""He said \""Hello\""""
");

        // Act
        var loader = new KeyValueSettingsFileLoader(envFile);
        var config = loader.LoadAndBuildConfiguration(false);

        // Assert
        Assert.Contains("\n", config["MESSAGE"]);
        Assert.Contains("\"", config["QUOTE"]);
    }

    [Fact]
    public void LoadAndBuildConfiguration_SpacesInValues_PreservesSpaces()
    {
        // Arrange
        var envFile = CreateTestEnvFile("test.env", @"
MESSAGE=Hello World
TITLE=My Application Title
");

        // Act
        var loader = new KeyValueSettingsFileLoader(envFile);
        var config = loader.LoadAndBuildConfiguration(false);

        // Assert
        Assert.Equal("Hello World", config["MESSAGE"]);
        Assert.Equal("My Application Title", config["TITLE"]);
    }

    [Fact]
    public void LoadAndBuildConfiguration_InlineComments_IgnoresComments()
    {
        // Arrange
        var envFile = CreateTestEnvFile("test.env", @"
KEY1=value1 # this is a comment
KEY2=value2# another comment
");

        // Act
        var loader = new KeyValueSettingsFileLoader(envFile);
        var config = loader.LoadAndBuildConfiguration(false);

        // Assert
        Assert.Equal("value1", config["KEY1"]);
        Assert.Equal("value2", config["KEY2"]);
    }

    [Fact]
    public void LoadAndBuildConfiguration_VariableExpansion_ExpandsFromFile()
    {
        // Arrange
        var envFile = CreateTestEnvFile("test.env", @"
BASE_URL=http://localhost:8080
API_URL=${BASE_URL}/api
DB_URL=${BASE_URL}/database
");

        // Act
        var loader = new KeyValueSettingsFileLoader(envFile);
        var config = loader.LoadAndBuildConfiguration(false);

        // Assert
        Assert.Equal("http://localhost:8080", config["BASE_URL"]);
        Assert.Equal("http://localhost:8080/api", config["API_URL"]);
        Assert.Equal("http://localhost:8080/database", config["DB_URL"]);
    }

    [Fact]
    public void LoadAndBuildConfiguration_VariableExpansion_WithEnvironmentVariable()
    {
        // Arrange
        var envVar = $"TEST_PORT_{Guid.NewGuid():N}";
        Environment.SetEnvironmentVariable(envVar, "9000");

        try
        {
            var envFile = CreateTestEnvFile("test.env", $@"
SERVER_PORT=${{{envVar}}}
API_URL=http://localhost:${{{envVar}}}/api
");

            // Act
            var loader = new KeyValueSettingsFileLoader(envFile);
            var config = loader.LoadAndBuildConfiguration(false);

            // Assert
            Assert.Equal("9000", config["SERVER_PORT"]);
            Assert.Equal("http://localhost:9000/api", config["API_URL"]);
        }
        finally
        {
            Environment.SetEnvironmentVariable(envVar, null);
        }
    }

    [Fact]
    public void LoadAndBuildConfiguration_VariableExpansion_WithDefault()
    {
        // Arrange
        var envFile = CreateTestEnvFile("test.env", @"
PORT=${NONEXISTENT_PORT:-3000}
HOST=${NONEXISTENT_HOST:-localhost}
");

        // Act
        var loader = new KeyValueSettingsFileLoader(envFile);
        var config = loader.LoadAndBuildConfiguration(false);

        // Assert
        Assert.Equal("3000", config["PORT"]);
        Assert.Equal("localhost", config["HOST"]);
    }

    [Fact]
    public void LoadAndBuildConfiguration_VariableExpansion_Chained()
    {
        // Arrange
        var envFile = CreateTestEnvFile("test.env", @"
PROTOCOL=https
DOMAIN=example.com
BASE_URL=${PROTOCOL}://${DOMAIN}
API_URL=${BASE_URL}/api
");

        // Act
        var loader = new KeyValueSettingsFileLoader(envFile);
        var config = loader.LoadAndBuildConfiguration(false);

        // Assert
        Assert.Equal("https://example.com", config["BASE_URL"]);
        Assert.Equal("https://example.com/api", config["API_URL"]);
    }

    [Fact]
    public void LoadAndBuildConfiguration_VariableExpansion_PrioritizesFileOverEnv()
    {
        // Arrange
        var envVar = $"TEST_VAR_{Guid.NewGuid():N}";
        Environment.SetEnvironmentVariable(envVar, "env_value");

        try
        {
            var envFile = CreateTestEnvFile("test.env", $@"
{envVar}=file_value
RESULT=${{{envVar}}}
");

            // Act
            var loader = new KeyValueSettingsFileLoader(envFile);
            var config = loader.LoadAndBuildConfiguration(false);

            // Assert - file value should be used
            Assert.Equal("file_value", config[envVar]);
            Assert.Equal("file_value", config["RESULT"]);
        }
        finally
        {
            Environment.SetEnvironmentVariable(envVar, null);
        }
    }

    [Fact]
    public void LoadAndBuildConfiguration_OptionalFileMissing_DoesNotThrow()
    {
        // Arrange
        var nonExistentFile = Path.Combine(_testDirectory, "nonexistent.env");

        // Act & Assert
        var exception = Record.Exception(() =>
        {
            var loader = new KeyValueSettingsFileLoader(nonExistentFile);
            var config = loader.LoadAndBuildConfiguration(false);
        });

        Assert.Null(exception);
    }

    [Fact]
    public void LoadAndBuildConfiguration_RequiredFileMissing_ThrowsException()
    {
        // Arrange
        var nonExistentFile = Path.Combine(_testDirectory, "nonexistent.env");

        // Act & Assert
        Assert.Throws<FileNotFoundException>(() =>
        {
            var loader = new KeyValueSettingsFileLoader(nonExistentFile, false);
            var config = loader.LoadAndBuildConfiguration(false);
        });
    }

    [Fact]
    public void LoadAndBuildConfiguration_WithEnvironmentVariablesEnabled_IncludesEnvVars()
    {
        // Arrange
        var envVar = $"TEST_VAR_{Guid.NewGuid():N}";
        Environment.SetEnvironmentVariable(envVar, "env_value");

        try
        {
            var envFile = CreateTestEnvFile("test.env", "FILE_KEY=file_value");

            // Act
            var loader = new KeyValueSettingsFileLoader(envFile);
            var config = loader.LoadAndBuildConfiguration();

            // Assert
            Assert.Equal("file_value", config["FILE_KEY"]);
            Assert.Equal("env_value", config[envVar]);
        }
        finally
        {
            Environment.SetEnvironmentVariable(envVar, null);
        }
    }

    [Fact]
    public void ExtendConfiguration_AddsToExistingConfig()
    {
        // Arrange
        var existingConfig = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "ExistingKey", "ExistingValue" }
            })
            .Build();

        var envFile = CreateTestEnvFile("test.env", "NEW_KEY=new_value");

        // Act
        var loader = new KeyValueSettingsFileLoader(envFile);
        var extendedConfig = loader.ExtendConfiguration(existingConfig, false);

        // Assert
        Assert.Equal("ExistingValue", extendedConfig["ExistingKey"]);
        Assert.Equal("new_value", extendedConfig["NEW_KEY"]);
    }

    [Fact]
    public void ExtendConfiguration_OverridesExistingKeys()
    {
        // Arrange
        var existingConfig = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "KEY1", "old_value" },
                { "KEY2", "keep_value" }
            })
            .Build();

        var envFile = CreateTestEnvFile("test.env", "KEY1=new_value");

        // Act
        var loader = new KeyValueSettingsFileLoader(envFile);
        var extendedConfig = loader.ExtendConfiguration(existingConfig, false);

        // Assert
        Assert.Equal("new_value", extendedConfig["KEY1"]);
        Assert.Equal("keep_value", extendedConfig["KEY2"]);
    }

    [Fact]
    public void LoadAndBuildConfiguration_CustomCommentPrefix_UsesCustomPrefix()
    {
        // Arrange
        var envFile = CreateTestEnvFile("test.properties", @"
; This is a comment with semicolon
KEY1=value1
; Another comment
KEY2=value2
");

        // Act
        var loader = new KeyValueSettingsFileLoader(envFile, commentPrefix: ';');
        var config = loader.LoadAndBuildConfiguration(false);

        // Assert
        Assert.Equal("value1", config["KEY1"]);
        Assert.Equal("value2", config["KEY2"]);
    }

    [Fact]
    public void LoadAndBuildConfiguration_EmptyFile_LoadsSuccessfully()
    {
        // Arrange
        var envFile = CreateTestEnvFile("empty.env", "");

        // Act
        var loader = new KeyValueSettingsFileLoader(envFile);
        var config = loader.LoadAndBuildConfiguration(false);

        // Assert
        Assert.NotNull(config);
    }

    [Fact]
    public void LoadAndBuildConfiguration_InvalidLines_SkipsThem()
    {
        // Arrange
        var envFile = CreateTestEnvFile("test.env", @"
KEY1=value1
invalid line without equals
=value without key
KEY2=value2
");

        // Act
        var loader = new KeyValueSettingsFileLoader(envFile);
        var config = loader.LoadAndBuildConfiguration(false);

        // Assert
        Assert.Equal("value1", config["KEY1"]);
        Assert.Equal("value2", config["KEY2"]);
    }

    /// <summary>
    ///     Helper method to create a test environment file
    /// </summary>
    private string CreateTestEnvFile(string fileName, string content)
    {
        var filePath = Path.Combine(_testDirectory, fileName);
        File.WriteAllText(filePath, content);
        _createdFiles.Add(filePath);
        return filePath;
    }
}
