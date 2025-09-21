namespace JobService.Components;

using System;
using Contracts;
using MassTransit;


public class MaintenanceConsumerDefinition :
    ConsumerDefinition<MaintenanceConsumer>
{
    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<MaintenanceConsumer> consumerConfigurator, IRegistrationContext context)
    {
        consumerConfigurator.Options<JobOptions<PerformRegularlyScheduledMaintenance>>(options => options
            .SetRetry(r => r.Interval(2, TimeSpan.FromSeconds(15)))
            .SetJobTimeout(TimeSpan.FromMinutes(10))
            .SetConcurrentJobLimit(5));
          //  .SetJobTypeProperties(x => x.Set("DistributionStrategy", "DataCenter"))
          //  .SetInstanceProperties(x => x.Set("DataCenter", Environment.GetEnvironmentVariable("DATA_CENTER"))));
    }
}