using MauiAppPersonalInfo.ViewModels;

namespace MauiAppPersonalInfo.Pages;

[QueryProperty(nameof(PersonId), "personId")]
public partial class AddAddressPage : ContentPage
{
    public AddAddressPage(AddAddressViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    public string PersonId
    {
        set
        {
            if (BindingContext is AddAddressViewModel vm && Guid.TryParse(value, out var id))
            {
                vm.PersonId = id;
            }
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (BindingContext is AddAddressViewModel vm)
        {
            await vm.SaveAsync();
            await Shell.Current.GoToAsync("..");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}


