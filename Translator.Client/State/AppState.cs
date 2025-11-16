
using Microsoft.JSInterop;
using System.Text.Json;

namespace Translator.Client.State
{
    public class HistoryEntry
    {
        public string Source { get; set; } = "";
        public string Result { get; set; } = "";
        public string From { get; set; } = "";
        public string To { get; set; } = "";
        public DateTime Time { get; set; } = DateTime.UtcNow;
    }

    public class AppState
    {
        private readonly IJSRuntime JS;
        public List<HistoryEntry> History { get; set; } = new();

        public AppState(IJSRuntime js) { JS = js; }

        public async Task AddAsync(HistoryEntry e)
        {
            History.Insert(0, e);
            var json = JsonSerializer.Serialize(History);
            await JS.InvokeVoidAsync("localStorage.setItem", "history", json);
        }

        public async Task LoadAsync()
        {
            var json = await JS.InvokeAsync<string>("localStorage.getItem", "history");
            if (!string.IsNullOrEmpty(json))
                History = JsonSerializer.Deserialize<List<HistoryEntry>>(json) ?? new();
        }

        public async Task ClearAsync()
        {
            History.Clear();
            await JS.InvokeVoidAsync("localStorage.removeItem", "history");
        }
    }
}
