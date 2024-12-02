var paymentProcesor = new PaymentProcessor();
paymentProcesor.ProcessPayment(PaymentType.CreditCard, 10, "MASTERCARD FINAL 1234");

public sealed class PaymentProcessor
{
    public void ProcessPayment(PaymentType paymentType, decimal amount, string identifier)
    {
        Console.WriteLine($"Processing credit card payment of {amount} using card {identifier}.");

        if (paymentType == PaymentType.CreditCard)
        {
            Console.WriteLine($"Processing credit card payment of {amount} using card {identifier}.");
        }
        else if (paymentType == PaymentType.PayPal)
        {
            Console.WriteLine($"Processing PayPal payment of {amount} using email {identifier}.");
        }
        else if (paymentType == PaymentType.Crypto)
        {
            Console.WriteLine($"Processing crypto payment of {amount} using wallet {identifier}.");
        }
        else
        {
            Console.WriteLine("Unsupported payment type.");
        }
    }
}


public enum PaymentType
{
    CreditCard,
    PayPal,
    Crypto
}