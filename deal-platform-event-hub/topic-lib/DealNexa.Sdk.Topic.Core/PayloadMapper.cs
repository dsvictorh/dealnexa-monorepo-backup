using System.Reflection;

namespace DealNexa.Sdk.Topic.Core
{
   public static class PayloadMapper
   {
      private static readonly Dictionary<string, Type> _map;

      static PayloadMapper()
      {
         var assembly = Assembly.GetExecutingAssembly();
         var payloadTypes = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && typeof(Payload).IsAssignableFrom(t));

         PayloadMapper._map = payloadTypes.ToDictionary(
             t => ((Payload)Activator.CreateInstance(t)!).JsonConfigKey,
             t => t
         );
      }

      public static Type GetPayloadType(string payload)
      {
         if (!PayloadMapper._map.TryGetValue(payload, out Type? type))
         {
            throw new Exception("Payload type is not registered in mapper");
         }

         return type!;
      }
   }
}
