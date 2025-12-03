namespace DealNexa.Sdk.Topic.Core
{
   public class Payload
   {
      public string JsonConfigKey { get; }

      protected Payload()
      {
         this.JsonConfigKey = Payload.GetJsonConfigKey(GetType());
      }

      private static string GetJsonConfigKey(Type type)
      {
         var name = type.Name;
         return char.ToLowerInvariant(name[0]) + name[1..];
      }

   }
}
