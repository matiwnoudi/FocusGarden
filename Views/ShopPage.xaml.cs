using FocusGarden.ViewModels;

namespace FocusGarden.Views;

[QueryProperty(nameof(Coins), "coins")]
public partial class ShopPage : ContentPage
{
    private readonly ShopViewModel _viewModel;
    
    public string? Coins
    {
        set
        {
            if (int.TryParse(value, out int coins))
            {
                _viewModel.LoadCoins(coins);
            }
        }
    }

    public ShopPage(ShopViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }
}
