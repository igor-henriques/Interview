namespace AiAssessment.Models;

public sealed record Order(int Id, decimal Total, int InstallmentCount, DateOnly FirstDueDate);
