using FocusGarden.ViewModels;

namespace FocusGarden.Views;

public partial class GardenPage : ContentPage
{
    private readonly GardenViewModel _viewModel;

    public GardenPage(GardenViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        
        try
        {
            System.Diagnostics.Debug.WriteLine(">>> GardenPage OnAppearing - Starting reload...");
            
            // STRICT RELOAD: Execute command to force full refresh
            if (_viewModel?.LoadGardenCommand != null && _viewModel.LoadGardenCommand.CanExecute(null))
            {
                _viewModel.LoadGardenCommand.Execute(null);
            }
            else if (_viewModel != null)
            {
                // Fallback: Direct call
                _viewModel.LoadData();
            }
            
            System.Diagnostics.Debug.WriteLine(">>> GardenPage OnAppearing - Reload complete");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"❌ GardenPage OnAppearing Error: {ex.Message}");
            FocusGarden.Services.FileLogger.LogError("❌ GardenPage OnAppearing Error", ex);
        }
    }

    private async void OnSlotPressed(object? sender, EventArgs e)
    {
        if (sender is ImageButton imageButton)
        {
            // Press animation - squeeze down
            await imageButton.ScaleTo(0.9, 100, Easing.CubicOut);
        }
    }

    private async void OnSlotReleased(object? sender, EventArgs e)
    {
        if (sender is ImageButton imageButton)
        {
            // Release animation - spring back
            await imageButton.ScaleTo(1, 150, Easing.SpringOut);
        }
    }
}
