using MauiAppPersonalInfo.ViewModels;

namespace MauiAppPersonalInfo.Pages;

public partial class PersonsPage : ContentPage
{
    public PersonsPage(PersonsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is PersonsViewModel viewModel)
        {
            await viewModel.LoadPersonsAsync();
        }
    }

    private async void OnAddPersonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("addperson");
    }

    private async void OnHomeClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///dashboard");
    }

    private async void OnViewPersonClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Guid personId)
        {
            var routeParams = new Dictionary<string, object> { { "id", personId.ToString() } };
            await Shell.Current.GoToAsync("person", routeParams);
        }
    }

    private async void OnEditPersonClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Guid personId)
        {
            var routeParams = new Dictionary<string, object> { { "id", personId.ToString() } };
            await Shell.Current.GoToAsync("editperson", routeParams);
        }
    }

    private async void OnDeletePersonClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Guid personId)
        {
            bool confirmed = await DisplayAlert("Confirm Delete", 
                "Are you sure you want to delete this person?", 
                "Yes", "No");
            
            if (confirmed && BindingContext is PersonsViewModel viewModel)
            {
                await viewModel.DeletePersonAsync(personId);
            }
        }
    }
}
