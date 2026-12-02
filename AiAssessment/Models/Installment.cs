namespace AiAssessment.Models;

public sealed record Installment(int Number, decimal Amount, DateOnly DueDate);
