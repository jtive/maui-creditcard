using MauiAppPersonalInfo.Models;
using MauiAppPersonalInfo.Services;

namespace MauiAppPersonalInfo.ViewModels;

public class ManageAddressesViewModel : BaseViewModel
{
    private readonly IPersonalInfoApiService _apiService;

    public ManageAddressesViewModel(IPersonalInfoApiService apiService)
    {
        _apiService = apiService;
        Title = "Manage Addresses";
    }

    public Guid PersonId { get; set; }

    public PersonDto? Person { get; set; }

    public List<AddressDto> Addresses { get; set; } = new();

    public string PersonName => Person != null ? $"{Person.FirstName} {Person.LastName}" : "Unknown Person";

    public async Task LoadAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            ClearError();

            // Load person details
            Person = await _apiService.GetPersonAsync(PersonId);
            OnPropertyChanged(nameof(Person));
            OnPropertyChanged(nameof(PersonName));

            // Load addresses
            if (Person != null)
            {
                Addresses = Person.Addresses.ToList();
                OnPropertyChanged(nameof(Addresses));
            }
        }
        catch (Exception ex)
        {
            SetError($"Failed to load addresses: {ex.Message}");
            throw;
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task DeleteAddressAsync(Guid addressId)
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            ClearError();
            await _apiService.DeleteAddressAsync(addressId);
        }
        catch (Exception ex)
        {
            SetError($"Failed to delete address: {ex.Message}");
            throw;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
