namespace BlazorWebAssemblyDemo.Pages;

public partial class ServiceActivity
{
    private long initialCount;

    protected override void OnInitialized()
    {
        initialCount = Processing.ProcessedCount;
        Processing.Updated += OnProcessingUpdated;
    }

    private void OnProcessingUpdated() => _ = InvokeAsync(StateHasChanged);

    public void Dispose() => Processing.Updated -= OnProcessingUpdated;
}
