using BlazorCashflowLedger.Core.Models;

namespace BlazorCashflowLedger.Core.Services
{
    public sealed class CashflowCalculatorService
    {
        public MonthlyCashflowSummary CalculateMonthlySummary(
            int year,
            int month, IEnumerable<BudgetCategory> categories,
            IEnumerable<LedgerTransaction> transactions)
        {
            var categoryList = categories.ToList();
            var monthTransactions = transactions.Where(t => t.Date.Year == year && t.Date.Month == month).ToList();

            var totalIncome = monthTransactions.Where(t => t.Kind == TransactionKind.Income).Sum(t => Math.Abs(t.Amount));

            var totalExpenses = monthTransactions.Where(t => t.Kind == TransactionKind.Expense).Sum(t => Math.Abs(t.Amount));

            var netCashflow = totalIncome - totalExpenses;

            var breakdown = categoryList
                .Select(cat =>
                {
                    var spent = monthTransactions.Where(t => t.Kind == TransactionKind.Expense && t.CategoryId == cat.Id).Sum(t => Math.Abs(t.Amount));

                    return new CategorySpendSummary(
                        CategoryId: cat.Id,
                        CategoryName: cat.Name,
                        MonthlyLimit: cat.MonthlyLimit,
                        SpentAmount: spent,
                        RemainingAmount: cat.MonthlyLimit - spent);
                }).OrderByDescending(c => c.SpentAmount).ToList();

            return new MonthlyCashflowSummary(
                Year: year,
                Month: month,
                TotalIncome: totalIncome,
                TotalExpenses: totalExpenses,
                NetCashflow: netCashflow,
                CategoryBreakdown: breakdown);
        }
    }
}
