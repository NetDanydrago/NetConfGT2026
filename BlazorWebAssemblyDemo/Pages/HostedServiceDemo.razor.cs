namespace BlazorWebAssemblyDemo.Pages;

public partial class HostedServiceDemo
{
    private int CurrentBatchProgress => Processing.ProcessedCount == 0
        ? 0
        : (int)((Processing.ProcessedCount - 1) % 8) + 1;

    protected override void OnInitialized() => Processing.Updated += OnProcessingUpdated;

    private void OnProcessingUpdated() => _ = InvokeAsync(StateHasChanged);

    public void Dispose() => Processing.Updated -= OnProcessingUpdated;
}
