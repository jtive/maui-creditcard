using MauiAppPersonalInfo.Models;
using MauiAppPersonalInfo.Services;
using Microsoft.Extensions.Logging;

namespace MauiAppPersonalInfo.ViewModels;

public class EditPersonViewModel : BaseViewModel
{
    private readonly IPersonalInfoApiService _apiService;
    private readonly ILogger<EditPersonViewModel>? _logger;
    private PersonDto? _person;
    private Guid _personId;

    public EditPersonViewModel(IPersonalInfoApiService apiService, ILogger<EditPersonViewModel>? logger = null)
    {
        _apiService = apiService;
        _logger = logger;
        Title = "Edit Person";
    }

    public PersonDto? Person
    {
        get => _person;
        set => SetProperty(ref _person, value);
    }

    public Guid PersonId
    {
        get => _personId;
        set => SetProperty(ref _personId, value);
    }

    public async Task LoadPersonAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            ClearError();
            ClearSuccess();
            _logger?.LogInformation("Loading person details for {PersonId}", PersonId);
            var person = await _apiService.GetPersonAsync(PersonId);
            Person = person;
            _logger?.LogInformation("Loaded person {PersonId}: {@Person}", PersonId, person);
        }
        catch (Exception ex)
        {
            SetError($"Failed to load person: {ex.Message}");
            _logger?.LogError(ex, "Failed to load person {PersonId}", PersonId);
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task SavePersonAsync()
    {
        if (IsBusy || Person == null) return;

        try
        {
            IsBusy = true;
            ClearError();
            ClearSuccess();

            var updateDto = new UpdatePersonDto
            {
                FirstName = Person.FirstName,
                LastName = Person.LastName,
                BirthDate = Person.BirthDate
            };

            _logger?.LogInformation("Updating person {PersonId} with {@UpdateDto}", Person.Id, updateDto);
            await _apiService.UpdatePersonAsync(Person.Id, updateDto);
            _logger?.LogInformation("Updated person {PersonId} successfully", Person.Id);
            
            SetSuccess("Person updated successfully!");
            
            // Clear success message after 3 seconds
            _ = Task.Delay(3000).ContinueWith(_ => 
            {
                MainThread.BeginInvokeOnMainThread(() => ClearSuccess());
            });
        }
        catch (Exception ex)
        {
            SetError($"Failed to update person: {ex.Message}");
            _logger?.LogError(ex, "Failed to update person {PersonId}", Person?.Id);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
