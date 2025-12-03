namespace DealNexa.Sdk.Topic.Core
{
   public class Event<T> : Event where T : Payload
   {
      public T Payload { get; }

      internal Event(T payload) : base()
      {
         Payload = payload;
      }

      internal Event(Guid correlationId, T payload) : base(correlationId)
      {
         Payload = payload;
      }
   }

   public class Event
   {
      public Guid? CorrelationId { get; }

      protected Event()
      {
         this.CorrelationId = Guid.NewGuid();
      }

      protected Event(Guid correlationId)
      {
         this.CorrelationId = correlationId;
      }

      public static Event StartCorrelation()
      {
         return new Event();
      }

      public static Event ChainCorrelation(Guid correlationId)
      {
         return new Event(correlationId);
      }

      public static Event<T> StartCorrelation<T>(T payload) where T : Payload
      {
         return new Event<T>(payload);
      }

      public static Event<T> ChainCorrelation<T>(Guid correlationId, T payload) where T : Payload
      {
         return new Event<T>(correlationId, payload);
      }
   }
}
