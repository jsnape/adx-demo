# EventProducer Configuration

## Setup Instructions

1. Copy `appsettings.json` to `appsettings.Development.json`
2. Update `appsettings.Development.json` with your actual Azure connection strings:

```json
{
  "Kusto": {
    "ClusterUri": "https://YOUR_CLUSTER.REGION.kusto.windows.net",
    "DatabaseName": "EcommerceAnalytics"
  },
  "EventHub": {
    "EventHubName": "ecommerce-events",
    "ConnectionString": "Endpoint=sb://YOUR_NAMESPACE.servicebus.windows.net/;SharedAccessKeyName=YOUR_POLICY;SharedAccessKey=YOUR_KEY"
  }
}
```

3. The `appsettings.Development.json` file is gitignored and contains your actual connection strings
4. The `appsettings.json` file contains placeholder values safe for version control

## Configuration Values

- **Kusto.ClusterUri**: Your ADX cluster endpoint from Azure Portal
- **Kusto.DatabaseName**: The database name (EcommerceAnalytics)
- **EventHub.ConnectionString**: Event Hub connection string from Azure Portal
- **EventGeneration**: Controls event generation rate and duration
