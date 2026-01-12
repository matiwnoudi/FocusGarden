using CommunityToolkit.Mvvm.ComponentModel;

namespace FocusGarden.Models;

public partial class GardenSlot : ObservableObject
{
    [ObservableProperty]
    private int _index;

    [ObservableProperty]
    private bool _isEmpty = true;

    [ObservableProperty]
    private string _currentPlantName = string.Empty;

    [ObservableProperty]
    private string _currentPlantIcon = string.Empty;

    [ObservableProperty]
    private int _growthStage = 0;

    [ObservableProperty]
    private string _backgroundColor = "#8B4513";

    // Computed properties
    public bool IsPlanted => !IsEmpty;
    
    public bool CanGrow => !IsEmpty && GrowthStage < 2;
    
    public string GrowthStatusText
    {
        get
        {
            if (IsEmpty) return string.Empty;
            return GrowthStage switch
            {
                0 => "🌰 Seed",
                1 => "🌱 Sprout",
                2 => "🌸 Flower",
                _ => string.Empty
            };
        }
    }

    public string DisplayIcon => IsEmpty ? "🟫" : CurrentPlantIconDisplay;

    private string CurrentPlantIconDisplay
    {
        get
        {
            if (IsEmpty) return CurrentPlantIcon;
            
            return GrowthStage switch
            {
                0 => "🌰",
                1 => "🌱",
                2 => CurrentPlantIcon, // Original plant icon when fully grown
                _ => CurrentPlantIcon
            };
        }
    }

    public string SlotImageSource
    {
        get
        {
            if (IsEmpty)
                return "soil_empty.png";
            
            return GrowthStage switch
            {
                0 => "soil_seeded.png",
                1 => "plant_sprout.png",
                2 => "plant_flower.png",
                _ => "soil_empty.png"
            };
        }
    }

    // Override property changed to update computed properties
    partial void OnIsEmptyChanged(bool value)
    {
        OnPropertyChanged(nameof(IsPlanted));
        OnPropertyChanged(nameof(DisplayIcon));
        OnPropertyChanged(nameof(SlotImageSource));
        OnPropertyChanged(nameof(GrowthStatusText));
    }

    partial void OnGrowthStageChanged(int value)
    {
        OnPropertyChanged(nameof(CanGrow));
        OnPropertyChanged(nameof(GrowthStatusText));
        OnPropertyChanged(nameof(DisplayIcon));
        OnPropertyChanged(nameof(SlotImageSource));
    }

    partial void OnCurrentPlantIconChanged(string value)
    {
        OnPropertyChanged(nameof(DisplayIcon));
    }

    // Methods
    public void PlantSeed(string plantName, string plantIcon)
    {
        CurrentPlantName = plantName;
        CurrentPlantIcon = plantIcon;
        GrowthStage = 0;
        IsEmpty = false;
        BackgroundColor = "#90EE90";
        
        System.Diagnostics.Debug.WriteLine($"Slot {Index}: Planted {plantName} (Stage 0)");
    }

    public void Water()
    {
        if (CanGrow)
        {
            GrowthStage++;
            System.Diagnostics.Debug.WriteLine($"Slot {Index}: Watered, now Stage {GrowthStage}");
        }
    }

    public void Clear()
    {
        CurrentPlantName = string.Empty;
        CurrentPlantIcon = string.Empty;
        GrowthStage = 0;
        IsEmpty = true;
        BackgroundColor = "#8B4513";
        
        System.Diagnostics.Debug.WriteLine($"Slot {Index}: Cleared");
    }
}
