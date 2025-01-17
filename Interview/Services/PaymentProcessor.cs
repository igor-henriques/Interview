using Interview.Models;

public sealed class PaymentProcessor
{    
    public void ProcessPayment(PaymentOrder paymentOrder)
    {
        if (paymentOrder.Type == PaymentType.CreditCard)
        {
            Console.WriteLine($"Processing credit card payment of {paymentOrder.Amount} using card {paymentOrder.Identifier}.");
        }
        else if (paymentOrder.Type == PaymentType.PayPal)
        {
            Console.WriteLine($"Processing PayPal payment of {paymentOrder.Amount} using email {paymentOrder.Identifier}.");
        }
        else if (paymentOrder.Type == PaymentType.Crypto)
        {
            Console.WriteLine($"Processing crypto payment of {paymentOrder.Amount} using wallet {paymentOrder.Identifier}.");
        }
        else
        {
            Console.WriteLine("Unsupported payment type.");
        }
    }
}
