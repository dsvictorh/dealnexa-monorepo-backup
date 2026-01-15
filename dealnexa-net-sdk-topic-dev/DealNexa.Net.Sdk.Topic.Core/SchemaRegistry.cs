using Microsoft.Extensions.Logging;
using System.Reflection;
using System.Text.Json;

namespace DealNexa.Net.Sdk.Topic.Core
{
    /// <summary>
    /// Loaded registered schemas based on global json configuration files.
    /// </summary>
    /// <exception cref="Exception">
    /// Thrown when AppDomain classes that inherit from <see cref="Schema"/> have a JSON key not present in the registry config file.
    /// </exception>
    /// <exception cref="Exception">
    /// Thrown when JSON registry file is not correctly structured as <see cref="Dictionary{string, object}" />
    /// </exception>
    public class SchemaRegistry
    {
        private readonly TopicRegistry _topicRegistry;
        private readonly Dictionary<string, Type?> _appRegistryMap;
        private readonly ILogger? _logger;

        /// <param name="topicRegistry">Topic registry object with information about the availables topics.</param>
        /// <param name="schemaRegistryFile">Path to the JSON file containing registered schemas.</param>
        /// <param name="logger">Optional logger for diagnostic output. If set the registry will act in "verbose" mode.</param>
        public SchemaRegistry(TopicRegistry topicRegistry, string schemaRegistryFile, ILogger? logger = null)
        {
            this._topicRegistry = topicRegistry;
            this._logger = logger;

            // Collect all classes in the current AppDomain that inherit from Schema
            var appSchemas = AppDomain.CurrentDomain.GetAssemblies()
             .SelectMany(a =>
             {
                 try
                 {
                     return a.GetTypes();
                 }
                 catch (ReflectionTypeLoadException ex)
                 {
                     // Some assemblies may not fully load; filter out nulls
                     return ex.Types.Where(t => t != null).Cast<Type>()!;
                 }
             })
             .Where(t => t.IsClass && !t.IsAbstract && typeof(Schema).IsAssignableFrom(t))
             .ToList();

            // Read and deserialize the schema registry JSON file.
            var schemaRegistryJson = File.ReadAllText(schemaRegistryFile);
            var schemaRegistry = JsonSerializer.Deserialize<Dictionary<string, object>>(
                schemaRegistryJson,
                Serialization.JsonSerializerOptions
            ) ?? throw new Exception("Schema registry file is not properly structured");

            var unregisteredSchemas = new List<string>();

            // Initialize registry map with JSON keys and null.
            this._appRegistryMap = schemaRegistry
                .Select((schema) => new KeyValuePair<string, Type?>(schema.Key, null))
                .ToDictionary();

            // Add a special entry for "no schema" type.
            this._appRegistryMap.Add(EventTypes.NO_PAYLOAD_TYPE_JSON_KEY, EventTypes.NoPayload);

            // Match application schema classes to registry keys
            foreach (var schema in appSchemas)
            {
                // If schema class is not registered in the registry file, add to unregistered list
                var jsonKey = SchemaRegistry.GetJsonKey(schema);
                if (!this._appRegistryMap.ContainsKey(jsonKey))
                {
                    unregisteredSchemas.Add(jsonKey);
                    continue;
                }

                this._appRegistryMap[jsonKey] = schema;
            }

            // If unregistered schemas exist, log them and throw an exception
            if (unregisteredSchemas.Count > 0)
            {
                foreach (var schema in unregisteredSchemas)
                {
                    this._logger?.LogError(
                        "Schema '{schema}' is not registered on the environment's registry.",
                        schema
                    );
                }

                throw new Exception($"{nameof(SchemaRegistry)} configuration error. Unregistered schemas exist in the application.");
            }

            // Print loaded registry
            this._logger?.LogInformation("Schema Registry Loaded:");
            foreach (var schema in this._appRegistryMap)
            {
                this._logger?.LogInformation(
                    "Schema '{key}' class: {fullName}.",
                    schema.Key,
                    schema.Value?.FullName ?? "type unused by application (Unloaded for this process)"
                );
            }
        }

        /// <summary>
        /// Retrieves the .NET Type associated with a given schema key.
        /// </summary>
        /// <param name="schema">Schema key (or null for default no-schema key).</param>
        /// <returns>The mapped Type, or null if not found.</returns>
        /// <exception cref="Exception">
        /// Thrown when <paramref name="schema"/> string is not a registered schema.
        /// </exception>
        public Type? GetSchemaType(string? schema)
        {
            if (!this._appRegistryMap.TryGetValue(schema ?? EventTypes.NO_PAYLOAD_TYPE_JSON_KEY, out Type? type))
            {
                throw new Exception($"Schema '{schema}' is not registered on the environment's registry.");
            }

            return type;
        }

        /// <summary>
        /// Groups consumer topics by schema and returns a mapping of schema Types to topics.
        /// </summary>
        /// <param name="topicRegistry">Loaded topic registry to get schema configured on topics.</param>
        /// <param name="consumerTopics">Consumer topic names to get Types from.</param>
        /// <returns>Dictionary mapping schema Types to topics to be used by consumers.</returns>
        public Dictionary<Type, string[]> GetAppConsumers(string[] consumerTopics)
        {
            return consumerTopics
                    .Select(ct => new KeyValuePair<string, string>(
                        ct,
                        this._topicRegistry.RegisteredTopics[ct].Schema ?? EventTypes.NO_PAYLOAD_TYPE_JSON_KEY))
                    .GroupBy(ts => ts.Value)
                    .Select(g =>
                    {
                        var key = this.GetSchemaType(g.Key);

                        // Warns for topics that have an existing schema but the current AppDomain does not have a .NET Type definition for it.
                        if (key == null)
                        {
                            this._logger?.LogWarning(
                                "Consumer topics '[{topics}]' ignored. Application does not have registered class for schema '{key}'",
                                string.Join(",", g.Select(ct => ct.Key)),
                                g.Key
                            );
                        }

                        var value = g.Select((ct) => ct.Key).ToArray();
                        return new { key, value };
                    })
                    .Where(c => c.key != null)
                    .ToDictionary(c => c.key!, c => c.value);
        }

        /// <summary>
        //// Groups producer topics by schema and returns a list schema Types present in those topics.
        /// </summary>
        /// <param name="topicRegistry">Loaded topic registry to get schema configured on topics.</param>
        /// <param name="consumerTopics">Producer topic names to get Types from.</param>
        /// <returns>Enumerable of schema Types to be used by producers.</returns>
        public IEnumerable<Type> GetAppProducers(string[] producerTopics)
        {
            return producerTopics
                    .Select(ct => new KeyValuePair<string, string>(
                        ct,
                        this._topicRegistry.RegisteredTopics[ct].Schema ?? EventTypes.NO_PAYLOAD_TYPE_JSON_KEY))
                    .GroupBy(ts => ts.Value)
                    .Select(g =>
                    {
                        var key = this.GetSchemaType(g.Key);

                        // Warns for topics that have an existing schema but the current AppDomain does not have a .NET Type definition for it.
                        if (key == null)
                        {
                            this._logger?.LogWarning(
                                "Producer topics '[{topics}]' ignored. Application does not have registered class for schema '{key}'",
                                string.Join(",", g.Select(ct => ct.Key)),
                                g.Key
                            );
                        }

                        return key;
                    })
                    .Where(p => p != null)!;
        }

        /// <summary>
        /// Generates the JSON key for a given Type by lowercasing the first character of the class name.
        /// Example: "MySchema" -> "mySchema".
        /// </summary>
        /// <param name="type">Type to generate the key from.</param>
        /// <returns>JSON key string.</returns>
        private static string GetJsonKey(Type type)
        {
            var name = type.Name;
            return char.ToLowerInvariant(name[0]) + name[1..];
        }
    }
}
