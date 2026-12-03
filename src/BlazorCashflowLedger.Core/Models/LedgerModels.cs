namespace BlazorCashflowLedger.Core.Models
{
    public enum TransactionKind
    {
        Expense = 0,
        Income = 1
    }

    public sealed record BudgetCategory(
        Guid Id,
        string Name,
        decimal MonthlyLimit);

    public sealed record LedgerTransaction(
        Guid Id,
        DateOnly Date,
        decimal Amount,
        TransactionKind Kind,
        Guid CategoryId,
        string? Note);

    public sealed record CategorySpendSummary(
        Guid CategoryId,
        string CategoryName,
        decimal MonthlyLimit,
        decimal SpentAmount,
        decimal RemainingAmount)
    {
        public double UtilizationPercent => MonthlyLimit <= 0 ? 0 : (double) (SpentAmount / MonthlyLimit) * 100.0;
    }

    public sealed record MonthlyCashflowSummary(
        int Year,
        int Month,
        decimal TotalIncome,
        decimal TotalExpenses,
        decimal NetCashflow,
        IReadOnlyList<CategorySpendSummary> CategoryBreakdown);
}
