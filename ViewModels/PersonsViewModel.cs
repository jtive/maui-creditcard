using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiAppPersonalInfo.Models;
using MauiAppPersonalInfo.Services;
using Microsoft.Extensions.Logging;

namespace MauiAppPersonalInfo.ViewModels;

public partial class PersonsViewModel : BaseViewModel
{
    private readonly IPersonalInfoApiService _apiService;
    private readonly ILogger<PersonsViewModel>? _logger;

    [ObservableProperty]
    private List<PersonDto> persons = new();

    public PersonsViewModel(IPersonalInfoApiService apiService, ILogger<PersonsViewModel>? logger = null)
    {
        _apiService = apiService;
        _logger = logger;
        Title = "Persons";
    }

    [RelayCommand]
    public async Task LoadPersonsAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            ClearError();
            _logger?.LogInformation("Loading persons list");
            var result = await _apiService.GetPersonsAsync();
            Persons = result.ToList();
            _logger?.LogInformation("Loaded {Count} persons", Persons.Count);
        }
        catch (Exception ex)
        {
            SetError($"Failed to load persons: {ex.Message}");
            _logger?.LogError(ex, "Failed to load persons");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task DeletePersonAsync(Guid id)
    {
        try
        {
            _logger?.LogInformation("Deleting person {PersonId}", id);
            await _apiService.DeletePersonAsync(id);
            _logger?.LogInformation("Deleted person {PersonId}", id);
            await LoadPersonsAsync();
        }
        catch (Exception ex)
        {
            SetError($"Failed to delete person: {ex.Message}");
            _logger?.LogError(ex, "Failed to delete person {PersonId}", id);
        }
    }

    [RelayCommand]
    public async Task RefreshAsync()
    {
        await LoadPersonsAsync();
    }
}
