using Interview.Models;
using Interview.Services;
using Microsoft.Extensions.Hosting;

namespace Interview.Workers;

public sealed class PaymentProcessorWorker : BackgroundService
{
    private readonly IFireAndForgetProcessor _fireAndForgetProcessor;
    private readonly ICorrelationIdProvider _correlationIdProvider;

    public PaymentProcessorWorker(ICorrelationIdProvider correlationIdProvider, IFireAndForgetProcessor fireAndForgetProcessor)
    {
        _correlationIdProvider = correlationIdProvider;
        _fireAndForgetProcessor = fireAndForgetProcessor;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var correlationId = _correlationIdProvider.GetCorrelationId();
        var correlationId2 = _correlationIdProvider.GetCorrelationId();

        Console.WriteLine(correlationId);
        Console.WriteLine(correlationId2);

        _fireAndForgetProcessor.Orchestrate();

        //var paymentOrder = GeneratePaymentOrder();
        //var paymentProcesor = new PaymentProcessor();

        //paymentProcesor.ProcessPayment(paymentOrder);

        return Task.CompletedTask;
    }

    private static PaymentOrder GeneratePaymentOrder()
    {
        return new PaymentOrder(PaymentType.CreditCard, 100, "12345678901234567");       
    }
}
