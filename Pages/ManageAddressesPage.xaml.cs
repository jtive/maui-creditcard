using MauiAppPersonalInfo.ViewModels;

namespace MauiAppPersonalInfo.Pages;

[QueryProperty(nameof(RoutePersonId), "personId")]
public partial class ManageAddressesPage : ContentPage
{
    public ManageAddressesPage(ManageAddressesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    public string RoutePersonId
    {
        set
        {
            if (BindingContext is ManageAddressesViewModel viewModel && Guid.TryParse(value, out var personId))
            {
                viewModel.PersonId = personId;
                _ = viewModel.LoadAsync();
            }
        }
    }

    private async void OnAddAddressClicked(object sender, EventArgs e)
    {
        if (BindingContext is ManageAddressesViewModel viewModel)
        {
            var routeParams = new Dictionary<string, object> { { "personId", viewModel.PersonId.ToString() } };
            await Shell.Current.GoToAsync("addaddress", routeParams);
        }
    }

    private async void OnViewAddressClicked(object sender, EventArgs e)
    {
        if (sender is Button button)
        {
            var param = button.CommandParameter;
            if (param is Guid gid || (param is string s && Guid.TryParse(s, out gid)))
            {
                var routeParams = new Dictionary<string, object> { { "id", gid.ToString() } };
                await Shell.Current.GoToAsync("address", routeParams);
            }
        }
    }

    private async void OnEditAddressClicked(object sender, EventArgs e)
    {
        if (sender is Button button)
        {
            var param = button.CommandParameter;
            if (param is Guid gid || (param is string s && Guid.TryParse(s, out gid)))
            {
                var routeParams = new Dictionary<string, object> { { "id", gid.ToString() } };
                await Shell.Current.GoToAsync("editaddress", routeParams);
            }
        }
    }

    private async void OnDeleteAddressClicked(object sender, EventArgs e)
    {
        if (sender is Button button)
        {
            var param = button.CommandParameter;
            if (param is Guid gid || (param is string s && Guid.TryParse(s, out gid)))
            {
                bool confirmed = await DisplayAlert("Confirm Delete", "Are you sure you want to delete this address?", "Yes", "No");
                if (confirmed && BindingContext is ManageAddressesViewModel viewModel)
                {
                    try
                    {
                        await viewModel.DeleteAddressAsync(gid);
                        await viewModel.LoadAsync(); // Refresh the list
                    }
                    catch (Exception ex)
                    {
                        await DisplayAlert("Error", ex.Message, "OK");
                    }
                }
            }
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
