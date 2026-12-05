using Microsoft.AspNetCore.Components;

namespace BlazorNet11Demo.Components.Pages;

public partial class NavigationDemo
{
    [Parameter]
    public string Section { get; set; } = "";

    private string BaseDestinationPath => new Uri(new Uri(Navigation.BaseUri), "configuration").AbsolutePath;

    private string RelativeDestinationPath => new Uri(new Uri(Navigation.Uri), "configuration").AbsolutePath;

    private void GoToConfiguration(bool relativeToCurrentUri) =>
        Navigation.NavigateTo("configuration", new NavigationOptions { RelativeToCurrentUri = relativeToCurrentUri });
}
