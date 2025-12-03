using EventProducer.Configuration;
using EventProducer.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace EventProducer;

public class Program
{
    public static async Task Main(string[] args)
    {
        // Build configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables()
            .AddCommandLine(args)
            .Build();

        // Build host
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                // Configuration
                services.Configure<EventHubConfiguration>(configuration.GetSection("EventHub"));
                services.Configure<KustoConfiguration>(configuration.GetSection("Kusto"));
                services.Configure<EventGenerationConfiguration>(configuration.GetSection("EventGeneration"));

                // Services
                services.AddSingleton<EventGeneratorService>();
                services.AddSingleton(provider =>
                {
                    var eventHubConfig = configuration.GetSection("EventHub").Get<EventHubConfiguration>()!;
                    var generationConfig = configuration.GetSection("EventGeneration").Get<EventGenerationConfiguration>()!;
                    var eventGenerator = provider.GetRequiredService<EventGeneratorService>();
                    var logger = provider.GetRequiredService<ILogger<EventHubService>>();
                    
                    return new EventHubService(eventHubConfig, generationConfig, eventGenerator, logger);
                });

                // Hosted service
                services.AddHostedService<EventProducerHostedService>();
            })
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddConsole();
                logging.SetMinimumLevel(LogLevel.Information);
            })
            .Build();

        try
        {
            await host.RunAsync();
        }
        catch (Exception ex)
        {
            var logger = host.Services.GetService<ILogger<Program>>();
            logger?.LogCritical(ex, "Application terminated unexpectedly");
            throw;
        }
    }
}

public class EventProducerHostedService : BackgroundService
{
    private readonly EventHubService _eventHubService;
    private readonly ILogger<EventProducerHostedService> _logger;
    private readonly IHostApplicationLifetime _appLifetime;

    public EventProducerHostedService(
        EventHubService eventHubService,
        ILogger<EventProducerHostedService> logger,
        IHostApplicationLifetime appLifetime)
    {
        _eventHubService = eventHubService;
        _logger = logger;
        _appLifetime = appLifetime;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("ADX E-commerce Demo Event Producer starting...");

        try
        {
            await _eventHubService.StartEventGenerationAsync(stoppingToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Event generation was cancelled");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during event generation");
        }
        finally
        {
            await _eventHubService.DisposeAsync();
            _logger.LogInformation("Event Producer stopped");
            _appLifetime.StopApplication();
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Event Producer stopping...");
        await base.StopAsync(cancellationToken);
    }
}
