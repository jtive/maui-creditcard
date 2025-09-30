using MauiAppPersonalInfo.ViewModels;

namespace MauiAppPersonalInfo.Pages;

[QueryProperty(nameof(RouteId), "id")]
public partial class ViewPersonPage : ContentPage
{
    public ViewPersonPage(ViewPersonViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    public string RouteId
    {
        set
        {
            if (BindingContext is ViewPersonViewModel viewModel && Guid.TryParse(value, out var personId))
            {
                viewModel.PersonId = personId;
                _ = viewModel.LoadPersonAsync();
            }
        }
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (BindingContext is ViewPersonViewModel viewModel && viewModel.Person != null)
        {
            await Shell.Current.GoToAsync($"editperson?id={viewModel.Person.Id}");
        }
    }

    private async void OnAddAddressClicked(object sender, EventArgs e)
    {
        if (BindingContext is ViewPersonViewModel viewModel)
        {
            var routeParams = new Dictionary<string, object> { { "personId", viewModel.PersonId.ToString() } };
            await Shell.Current.GoToAsync("addaddress", routeParams);
        }
    }

    private async void OnManageAddressesClicked(object sender, EventArgs e)
    {
        if (BindingContext is ViewPersonViewModel viewModel)
        {
            var routeParams = new Dictionary<string, object> { { "personId", viewModel.PersonId.ToString() } };
            await Shell.Current.GoToAsync("manageaddresses", routeParams);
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
                bool confirmed = await DisplayAlert("Confirm Delete", "Delete this address?", "Yes", "No");
                if (confirmed && BindingContext is ViewPersonViewModel viewModel)
                {
                    try
                    {
                        await viewModel.DeleteAddressAsync(gid);
                        await viewModel.LoadPersonAsync();
                    }
                    catch (Exception ex)
                    {
                        await DisplayAlert("Error", ex.Message, "OK");
                    }
                }
            }
        }
    }
}
