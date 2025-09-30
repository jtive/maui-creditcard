using MauiAppPersonalInfo.Models;
using MauiAppPersonalInfo.Services;
using Microsoft.Extensions.Logging;

namespace MauiAppPersonalInfo.ViewModels;

public class ViewPersonViewModel : BaseViewModel
{
    private readonly IPersonalInfoApiService _apiService;
    private readonly ILogger<ViewPersonViewModel>? _logger;
    private PersonDto? _person;
    private List<AddressDto> _addresses = new();
    private List<CreditCardDto> _creditCards = new();
    private Guid _personId;

    public ViewPersonViewModel(IPersonalInfoApiService apiService, ILogger<ViewPersonViewModel>? logger = null)
    {
        _apiService = apiService;
        _logger = logger;
        Title = "View Person";
    }

    public PersonDto? Person
    {
        get => _person;
        set => SetProperty(ref _person, value);
    }

    public List<AddressDto> Addresses
    {
        get => _addresses;
        set => SetProperty(ref _addresses, value);
    }

    public List<CreditCardDto> CreditCards
    {
        get => _creditCards;
        set => SetProperty(ref _creditCards, value);
    }

    public Guid PersonId
    {
        get => _personId;
        set => SetProperty(ref _personId, value);
    }

    public string FullName => Person != null ? $"{Person.FirstName} {Person.LastName}" : string.Empty;

    public async Task LoadPersonAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            HasError = false;

            // Load person details
            _logger?.LogInformation("Loading person {PersonId}", PersonId);
            var person = await _apiService.GetPersonAsync(PersonId);
            Person = person;
            _logger?.LogInformation("Loaded person {PersonId}: {@Person}", PersonId, person);

            if (person != null)
            {
                // Prefill from embedded collections if present
                if (person.Addresses != null && person.Addresses.Count > 0)
                {
                    Addresses = person.Addresses.ToList();
                }
                if (person.CreditCards != null && person.CreditCards.Count > 0)
                {
                    CreditCards = person.CreditCards.ToList();
                }

                // Load addresses and credit cards in parallel; tolerate failures
                try
                {
                    var addressesTask = _apiService.GetAddressesByPersonAsync(PersonId);
                    var creditCardsTask = _apiService.GetCreditCardsByPersonAsync(PersonId);

                    await Task.WhenAll(addressesTask, creditCardsTask);

                    var fetchedAddresses = (await addressesTask).ToList();
                    var fetchedCards = (await creditCardsTask).ToList();

                    // Only override if API returned items
                    if (fetchedAddresses.Count > 0)
                    {
                        Addresses = fetchedAddresses;
                    }
                    if (fetchedCards.Count > 0)
                    {
                        CreditCards = fetchedCards;
                    }
                    _logger?.LogInformation("Loaded {AddressCount} addresses and {CardCount} cards for {PersonId}", Addresses.Count, CreditCards.Count, PersonId);
                }
                catch (Exception ex)
                {
                    _logger?.LogWarning(ex, "Failed to load related data for {PersonId}", PersonId);
                }
            }
        }
        catch (Exception ex)
        {
            HasError = true;
            ErrorMessage = $"Failed to load person: {ex.Message}";
            _logger?.LogError(ex, "Failed to load person {PersonId}", PersonId);
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task DeleteAddressAsync(Guid addressId)
    {
        try
        {
            await _apiService.DeleteAddressAsync(addressId);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Failed to delete address {AddressId}", addressId);
            throw;
        }
    }
}
