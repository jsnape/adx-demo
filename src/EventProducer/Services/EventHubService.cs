using Azure.Messaging.EventHubs;
using Azure.Messaging.EventHubs.Producer;
using EventProducer.Configuration;
using EventProducer.Models;
using EventProducer.Services;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

namespace EventProducer.Services;

public class EventHubService
{
    private readonly EventHubProducerClient _producerClient;
    private readonly EventGeneratorService _eventGenerator;
    private readonly ILogger<EventHubService> _logger;
    private readonly EventGenerationConfiguration _config;

    public EventHubService(
        EventHubConfiguration eventHubConfig,
        EventGenerationConfiguration generationConfig,
        EventGeneratorService eventGenerator,
        ILogger<EventHubService> logger)
    {
        _producerClient = new EventHubProducerClient(eventHubConfig.ConnectionString, eventHubConfig.EventHubName);
        _eventGenerator = eventGenerator;
        _logger = logger;
        _config = generationConfig;
    }

    public async Task StartEventGenerationAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting event generation...");
        _logger.LogInformation($"Target rate: {_config.EventsPerSecond} events/second");
        _logger.LogInformation($"Batch size: {_config.BatchSize}");
        _logger.LogInformation($"Duration: {_config.RunDurationMinutes} minutes");

        var endTime = DateTime.UtcNow.AddMinutes(_config.RunDurationMinutes);
        var delayBetweenEvents = TimeSpan.FromMilliseconds(1000.0 / _config.EventsPerSecond);
        var eventsSent = 0;
        var batchesSent = 0;

        var eventBatch = new List<object>();

        while (DateTime.UtcNow < endTime && !cancellationToken.IsCancellationRequested)
        {
            try
            {
                // Generate mixed event types with realistic distribution
                var eventType = GetRandomEventType();
                object eventData = eventType switch
                {
                    "order" => _eventGenerator.GenerateOrderEvent(),
                    "user_activity" => _eventGenerator.GenerateUserActivityEvent(),
                    "payment" => _eventGenerator.GeneratePaymentEvent(),
                    _ => _eventGenerator.GenerateUserActivityEvent()
                };

                eventBatch.Add(eventData);

                // Send batch when it reaches the configured size
                if (eventBatch.Count >= _config.BatchSize)
                {
                    await SendEventBatchAsync(eventBatch);
                    eventsSent += eventBatch.Count;
                    batchesSent++;
                    eventBatch.Clear();

                    if (batchesSent % 10 == 0)
                    {
                        _logger.LogInformation($"Sent {eventsSent} events in {batchesSent} batches");
                    }
                }

                // Rate limiting
                if (_config.EnableRandomization)
                {
                    var jitter = TimeSpan.FromMilliseconds(Random.Shared.NextDouble() * delayBetweenEvents.TotalMilliseconds * 0.2);
                    await Task.Delay(delayBetweenEvents + jitter, cancellationToken);
                }
                else
                {
                    await Task.Delay(delayBetweenEvents, cancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Event generation cancelled");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating or sending events");
                await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
            }
        }

        // Send any remaining events in the batch
        if (eventBatch.Count > 0)
        {
            await SendEventBatchAsync(eventBatch);
            eventsSent += eventBatch.Count;
            batchesSent++;
        }

        _logger.LogInformation($"Event generation completed. Total events sent: {eventsSent} in {batchesSent} batches");
    }

    private async Task SendEventBatchAsync(List<object> events)
    {
        using var eventBatch = await _producerClient.CreateBatchAsync();

        foreach (var eventData in events)
        {
            var json = JsonSerializer.Serialize(eventData, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var eventDataBytes = Encoding.UTF8.GetBytes(json);
            var eventHubEvent = new EventData(eventDataBytes);

            // Add event type and table routing properties
            var (eventType, tableName) = eventData switch
            {
                OrderEvent => ("order", "Orders"),
                UserActivityEvent => ("user_activity", "UserActivity"),
                PaymentEvent => ("payment", "PaymentEvents"),
                _ => ("unknown", "RawEvents")
            };

            eventHubEvent.Properties["EventType"] = eventType;
            eventHubEvent.Properties["Table"] = tableName;

            if (!eventBatch.TryAdd(eventHubEvent))
            {
                _logger.LogWarning("Event batch is full, sending partial batch");
                break;
            }
        }

        if (eventBatch.Count > 0)
        {
            await _producerClient.SendAsync(eventBatch);
        }
    }

    private string GetRandomEventType()
    {
        // Realistic distribution: more user activity than orders/payments
        var rand = Random.Shared.NextDouble();
        return rand switch
        {
            < 0.6 => "user_activity",  // 60% user activity
            < 0.8 => "order",          // 20% orders
            _ => "payment"             // 20% payments
        };
    }

    public async ValueTask DisposeAsync()
    {
        await _producerClient.DisposeAsync();
    }
}
