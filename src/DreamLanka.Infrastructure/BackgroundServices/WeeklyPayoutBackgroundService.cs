using DreamLanka.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DreamLanka.Infrastructure.BackgroundServices;

public class WeeklyPayoutBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<WeeklyPayoutBackgroundService> _logger;
    private readonly TimeSpan _checkInterval = TimeSpan.FromDays(7); // Run weekly

    public WeeklyPayoutBackgroundService(
        IServiceProvider serviceProvider,
        ILogger<WeeklyPayoutBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Weekly Payout Background Service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var payoutService = scope.ServiceProvider.GetRequiredService<IPayoutService>();

                _logger.LogInformation("Processing weekly payouts...");
                await payoutService.ProcessWeeklyPayoutsAsync();
                _logger.LogInformation("Weekly payouts processed successfully");

                // Wait for the next week
                await Task.Delay(_checkInterval, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing weekly payouts");
                // Wait 1 hour before retrying on error
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }
    }
}


