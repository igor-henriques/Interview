namespace Interview.Models;

public sealed record PaymentOrder(PaymentType Type, decimal Amount, string Identifier);
