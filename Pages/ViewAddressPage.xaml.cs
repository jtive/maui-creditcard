using MauiAppPersonalInfo.ViewModels;

namespace MauiAppPersonalInfo.Pages;

[QueryProperty(nameof(RouteId), "id")]
public partial class ViewAddressPage : ContentPage
{
    public ViewAddressPage(ViewAddressViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    public string RouteId
    {
        set
        {
            if (BindingContext is ViewAddressViewModel vm && Guid.TryParse(value, out var id))
            {
                vm.AddressId = id;
                _ = vm.LoadAsync();
            }
        }
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (BindingContext is ViewAddressViewModel viewModel && viewModel.Address != null)
        {
            var routeParams = new Dictionary<string, object> { { "id", viewModel.Address.Id.ToString() } };
            await Shell.Current.GoToAsync("editaddress", routeParams);
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}


