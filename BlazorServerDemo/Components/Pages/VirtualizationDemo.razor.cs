using Microsoft.AspNetCore.Components.Web.Virtualization;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BlazorNet11Demo.Components.Pages;

public partial class VirtualizationDemo : IAsyncDisposable
{
    [Inject] private IJSRuntime JS { get; set; } = default!;
    [Inject] private ILogger<VirtualizationDemo> Logger { get; set; } = default!;

    private readonly List<int> items = Enumerable.Range(1, 100).ToList();
    private Virtualize<int> list = default!;
    private ElementReference listElement;
    private IJSObjectReference? module;
    private VirtualizeAnchorMode anchorMode = VirtualizeAnchorMode.Start;
    private bool isReady;
    private string? resizeMessage;
    private int firstItem;
    private int lastItem = 100;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            try
            {
                module = await JS.InvokeAsync<IJSObjectReference>("import", "./virtualization-demo.js");
            }
            catch (JSException exception)
            {
                Logger.LogError(exception, "Failed to load the virtualization demo module.");
                throw;
            }
            isReady = true;
            StateHasChanged();
        }
    }

    private void SetAnchorMode(VirtualizeAnchorMode mode) => anchorMode = mode;

    private void AddAtStart() => items.Insert(0, firstItem--);

    private void AddAtEnd() => items.Add(++lastItem);

    private async Task ResizeRowAbove()
    {
        try
        {
            var resized = await module!.InvokeAsync<bool>("resizeRowAbove", listElement);
            resizeMessage = resized
                ? "Una fila cambió de altura arriba. Observa tu posición."
                : "Desplázate más hacia abajo para probarlo.";
        }
        catch (JSException exception)
        {
            Logger.LogError(exception, "Failed to resize a row in the virtualization demo.");
            throw;
        }
    }

    private async Task GoToStart()
    {
        await list.ScrollToItemAsync(0);
        try
        {
            await module!.InvokeVoidAsync("scrollToStart", listElement);
        }
        catch (JSException exception)
        {
            Logger.LogError(exception, "Failed to scroll the virtualization demo to the start.");
            throw;
        }
    }

    private Task GoToEnd() => list.ScrollToItemAsync(items.Count - 1);

    public async ValueTask DisposeAsync()
    {
        if (module is not null)
        {
            await module.DisposeAsync();
        }
    }
}
