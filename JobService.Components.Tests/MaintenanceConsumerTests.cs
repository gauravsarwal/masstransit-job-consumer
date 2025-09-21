using System;
using JobService.Components;
using JobService.Contracts;
using MassTransit;
using MassTransit.Contracts.JobService;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using System.Threading.Tasks;

namespace JobService.Components.Tests
{
    public class MaintenanceConsumerJobTests
    {
        [Fact]
        public async Task Should_complete_the_maintenance_job()
        {
            // ... rest of your code ...

            await using var provider = new ServiceCollection()
                .AddMassTransitTestHarness(x =>
                {
                    x.SetKebabCaseEndpointNameFormatter();
                    x.AddConsumer<MaintenanceConsumer>()
                        .Endpoint(e => e.Name = "maintenance-job");
                    x.AddJobSagaStateMachines();
                    x.SetInMemorySagaRepositoryProvider();
                    x.UsingInMemory((context, cfg) =>
                    {
                        cfg.UseDelayedMessageScheduler();
                        cfg.ConfigureEndpoints(context);
                    });
                })
                .BuildServiceProvider(true); // Remove the 'true' argument, use parameterless overload

            var harness = await provider.StartTestHarness();
            try
            {
                var jobId = NewId.NextGuid();
                var client = harness.GetRequestClient<SubmitJob<PerformRegularlyScheduledMaintenance>>();
                var responseJobId = await client.SubmitJob(jobId, new PerformRegularlyScheduledMaintenance());

                Assert.Equal(jobId, responseJobId);
                Assert.True(await harness.Published.Any<JobSubmitted>());
                Assert.True(await harness.Published.Any<JobStarted>());
                Assert.True(await harness.Published.Any<JobStarted<PerformRegularlyScheduledMaintenance>>());
                Assert.True(await harness.Published.Any<JobCompleted>());
                Assert.True(await harness.Published.Any<JobCompleted<PerformRegularlyScheduledMaintenance>>());
            }
            finally
            {
                await harness.Stop();
            }
        }
    }
}
