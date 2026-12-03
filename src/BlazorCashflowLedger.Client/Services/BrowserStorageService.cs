using Microsoft.JSInterop;
using System.Text.Json;

namespace BlazorCashflowLedger.Client.Services
{
    public sealed class BrowserStorageService(IJSRuntime jsRuntime)
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public async Task<T?> GetAsync<T>(string key)
        {
            try
            {
                var json = await jsRuntime.InvokeAsync<string?>("cashflowLedgerInterop.getLocalStorage", key);

                if (string.IsNullOrWhiteSpace(json))
                    return default;

                return JsonSerializer.Deserialize<T>(json, JsonOptions);
            }
            catch (JSException)
            {
                return default;
            }
            catch (JsonException)
            {
                return default;
            }
        }

        public async Task<bool> SetAsync<T>(string key, T value)
        {
            try
            {
                var json = JsonSerializer.Serialize(value, JsonOptions);
                return await jsRuntime.InvokeAsync<bool>("cashflowLedgerInterop.setLocalStorage", key, json);
            }
            catch (JSException)
            {
                return false;
            }
        }

        public async Task RemoveAsync(string key)
        {
            try
            {
                await jsRuntime.InvokeAsync<bool>("cashflowLedgerInterop.removeLocalStorage", key);
            }
            catch (JSException)
            {
                // Ignore storage errors during cleanup
            }
        }

        public async Task<bool> DownloadJsonAsync(string fileName, string jsonContent)
        {
            try
            {
                return await jsRuntime.InvokeAsync<bool>("cashflowLedgerInterop.downloadJsonFile", fileName, jsonContent);
            }
            catch (JSException)
            {
                return false;
            }
        }
    }
}
