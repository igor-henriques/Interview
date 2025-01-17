using Microsoft.Extensions.DependencyInjection;

namespace Interview.Services;

public class FireAndForgetProcessor : IFireAndForgetProcessor
{
    private readonly IServiceProvider _serviceProvider;

    public FireAndForgetProcessor(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void Orchestrate()
    {
        var correlationIdProvider = _serviceProvider.GetRequiredService<ICorrelationIdProvider>();

        // CODE

        var correlationId = correlationIdProvider.GetCorrelationId();

        Console.WriteLine(correlationId);
    }
}
