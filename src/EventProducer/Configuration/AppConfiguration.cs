namespace EventProducer.Configuration;

public class EventHubConfiguration
{
    public string ConnectionString { get; set; } = "";
    public string EventHubName { get; set; } = "";
}

public class KustoConfiguration
{
    public string ClusterUri { get; set; } = "";
    public string DatabaseName { get; set; } = "";
}

public class EventGenerationConfiguration
{
    public int EventsPerSecond { get; set; } = 10;
    public int BatchSize { get; set; } = 100;
    public int RunDurationMinutes { get; set; } = 60;
    public bool EnableRandomization { get; set; } = true;
}