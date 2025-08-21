namespace ExpenseTracker.Api.Contracts;

public record CreateCategoryRequest(string Name);
public record CreateExpenseRequest(int CategoryId, decimal Amount, DateTime Date, string? Note);