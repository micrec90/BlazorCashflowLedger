using BlazorCashflowLedger.Client.Pages;
using BlazorCashflowLedger.Client.Services;
using BlazorCashflowLedger.Core.Services;

namespace BlazorCashflowLedger.Client.Tests;

public sealed class HomePageTests : BunitContext
{
    public HomePageTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;

        Services.AddSingleton<CashflowCalculatorService>();
        Services.AddScoped<BrowserStorageService>();
        Services.AddScoped<LedgerStateService>();
    }

    [Fact]
    public void HomePage_RendersHeaderActionLinks_AndSummarySections()
    {
        var cut = Render<Home>();

        Assert.Contains("BlazorCashflowLedger", cut.Markup);
        Assert.Contains("Add Transaction", cut.Markup);
        Assert.Contains("Manage Budgets", cut.Markup);
        Assert.Contains("Budget Snapshot", cut.Markup);
        Assert.Contains("Recent Activity", cut.Markup);
    }

    [Fact]
    public void HomePage_DisplaysSeededCategories_InBudgetSnapshot()
    {
        var cut = Render<Home>();

        Assert.Contains("Housing", cut.Markup);
        Assert.Contains("Groceries", cut.Markup);
    }
}