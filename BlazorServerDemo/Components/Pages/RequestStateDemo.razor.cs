using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace BlazorNet11Demo.Components.Pages;

public partial class RequestStateDemo
{
    private readonly object formModel = new();
    private string? message;

    [CascadingParameter]
    public ITempData TempData { get; set; } = default!;

    [SupplyParameterFromSession(Name = "demo_step")]
    public int CurrentStep { get; set; }

    protected override void OnInitialized() => message = TempData.Get("demo_message") as string;

    private void SetMessage()
    {
        TempData["demo_message"] = "La solicitud se completó correctamente.";
        Navigation.NavigateTo("request-state", forceLoad: true);
    }

    private void NextStep() => CurrentStep++;
}
