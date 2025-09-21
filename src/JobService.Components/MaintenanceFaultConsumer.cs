namespace JobService.Components;

using System.Threading.Tasks;
using Contracts;
using MassTransit;
using Microsoft.Extensions.Logging;


public class MaintenanceFaultConsumer :
    IConsumer<Fault<PerformRegularlyScheduledMaintenance>>
{
    readonly ILogger<MaintenanceFaultConsumer> _logger;

    public MaintenanceFaultConsumer(ILogger<MaintenanceFaultConsumer> logger)
    {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<Fault<PerformRegularlyScheduledMaintenance>> context)
    {
        var isCompleteFailure = context.Message.Exceptions?.FirstOrDefault()?.ExceptionType == typeof(CompleteFailureException).FullName;
        _logger.LogInformation("CompleteFailure:" + isCompleteFailure);

        _logger.LogInformation("PerformRegularlyScheduledMaintenance faulted:" + context.Message.Exceptions?.FirstOrDefault()?.Message);

        await Task.Delay(2000);

        _logger.LogInformation("Fault for scheduled maintenance Finished");
    }
}