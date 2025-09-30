using MauiAppPersonalInfo.ViewModels;

namespace MauiAppPersonalInfo.Pages;

[QueryProperty(nameof(RouteId), "id")]
public partial class EditAddressPage : ContentPage
{
    public EditAddressPage(EditAddressViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    public string RouteId
    {
        set
        {
            if (BindingContext is EditAddressViewModel vm && Guid.TryParse(value, out var id))
            {
                vm.AddressId = id;
                _ = vm.LoadAsync();
            }
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (BindingContext is EditAddressViewModel vm)
        {
            try
            {
                await vm.SaveAsync();
                await DisplayAlert("Success", "Address updated successfully!", "OK");
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}


