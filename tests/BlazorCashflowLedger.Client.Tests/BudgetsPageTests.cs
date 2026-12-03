using BlazorCashflowLedger.Client.Pages;
using BlazorCashflowLedger.Client.Services;
using BlazorCashflowLedger.Core.Services;
using System.Globalization;

namespace BlazorCashflowLedger.Client.Tests;

public sealed class BudgetsPageTests : BunitContext
{
    public BudgetsPageTests()
    {
        // Let JS interop calls return default values without throwing
        JSInterop.Mode = JSRuntimeMode.Loose;

        Services.AddSingleton<CashflowCalculatorService>();
        Services.AddScoped<BrowserStorageService>();
        Services.AddScoped<LedgerStateService>();
    }

    [Fact]
    public void BudgetsPage_RendersSeededCategories_OnInitialLoad()
    {
        var cut = Render<Budgets>();

        // Verify the seeded default categories appear in the rendered markup
        Assert.Contains("Housing", cut.Markup);
        Assert.Contains("Groceries", cut.Markup);
    }

    [Fact]
    public void BudgetsPage_SubmittingValidCategory_AddsItToBreakdown()
    {
        var cut = Render<Budgets>();

        cut.Find("input[placeholder*='Subscriptions']").Change("Coffee & Snacks");
        cut.Find("input[type='number']").Change("75");
        cut.Find("form").Submit();

        var expectedLimit = 75m.ToString("0.00", CultureInfo.CurrentCulture);


        Assert.Contains("Coffee &amp; Snacks", cut.Markup);
        Assert.Contains(expectedLimit, cut.Markup);
    }

    [Fact]
    public void BudgetsPage_SubmittingEmptyCategoryName_ShowsValidationError()
    {
        var cut = Render<Budgets>();

        cut.Find("input[placeholder*='Subscriptions']").Change("");
        cut.Find("form").Submit();

        Assert.Contains("Category name is required.", cut.Markup);
    }
}