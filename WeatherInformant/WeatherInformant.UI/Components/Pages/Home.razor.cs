using Microsoft.AspNetCore.Components;

namespace WeatherInformant.UI.Components.Pages;

public partial class Home : ComponentBase
{
    [Inject] private NavigationManager NavManager { get; set; } = null!;

    protected override Task OnInitializedAsync()
    {
        NavManager.NavigateTo("Weather");
        return Task.CompletedTask;
    }
}

