using FocusGarden.ViewModels;

namespace FocusGarden.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//WelcomePage");
    }

    private async void OnLoginButtonPressed(object sender, EventArgs e)
    {
        await LoginButton.ScaleTo(0.95, 100, Easing.CubicOut);
        await LoginButton.ScaleTo(1, 100, Easing.CubicIn);
    }
}
