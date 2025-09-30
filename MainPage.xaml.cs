using MauiAppPersonalInfo.ViewModels;
using MauiAppPersonalInfo.Services;

namespace MauiAppPersonalInfo;

public partial class MainPage : ContentPage
{
    private readonly ApiTestService _apiTestService;

    public MainPage(DashboardViewModel viewModel, ApiTestService apiTestService)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _apiTestService = apiTestService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is DashboardViewModel viewModel)
        {
            await viewModel.LoadDashboardDataAsync();
        }
    }

    private async void OnAddPersonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("addperson");
    }

    private async void OnViewPersonsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///persons");
    }

    private async void OnViewPersonClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Guid personId)
        {
            await Shell.Current.GoToAsync($"person?id={personId}");
        }
    }

    private async void OnTestApiClicked(object sender, EventArgs e)
    {
        try
        {
            var healthResult = await _apiTestService.TestConnectionAsync();
            var personsResult = await _apiTestService.TestPersonsEndpointAsync();
            
            var message = $"API Test Results:\n\n{healthResult}\n\n{personsResult}";
            
            await DisplayAlert("API Connection Test", message, "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("API Test Error", $"Failed to test API connection: {ex.Message}", "OK");
        }
    }
}
