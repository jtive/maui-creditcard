using MauiAppPersonalInfo.Models;
using MauiAppPersonalInfo.Services;

namespace MauiAppPersonalInfo.ViewModels;

public class ViewAddressViewModel : BaseViewModel
{
    private readonly IPersonalInfoApiService _apiService;

    public ViewAddressViewModel(IPersonalInfoApiService apiService)
    {
        _apiService = apiService;
        Title = "Address Details";
    }

    public Guid AddressId { get; set; }

    public AddressDto? Address { get; set; }

    public async Task LoadAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            ClearError();
            // Try to fetch unmasked address details
            var unmasked = await _apiService.GetUnmaskedAddressAsync(AddressId);
            if (unmasked != null)
            {
                Address = new AddressDto
                {
                    Id = unmasked.Id,
                    PersonId = unmasked.PersonId,
                    AddressType = unmasked.AddressType,
                    StreetAddress = unmasked.StreetAddress,
                    City = unmasked.City,
                    State = unmasked.State,
                    ZipCode = unmasked.ZipCode,
                    Country = unmasked.Country,
                    IsPrimary = unmasked.IsPrimary,
                    CreatedAt = unmasked.CreatedAt,
                    UpdatedAt = unmasked.UpdatedAt
                };
            }
            else
            {
                Address = await _apiService.GetAddressAsync(AddressId);
            }
            OnPropertyChanged(nameof(Address));
        }
        catch (Exception ex)
        {
            SetError($"Failed to load address: {ex.Message}");
            throw;
        }
        finally
        {
            IsBusy = false;
        }
    }
}


