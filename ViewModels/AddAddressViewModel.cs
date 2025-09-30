using MauiAppPersonalInfo.Models;
using MauiAppPersonalInfo.Services;

namespace MauiAppPersonalInfo.ViewModels;

public class AddAddressViewModel : BaseViewModel
{
    private readonly IPersonalInfoApiService _apiService;

    public AddAddressViewModel(IPersonalInfoApiService apiService)
    {
        _apiService = apiService;
        Title = "Add Address";
    }

    public Guid PersonId { get; set; }

    public CreateAddressDto Address { get; set; } = new();

    public async Task SaveAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            ClearError();
            await _apiService.CreateAddressAsync(PersonId, Address);
        }
        catch (Exception ex)
        {
            SetError($"Failed to add address: {ex.Message}");
            throw;
        }
        finally
        {
            IsBusy = false;
        }
    }
}


