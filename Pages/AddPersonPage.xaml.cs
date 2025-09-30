using MauiAppPersonalInfo.Models;
using MauiAppPersonalInfo.Services;

namespace MauiAppPersonalInfo.Pages;

public partial class AddPersonPage : ContentPage
{
    private readonly IPersonalInfoApiService _apiService;
    private CreatePersonDto _person = new();

    public AddPersonPage(IPersonalInfoApiService apiService)
    {
        InitializeComponent();
        _apiService = apiService;
        BindingContext = _person;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        try
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(_person.FirstName))
            {
                ShowError("First Name is required");
                return;
            }

            if (string.IsNullOrWhiteSpace(_person.LastName))
            {
                ShowError("Last Name is required");
                return;
            }

            if (string.IsNullOrWhiteSpace(_person.SSN) || _person.SSN.Length != 9)
            {
                ShowError("SSN must be exactly 9 digits");
                return;
            }

            // Create the person
            await _apiService.CreatePersonAsync(_person);
            
            // Navigate back to persons list
            await Shell.Current.GoToAsync("///persons");
        }
        catch (Exception ex)
        {
            ShowError($"Failed to create person: {ex.Message}");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///persons");
    }

    private void ShowError(string message)
    {
        ErrorMessageLabel.Text = message;
        ErrorFrame.IsVisible = true;
    }
}
