using MauiAppPersonalInfo.Models;
using MauiAppPersonalInfo.Services;

namespace MauiAppPersonalInfo.ViewModels;

public class EditAddressViewModel : BaseViewModel
{
    private readonly IPersonalInfoApiService _apiService;

    public EditAddressViewModel(IPersonalInfoApiService apiService)
    {
        _apiService = apiService;
        Title = "Edit Address";
    }

    public Guid AddressId { get; set; }

    public UpdateAddressDto Address { get; set; } = new();

    public async Task LoadAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            ClearError();
            // Prefer unmasked details for editing
            var unmasked = await _apiService.GetUnmaskedAddressAsync(AddressId);
            AddressDto? current = null;
            if (unmasked != null)
            {
                current = new AddressDto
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
                current = await _apiService.GetAddressAsync(AddressId);
            }
            if (current != null)
            {
                Address.AddressType = current.AddressType;
                Address.StreetAddress = current.StreetAddress;
                Address.City = current.City;
                Address.State = current.State;
                Address.ZipCode = current.ZipCode;
                Address.Country = current.Country;
                Address.IsPrimary = current.IsPrimary;
                // Notify UI that nested properties have been updated
                OnPropertyChanged(nameof(Address));
            }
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

    public async Task SaveAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            ClearError();
            ClearSuccess();
            await _apiService.UpdateAddressAsync(AddressId, Address);
            SetSuccess("Address updated successfully!");
        }
        catch (Exception ex)
        {
            SetError($"Failed to update address: {ex.Message}");
            throw;
        }
        finally
        {
            IsBusy = false;
        }
    }
}


