using System.Globalization;
using AiAssessment.Models;
using AiAssessment.Services;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var orders = new[]
{
    new Order(Id: 1001, Total: 100.00m, InstallmentCount: 3, FirstDueDate: new DateOnly(2026, 1, 10)),
    new Order(Id: 1002, Total: 250.00m, InstallmentCount: 4, FirstDueDate: new DateOnly(2026, 1, 15)),
    new Order(Id: 1003, Total: 99.99m, InstallmentCount: 2, FirstDueDate: new DateOnly(2026, 2, 10)),
};

var planner = new InstallmentPlanner();

foreach (var order in orders)
{
    var plan = planner.CreatePlan(order.Total, order.InstallmentCount, order.FirstDueDate);

    Console.WriteLine($"Order #{order.Id} - total {order.Total:F2} in {order.InstallmentCount} installments");

    foreach (var installment in plan)
    {
        Console.WriteLine($"  {installment.Number,2}. {installment.DueDate:yyyy-MM-dd}  {installment.Amount,10:F2}");
    }

    var sum = plan.Sum(installment => installment.Amount);
    var status = sum == order.Total ? "OK" : "MISMATCH";
    Console.WriteLine($"  Sum of installments: {sum:F2} ({status})");
    Console.WriteLine();
}
