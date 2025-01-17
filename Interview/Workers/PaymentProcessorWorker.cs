using Interview.Models;
using Interview.Services;
using Microsoft.Extensions.Hosting;

namespace Interview.Workers;

public sealed class PaymentProcessorWorker : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var paymentOrder = GeneratePaymentOrder();
        var paymentProcesor = new PaymentProcessor();

        paymentProcesor.ProcessPayment(paymentOrder);

        return Task.CompletedTask;
    }

    private static PaymentOrder GeneratePaymentOrder()
    {
        return new PaymentOrder(PaymentType.CreditCard, 100, "12345678901234567");       
    }
}
