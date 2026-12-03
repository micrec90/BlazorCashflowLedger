# BlazorCashflowLedger

A client-side personal finance, budgeting, and cashflow tracker built with **Blazor WebAssembly (.NET 10)**. Because nothing says "I am financially responsible" quite like spending 12 hours building a custom ledger app to track the $4.50 coffee you definitely didn't need.

Zero backend servers. Zero cloud telemetry. Zero judgment—except from the progress bars when you blow past your dining budget on the 6th of the month.

## What It Actually Does

* **Monthly Cashflow Dashboard (`/`)**: Shows current-month income, expenses, net cashflow, top budget progress bars, and recent transactions so you can confront reality in under three seconds.
* **Transaction Ledger (`/transactions`)**: Record income and expenses with DataAnnotations form validation (`EditForm`), category tagging, and instant deletion when you decide a purchase "doesn't count."
* **Category Budgets (`/budgets`)**: Set monthly limits per category with color-coded utilization bars (green, warning yellow, and "we need to talk" red).
* **Local Persistence (`localStorage`)**: Everything stays inside your browser via a lightweight `IJSRuntime` wrapper. Your financial history never touches an external database.
* **JSON Backup & Restore**: Export your entire ledger to a timestamped `.json` file or restore from backup via `InputFile`, complete with graceful error handling for malformed JSON.

## Running Locally
# BlazorCashflowLedger

> *"I don't need a budgeting app, I just have a really high-frequency coffee habit and a creative interpretation of 'remaining balance.'"*

A 100% client-side **Personal Finance, Budget & Cashflow Tracker** built with **Blazor WebAssembly**. Runs entirely in your browser so you can track your income, expenses, and category budgets without handing your financial history over to a cloud server that might get breached before Tuesday.

---

## What It Does

- **Cashflow Dashboard (`/`):** Displays current-month income, expenses, net cashflow, top budget progress bars, and recent transactions—so you can see the damage in under three seconds.
- **Transactions Ledger (`/transactions`):** Logs income and expenses with `EditForm` validation, category assignment, and one-click deletion for purchases you've emotionally retconned.
- **Category Budgets (`/budgets`):** Compares actual monthly spending against category limits with color-coded progress bars that politely turn yellow and aggressively turn red when you lose control.
- **JSON Backup & Restore:** Exports your ledger to a `.json` file and imports backups via `InputFile`, complete with validation so one corrupted file doesn't vaporize your entire history.

---

## Why 100% Client-Side?

Everything lives locally in your browser via `localStorage`. Zero backend servers, zero telemetry, and zero cloud sync—mostly because I didn't want to maintain a database or pay hosting bills just to tell you that you spent $140 on takeout.

---

## Under the Hood

- **.NET 10 / Blazor WebAssembly Standalone** - Client-side SPA in C#
- **`BlazorCashflowLedger.Core`** - Pure domain models and `decimal` cashflow calculations (`CashflowCalculatorService`) kept cleanly separate from UI markup
- **`BlazorCashflowLedger.Client`** - Reactive client state container (`LedgerStateService`), Razor pages, and Bootstrap layout
- **JS Interop (`IJSRuntime`)** - A tiny JavaScript module strictly for `localStorage` persistence and JSON file downloads, because WebAssembly still isn't allowed to do everything by itself
- **xUnit & bUnit** - Automated unit and component tests (with mocked JS interop) proving the math and UI hold up better than your monthly grocery limit
- **GitHub Actions CI** - Restores, builds, and runs the test suite on every push so broken commits get caught before your ego does

---

## Running Locally

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/micrec90/BlazorCashflowLedger.git
cd BlazorCashflowLedger
dotnet run --project src/BlazorCashflowLedger.Client
```

## Running tests

```bash
dotnet test
