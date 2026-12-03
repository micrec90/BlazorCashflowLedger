using BlazorCashflowLedger.Client.Pages;
using BlazorCashflowLedger.Client.Services;
using BlazorCashflowLedger.Core.Services;
using System.Globalization;

namespace BlazorCashflowLedger.Client.Tests;

public sealed class TransactionsPageTests : BunitContext
{
    public TransactionsPageTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;

        Services.AddSingleton<CashflowCalculatorService>();
        Services.AddScoped<BrowserStorageService>();
        Services.AddScoped<LedgerStateService>();
    }

    [Fact]
    public void TransactionsPage_SubmittingValidTransaction_DisplaysEntryInList()
    {
        var cut = Render<Transactions>();

        var amountInput = cut.Find("input[type='number']");
        amountInput.Change("42.50");

        var noteInput = cut.Find("input[placeholder*='note' i], input[type='text'], input.form-control:not([type='number']):not([type='date'])");
        noteInput.Change("Weekly market run");

        cut.Find("form").Submit();

        var expectedAmount = 42.50m.ToString("0.00", CultureInfo.CurrentCulture);

        Assert.Contains("Weekly market run", cut.Markup);
        Assert.Contains(expectedAmount, cut.Markup);
    }

    [Fact]
    public void TransactionsPage_SubmittingZeroAmount_ShowsValidationMessage()
    {
        var cut = Render<Transactions>();

        var amountInput = cut.Find("input[type='number']");
        amountInput.Change("0");

        cut.Find("form").Submit();

        Assert.Contains("validation-message", cut.Markup);
    }
}