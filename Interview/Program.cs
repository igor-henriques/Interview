using Interview.Services;
using Interview.Workers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

await Host.CreateDefaultBuilder(args)
    .ConfigureServices((hostContext, services) =>
    {
        services.AddSingleton<IFireAndForgetProcessor, FireAndForgetProcessor>();
        services.AddScoped<ICorrelationIdProvider, CorrelationIdProvider>();
        services.AddHostedService<PaymentProcessorWorker>();
    })
    .Build()
    .RunAsync();
