using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiAppPersonalInfo.Models;
using MauiAppPersonalInfo.Services;

namespace MauiAppPersonalInfo.ViewModels;

public partial class DashboardViewModel : BaseViewModel
{
    private readonly IPersonalInfoApiService _apiService;

    [ObservableProperty]
    private int personsCount;

    [ObservableProperty]
    private int addressesCount;

    [ObservableProperty]
    private int creditCardsCount;

    [ObservableProperty]
    private List<PersonDto> recentPersons = new();

    [ObservableProperty]
    private bool systemHealthy;

    [ObservableProperty]
    private bool healthCheckFailed;

    public DashboardViewModel(IPersonalInfoApiService apiService)
    {
        _apiService = apiService;
        Title = "Dashboard";
    }

    [RelayCommand]
    public async Task LoadDashboardDataAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            ClearError();

            // Load statistics
            var persons = await _apiService.GetPersonsAsync();
            PersonsCount = persons.Count();
            AddressesCount = persons.SelectMany(p => p.Addresses).Count();
            CreditCardsCount = persons.SelectMany(p => p.CreditCards).Count();
            RecentPersons = persons.OrderByDescending(p => p.CreatedAt).Take(6).ToList();

            // Check system health
            await CheckSystemHealthAsync();
        }
        catch (Exception ex)
        {
            // Set default values when API fails
            PersonsCount = 0;
            AddressesCount = 0;
            CreditCardsCount = 0;
            RecentPersons = new List<PersonDto>();
            SystemHealthy = false;
            HealthCheckFailed = true;
            
            SetError($"API Connection Issue: {ex.Message}\n\nPlease check your internet connection and try the 'Test API Connection' button to diagnose the issue.");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task CheckSystemHealthAsync()
    {
        try
        {
            await _apiService.GetHealthAsync();
            SystemHealthy = true;
            HealthCheckFailed = false;
        }
        catch (Exception)
        {
            SystemHealthy = false;
            HealthCheckFailed = true;
        }
    }

    [RelayCommand]
    public async Task RefreshAsync()
    {
        await LoadDashboardDataAsync();
    }
}
