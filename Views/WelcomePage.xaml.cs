using FocusGarden.ViewModels;

namespace FocusGarden.Views;

public partial class WelcomePage : ContentPage
{
    public WelcomePage(WelcomeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        
        // Animasyonları başlat
        await AnimateEntrance();
    }

    private async Task AnimateEntrance()
    {
        // Logo büyüme animasyonu
        var logoTask = LogoBorder.FadeTo(1, 800, Easing.CubicOut);
        var logoScaleTask = LogoBorder.ScaleTo(1, 800, Easing.SpringOut);
        
        await Task.WhenAll(logoTask, logoScaleTask);
        
        // App name fade in
        await AppNameLabel.FadeTo(1, 600, Easing.CubicIn);
        
        // Slogan fade in
        await SloganLabel.FadeTo(1, 600, Easing.CubicIn);
        
        // Butonlar yukarı kayma
        var loginTranslateTask = LoginButton.TranslateTo(0, 0, 600, Easing.SpringOut);
        var loginFadeTask = LoginButton.FadeTo(1, 600, Easing.CubicIn);
        
        await Task.WhenAll(loginTranslateTask, loginFadeTask);
        
        var registerTranslateTask = RegisterButton.TranslateTo(0, 0, 600, Easing.SpringOut);
        var registerFadeTask = RegisterButton.FadeTo(1, 600, Easing.CubicIn);
        
        await Task.WhenAll(registerTranslateTask, registerFadeTask);
    }
}
