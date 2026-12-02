# Installment Planner

A small console app that splits an order total into monthly installments.

Run it with:

```
dotnet run --project AiAssessment
```

## Your task

Support opened this ticket:

> "The installments of order #1001 don't add up to the order total. The customer is being charged less than what they bought."

Fix it. You can use any AI assistant you like, the same way you would in your day-to-day work. Please share your screen and think out loud while you work.

## Business rules

1. The sum of the installments must be exactly equal to the order total.
2. Any two installments of the same order may differ by at most 0.01.
3. When installments are not all equal, the larger ones come first.
4. Installments are due monthly, on the same day of the month as the first due date. If a month doesn't have that day, the installment is due on the last day of that month.
