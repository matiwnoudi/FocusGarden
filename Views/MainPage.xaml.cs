using FocusGarden.ViewModels;

namespace FocusGarden.Views;

public partial class MainPage : ContentPage
{
    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        
        // Buton press efektlerini ekle
        AttachButtonEffects();
    }

    private void AttachButtonEffects()
    {
        // Ana butonlar için press efekti
        if (this.FindByName("StartButton") is Button startButton)
        {
            startButton.Pressed += async (s, e) => await AnimateButtonPress(startButton);
        }

        if (this.FindByName("StopButton") is Button stopButton)
        {
            stopButton.Pressed += async (s, e) => await AnimateButtonPress(stopButton);
        }

        if (this.FindByName("ResetButton") is Button resetButton)
        {
            resetButton.Pressed += async (s, e) => await AnimateButtonPress(resetButton);
        }

        if (this.FindByName("ShopButton") is Button shopButton)
        {
            shopButton.Pressed += async (s, e) => await AnimateButtonPress(shopButton);
        }

        if (this.FindByName("GardenButton") is Button gardenButton)
        {
            gardenButton.Pressed += async (s, e) => await AnimateButtonPress(gardenButton);
        }
    }

    private async Task AnimateButtonPress(Button button)
    {
        await button.ScaleTo(0.95, 100, Easing.CubicOut);
        await button.ScaleTo(1, 100, Easing.CubicIn);
    }
}

