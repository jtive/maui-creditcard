using CommunityToolkit.Mvvm.ComponentModel;

namespace MauiAppPersonalInfo.ViewModels;

public partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool hasError;

    [ObservableProperty]
    private string successMessage = string.Empty;

    [ObservableProperty]
    private bool hasSuccess;

    protected void SetError(string message)
    {
        ErrorMessage = message;
        HasError = !string.IsNullOrEmpty(message);
    }

    protected void ClearError()
    {
        ErrorMessage = string.Empty;
        HasError = false;
    }

    protected void SetSuccess(string message)
    {
        SuccessMessage = message;
        HasSuccess = !string.IsNullOrEmpty(message);
    }

    protected void ClearSuccess()
    {
        SuccessMessage = string.Empty;
        HasSuccess = false;
    }
}
