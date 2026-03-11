namespace BusinessLayer.Results
{
    public class HealthResult
    {
        public string Status { get; set; } = "pass";
        public string? Version { get; set; }
        public string? Runtime { get; set; }
        public Dictionary<string, HealthCheckItemResult> Checks { get; set; } = new();
    }

    public class HealthCheckItemResult
    {
        public string Status { get; set; } = "pass";
        public int? ResponseTimeMs { get; set; }
    }
}
