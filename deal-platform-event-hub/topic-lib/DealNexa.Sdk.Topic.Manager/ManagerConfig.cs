namespace DealNexa.Sdk.Topic.Manager
{
   internal class ManagerConfig
   {
      public bool RecreateMode { get; set; }
      public short RecreateModeRetries { get; set; }
      public string BootstrapServers { get; set; } = null!;
   }
}
