using BlazorCashflowLedger.Core.Models;

namespace BlazorCashflowLedger.Client.Services
{
    public sealed class LedgerStateService(BrowserStorageService storage)
    {
        private const string StorageKey = "BlazorCashflowLedger.state.v1";

        private sealed record PersistedLedgerState(List<BudgetCategory> Categories, List<LedgerTransaction> Transactions);

        private readonly List<BudgetCategory> _categories = [];
        private readonly List<LedgerTransaction> _transactions = [];

        public bool IsInitialized { get; private set; }
        public IReadOnlyList<BudgetCategory> Categories => _categories;
        public IReadOnlyList<LedgerTransaction> Transactions => _transactions;

        public event Action? OnChange;

        public async Task InitializeAsync()
        {
            if (IsInitialized)
                return;

            var saved = await storage.GetAsync<PersistedLedgerState>(StorageKey);
            if (saved is { Categories.Count: > 0 })
            {
                _categories.Clear();
                _categories.AddRange(saved.Categories);

                _transactions.Clear();
                _transactions.AddRange(saved.Transactions ?? []);
            }
            else
            {
                SeedDefaultData();
                await SaveAsync();
            }

            IsInitialized = true;
            NotifyChanged();
        }

        public async Task AddTransactionAsync(LedgerTransaction transaction)
        {
            _transactions.Add(transaction);
            await SaveAsync();
            NotifyChanged();
        }

        public async Task DeleteTransactionAsync(Guid id)
        {
            _transactions.RemoveAll(t => t.Id == id);
            await SaveAsync();
            NotifyChanged();
        }

        public async Task AddCategoryAsync(BudgetCategory category)
        {
            _categories.Add(category);
            await SaveAsync();
            NotifyChanged();
        }

        public async Task ResetToSampleDataAsync()
        {
            SeedDefaultData();
            await SaveAsync();
            NotifyChanged();
        }

        private async Task SaveAsync()
        {
            var payload = new PersistedLedgerState(Categories: [.. _categories], Transactions: [.. _transactions]);
            await storage.SetAsync(StorageKey, payload);
        }

        private void SeedDefaultData()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var monthStart = new DateOnly(today.Year, today.Month, 1);

            var housing = new BudgetCategory(Guid.NewGuid(), "Housing", 1800m);
            var groceries = new BudgetCategory(Guid.NewGuid(), "Groceries", 600m);
            var utilities = new BudgetCategory(Guid.NewGuid(), "Utilities", 250m);
            var fun = new BudgetCategory(Guid.NewGuid(), "Dining & Fun", 300m);

            _categories.Clear();
            _categories.AddRange([housing, groceries, utilities, fun]);

            _transactions.Clear();
            _transactions.AddRange([
                new LedgerTransaction(Guid.NewGuid(), monthStart, 4200m, TransactionKind.Income, Guid.Empty, "Monthly salary"),
                new LedgerTransaction(Guid.NewGuid(), monthStart.AddDays(1), 1650m, TransactionKind.Expense, housing.Id, "Rent"),
                new LedgerTransaction(Guid.NewGuid(), monthStart.AddDays(3), 145.50m, TransactionKind.Expense, groceries.Id, "Weekly supermarket"),
                new LedgerTransaction(Guid.NewGuid(), monthStart.AddDays(5), 92m, TransactionKind.Expense, utilities.Id, "Internet & electricity")]);
        }

        private void NotifyChanged() => OnChange?.Invoke();
    }
}
