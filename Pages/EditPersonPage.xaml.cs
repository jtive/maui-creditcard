using MauiAppPersonalInfo.ViewModels;

namespace MauiAppPersonalInfo.Pages;

[QueryProperty(nameof(RouteId), "id")]
public partial class EditPersonPage : ContentPage
{
    public EditPersonPage(EditPersonViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    public string RouteId
    {
        set
        {
            if (BindingContext is EditPersonViewModel viewModel && Guid.TryParse(value, out var personId))
            {
                viewModel.PersonId = personId;
                _ = viewModel.LoadPersonAsync();
            }
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (BindingContext is EditPersonViewModel viewModel)
        {
            await viewModel.SavePersonAsync();
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnManageAddressesClicked(object sender, EventArgs e)
    {
        if (BindingContext is EditPersonViewModel viewModel)
        {
            var routeParams = new Dictionary<string, object> { { "personId", viewModel.PersonId.ToString() } };
            await Shell.Current.GoToAsync("manageaddresses", routeParams);
        }
    }
}
