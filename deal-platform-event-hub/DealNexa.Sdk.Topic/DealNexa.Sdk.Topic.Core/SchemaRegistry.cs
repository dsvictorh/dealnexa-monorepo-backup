using System.Reflection;
using System.Text.Json;

namespace DealNexa.Sdk.Topic.Core
{
    public class SchemaRegistry
    {
        private readonly Dictionary<string, Type?> _appRegistryMap;

        public SchemaRegistry(string schemaRegistryFile, bool verbose = false)
        {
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

            var schemaRegistryJson = File.ReadAllText(schemaRegistryFile);
            var schemaRegistry = JsonSerializer.Deserialize<Dictionary<string, object>>(schemaRegistryJson, SerializationConstants.JsonSerializerOptions) ?? throw new Exception("Schema registry file is not properly structured");
            var unregisteredSchemas = new List<string>();

            this._appRegistryMap = schemaRegistry.Select((schema) => new KeyValuePair<string, Type?>(schema.Key, null)).ToDictionary();
            this._appRegistryMap.Add(EventConstants.NO_SCHEMA_TYPE_JSON_KEY, EventConstants.NoSchemaType);
            foreach (var schema in appSchemas)
            {
                var jsonKey = SchemaRegistry.GetJsonKey(schema);
                if (!this._appRegistryMap.ContainsKey(jsonKey))
                {
                    unregisteredSchemas.Add(jsonKey);
                    continue;
                }

                this._appRegistryMap[jsonKey] = schema;
            }

            if (unregisteredSchemas.Count > 0)
            {
                if (verbose)
                {
                    foreach (var schema in unregisteredSchemas)
                    {
                        Console.WriteLine($"Schema '{schema}' is not registered on the environment's registry.");
                    }
                }

                throw new Exception($"{nameof(SchemaRegistry)} configuration error. Unregistered schemas exist in the application.");
            }

            if (verbose)
            {
                Console.WriteLine("Schema Registry Loaded:");
                foreach (var schema in this._appRegistryMap)
                {
                    Console.WriteLine($"Schema '{schema.Key}' class: {schema.Value?.FullName ?? "type unused by application (Unloaded for this process)"}.");
                }
                Console.WriteLine();
            }
        }

        public Type? GetSchemaType(string? schema)
        {
            if (!this._appRegistryMap.TryGetValue(schema ?? EventConstants.NO_SCHEMA_TYPE_JSON_KEY, out Type? type))
            {
                throw new Exception($"Schema '{schema}' is not registered on the environment's registry.");
            }

            return type;
        }

        public Dictionary<Type, string[]> GetAppConsumers(TopicRegistry topicRegistry, string[] consumerTopics)
        {
            return consumerTopics
                    .Select(ct => new KeyValuePair<string, string>(ct, topicRegistry.RegisteredTopics[ct].Schema ?? EventConstants.NO_SCHEMA_TYPE_JSON_KEY))
                    .GroupBy(ts => ts.Value)
                    .Select(g =>
                    {
                        var key = this.GetSchemaType(g.Key);
                        if (key == null)
                        {
                            Console.WriteLine($"WARNING: Consumer topics '[{string.Join(",", g.Select(ct => ct.Key))}]' ignored. Application does not have registered class for schema '{g.Key}'");
                        }

                        var value = g.Select((ct) => ct.Key).ToArray();
                        return new { key, value };
                    })
                    .Where(c => c.key != null)
                    .ToDictionary(c => c.key!, c => c.value);
        }

        public IEnumerable<Type> GetAppProducers(TopicRegistry topicRegistry, string[] producerTopics)
        {
            return producerTopics
                    .Select(ct => new KeyValuePair<string, string>(ct, topicRegistry.RegisteredTopics[ct].Schema ?? EventConstants.NO_SCHEMA_TYPE_JSON_KEY))
                    .GroupBy(ts => ts.Value)
                    .Select(g =>
                    {
                        var key = this.GetSchemaType(g.Key);
                        if (key == null)
                        {
                            Console.WriteLine($"WARNING: Producer topics '[{string.Join(",", g.Select(ct => ct.Key))}]' ignored. Application does not have registered class for schema '{g.Key}'");
                        }

                        return key;
                    })
                    .Where(p => p != null)!;
        }

        private static string GetJsonKey(Type type)
        {
            var name = type.Name;
            return char.ToLowerInvariant(name[0]) + name[1..];
        }
    }
}
