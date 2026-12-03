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
