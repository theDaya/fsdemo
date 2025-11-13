@page "/pm-test"
@using Microsoft.JSInterop
@inject IJSRuntime JS

<h3>PB → Blazor test</h3>

<button @onclick="Refresh">Refresh from JS</button>

<pre>@_payloadJson</pre>

@code {
    private string _payloadJson = "No payload yet";

    protected override async Task OnInitializedAsync()
    {
        await Refresh();
    }

    private async Task Refresh()
    {
        var obj = await JS.InvokeAsync<object>("pbiChannel.getLatest");

        if (obj is null)
        {
            _payloadJson = "No payload yet (pbiChannel.latest is null)";
        }
        else
        {
            _payloadJson = System.Text.Json.JsonSerializer.Serialize(
                obj,
                new System.Text.Json.JsonSerializerOptions { WriteIndented = true }
            );
        }

        // Also log to console so you know it's working
        await JS.InvokeVoidAsync("console.log", "Blazor.Refresh got payload:", _payloadJson);

        StateHasChanged();
    }
}
