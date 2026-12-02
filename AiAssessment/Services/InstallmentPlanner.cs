using AiAssessment.Models;

namespace AiAssessment.Services;

public sealed class InstallmentPlanner
{
    public IReadOnlyList<Installment> CreatePlan(decimal total, int count, DateOnly firstDueDate)
    {
        var amount = Math.Round(total / count, 2);
        var dueDate = firstDueDate;
        var plan = new List<Installment>(count);

        for (var number = 1; number <= count; number++)
        {
            plan.Add(new Installment(number, amount, dueDate));
            dueDate = dueDate.AddMonths(1);
        }

        return plan;
    }
}
