using BlazorCashflowLedger.Core.Models;
using BlazorCashflowLedger.Core.Services;

namespace BlazorCashflowLedger.Core.Tests;

public sealed class CashflowCalculatorServiceTests
{
    private readonly CashflowCalculatorService _sut = new();

    [Fact]
    public void CalculateMonthlySummary_FiltersToRequestedMonth_AndComputesTotals()
    {
        var foodId = Guid.NewGuid();
        var rentId = Guid.NewGuid();

        var categories = new[]
        {
            new BudgetCategory(foodId, "Food", 500m),
            new BudgetCategory(rentId, "Rent", 1500m)
        };

        var transactions = new[]
        {
            // Target month: 2026-12
            new LedgerTransaction(Guid.NewGuid(), new DateOnly(2026, 12, 1), 3000m, TransactionKind.Income, Guid.Empty, "Salary"),
            new LedgerTransaction(Guid.NewGuid(), new DateOnly(2026, 12, 2), 1400m, TransactionKind.Expense, rentId, "December rent"),
            new LedgerTransaction(Guid.NewGuid(), new DateOnly(2026, 12, 5), 120m, TransactionKind.Expense, foodId, "Groceries"),

            // Other months — must be ignored
            new LedgerTransaction(Guid.NewGuid(), new DateOnly(2026, 11, 15), 9999m, TransactionKind.Income, Guid.Empty, "November income"),
            new LedgerTransaction(Guid.NewGuid(), new DateOnly(2027, 1, 10), 800m, TransactionKind.Expense, foodId, "January expense")
        };

        var summary = _sut.CalculateMonthlySummary(2026, 12, categories, transactions);

        Assert.Equal(2026, summary.Year);
        Assert.Equal(12, summary.Month);
        Assert.Equal(3000m, summary.TotalIncome);
        Assert.Equal(1520m, summary.TotalExpenses);
        Assert.Equal(1480m, summary.NetCashflow);
    }

    [Fact]
    public void CalculateMonthlySummary_OverBudgetCategory_CalculatesNegativeRemainingAndOver100Utilization()
    {
        var diningId = Guid.NewGuid();
        var categories = new[]
        {
            new BudgetCategory(diningId, "Dining", 200m)
        };

        var transactions = new[]
        {
            new LedgerTransaction(Guid.NewGuid(), new DateOnly(2026, 12, 3), 250m, TransactionKind.Expense, diningId, "Dinner")
        };

        var summary = _sut.CalculateMonthlySummary(2026, 12, categories, transactions);
        var dining = Assert.Single(summary.CategoryBreakdown);

        Assert.Equal(250m, dining.SpentAmount);
        Assert.Equal(-50m, dining.RemainingAmount);
        Assert.Equal(125.0, dining.UtilizationPercent, precision: 2);
    }

    [Fact]
    public void CalculateMonthlySummary_ZeroBudgetLimit_AvoidsDivisionByZeroAndReportsZeroUtilization()
    {
        var miscId = Guid.NewGuid();
        var categories = new[]
        {
            new BudgetCategory(miscId, "Misc", 0m)
        };

        var transactions = new[]
        {
            new LedgerTransaction(Guid.NewGuid(), new DateOnly(2026, 12, 3), 40m, TransactionKind.Expense, miscId, "Random")
        };

        var summary = _sut.CalculateMonthlySummary(2026, 12, categories, transactions);
        var misc = Assert.Single(summary.CategoryBreakdown);

        Assert.Equal(40m, misc.SpentAmount);
        Assert.Equal(-40m, misc.RemainingAmount);
        Assert.Equal(0.0, misc.UtilizationPercent);
    }

    [Fact]
    public void CalculateMonthlySummary_NegativeNetCashflow_WhenExpensesExceedIncome()
    {
        var billsId = Guid.NewGuid();
        var categories = new[]
        {
            new BudgetCategory(billsId, "Bills", 1000m)
        };

        var transactions = new[]
        {
            new LedgerTransaction(Guid.NewGuid(), new DateOnly(2026, 12, 1), 500m, TransactionKind.Income, Guid.Empty, "Part-time"),
            new LedgerTransaction(Guid.NewGuid(), new DateOnly(2026, 12, 4), 800m, TransactionKind.Expense, billsId, "Bills")
        };

        var summary = _sut.CalculateMonthlySummary(2026, 12, categories, transactions);

        Assert.Equal(-300m, summary.NetCashflow);
    }
}