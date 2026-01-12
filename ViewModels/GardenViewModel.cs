using System.Collections.ObjectModel;
using System.Windows.Input;
using FocusGarden.Models;
using FocusGarden.Models.Database;
using FocusGarden.Services;

namespace FocusGarden.ViewModels;

public class GardenViewModel : BaseViewModel
{
    private readonly ISoundService _soundService;
    private readonly LocalDatabaseService _database;
    
    public ObservableCollection<GardenSlot> GardenSlots { get; }
    public ObservableCollection<InventoryItem> MyGardenItems => InventoryService.Instance.MyGardenItems;
    
    private int CurrentUserId => Preferences.Get("CurrentUserId", 0);
    
    public int TotalCoins => Preferences.Get("CurrentUserCoins", 0);
    
    public bool HasItems => MyGardenItems.Count > 0;
    public bool IsEmpty => !HasItems;

    public void RefreshCoins()
    {
        OnPropertyChanged(nameof(TotalCoins));
    }

    public ICommand SlotTappedCommand { get; }
    public ICommand GoToShopCommand { get; }
    public ICommand BackCommand { get; }
    public ICommand LoadGardenCommand { get; }

    public GardenViewModel(ISoundService soundService, LocalDatabaseService database)
    {
        _soundService = soundService;
        _database = database;
        
        GardenSlots = new ObservableCollection<GardenSlot>();
        
        // Initial load
        InitializeGarden();

        SlotTappedCommand = new Command<GardenSlot>(ExecuteSlotTapped);
        GoToShopCommand = new Command(ExecuteGoToShop);
        BackCommand = new Command(ExecuteBack);
        LoadGardenCommand = new Command(LoadData);
        
        MyGardenItems.CollectionChanged += (s, e) =>
        {
            OnPropertyChanged(nameof(HasItems));
            OnPropertyChanged(nameof(IsEmpty));
        };
    }

    private void InitializeGarden()
    {
        _ = LoadDataAsync();
    }

    public void LoadData()
    {
        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        System.Diagnostics.Debug.WriteLine("=== LOADING GARDEN FROM SQLITE ===");
        
        var userId = CurrentUserId;
        if (userId == 0)
        {
            System.Diagnostics.Debug.WriteLine("⚠️ No user logged in");
            return;
        }

        // Load from SQLite database
        var slotEntities = await _database.GetUserGardenSlotsAsync(userId);
        
        System.Diagnostics.Debug.WriteLine($"📦 Loaded {slotEntities.Count} slots from database for user {userId}");
        
        // ROBUST RELOAD: Clear and rebuild
        GardenSlots.Clear();
        
        foreach (var entity in slotEntities)
        {
            var slot = new GardenSlot
            {
                Index = entity.SlotIndex
            };

            if (entity.IsPlanted)
            {
                slot.PlantSeed(entity.PlantType, entity.PlantIcon);
                slot.GrowthStage = entity.PlantStage;
            }

            GardenSlots.Add(slot);
            
            System.Diagnostics.Debug.WriteLine($"  Slot {slot.Index}: IsEmpty={slot.IsEmpty}, Plant={slot.CurrentPlantName}, Stage={slot.GrowthStage}");
        }
        
        OnPropertyChanged(nameof(GardenSlots));
        OnPropertyChanged(nameof(HasItems));
        OnPropertyChanged(nameof(IsEmpty));
        RefreshCoins();
        
        System.Diagnostics.Debug.WriteLine($"=== GARDEN LOADED: {GardenSlots.Count} slots in UI ===");
    }

    private async Task SaveGardenToDatabase()
    {
        var userId = CurrentUserId;
        if (userId == 0) return;

        try
        {
            var slotEntities = await _database.GetUserGardenSlotsAsync(userId);
            
            for (int i = 0; i < GardenSlots.Count && i < slotEntities.Count; i++)
            {
                var slot = GardenSlots[i];
                var entity = slotEntities[i];
                
                entity.IsPlanted = !slot.IsEmpty;
                entity.PlantStage = slot.GrowthStage;
                entity.PlantType = slot.CurrentPlantName;
                entity.PlantIcon = slot.CurrentPlantIcon;
                entity.LastWatered = DateTime.Now;

                await _database.UpdateGardenSlotAsync(entity);
            }
            
            System.Diagnostics.Debug.WriteLine($"💾 Garden saved to database: {GardenSlots.Count} slots");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Save error: {ex.Message}");
        }
    }

    private async void ExecuteSlotTapped(GardenSlot? slot)
    {
        if (slot == null) return;

        try
        {
            if (slot.IsEmpty)
            {
                await PlantSeed(slot);
            }
            else
            {
                await ShowPlantOptions(slot);
            }
        }
        catch (Exception ex)
        {
            FileLogger.LogError("❌ ExecuteSlotTapped Error", ex);
            await ShowAlert("❌ Error", $"An error occurred: {ex.Message}");
        }
    }

    private async Task PlantSeed(GardenSlot slot)
    {
        if (MyGardenItems.Count == 0)
        {
            await ShowAlert("🌱 Empty Inventory", "Buy seeds from the shop first!");
            return;
        }

        var plantNames = MyGardenItems.Select(i => $"{i.Icon} {i.Name} (x{i.Quantity})").ToList();
        plantNames.Add("❌ Cancel");

        if (Application.Current?.MainPage != null)
        {
            var result = await Application.Current.MainPage.DisplayActionSheet(
                "🌱 What would you like to plant?",
                null,
                null,
                plantNames.ToArray());

            if (result != null && result != "❌ Cancel")
            {
                var selectedIndex = plantNames.IndexOf(result);
                if (selectedIndex >= 0 && selectedIndex < MyGardenItems.Count)
                {
                    var selectedPlant = MyGardenItems[selectedIndex];
                    
                    // Plant the seed
                    slot.PlantSeed(selectedPlant.Name, selectedPlant.Icon);
                    
                    // Remove from inventory
                    selectedPlant.Quantity--;
                    if (selectedPlant.Quantity <= 0)
                    {
                        MyGardenItems.Remove(selectedPlant);
                    }

                    // IMMEDIATE SAVE to database
                    await SaveGardenToDatabase();
                    InventoryService.Instance.SaveData();
                    
                    // Play sound
                    _soundService.PlayPlantSound();

                    await ShowAlert("✅ Planted!", $"{selectedPlant.Icon} {selectedPlant.Name} has been planted!");
                }
            }
        }
    }

    private async Task ShowPlantOptions(GardenSlot slot)
    {
        if (Application.Current?.MainPage != null)
        {
            var options = new List<string>();
            
            if (slot.CanGrow)
            {
                options.Add("💧 Water & Grow (50 Coins)");
            }
            
            options.Add("🗑️ Remove Plant");
            
            var result = await Application.Current.MainPage.DisplayActionSheet(
                $"{slot.GrowthStatusText} - {slot.CurrentPlantName}",
                "Cancel",
                null,
                options.ToArray());

            if (result == "💧 Water & Grow (50 Coins)")
            {
                await WaterPlant(slot);
            }
            else if (result == "🗑️ Remove Plant")
            {
                var confirm = await Application.Current.MainPage.DisplayAlert(
                    "⚠️ Are you sure?",
                    $"Remove {slot.CurrentPlantName}? This cannot be undone!",
                    "Yes, Remove",
                    "No");

                if (confirm)
                {
                    slot.Clear();
                    await SaveGardenToDatabase();
                    
                    await ShowAlert("🗑️ Removed", "Plant removed from garden.");
                }
            }
        }
    }

    private async Task WaterPlant(GardenSlot slot)
    {
        const int wateringCost = 50;
        var currentCoins = TotalCoins;
        
        if (currentCoins >= wateringCost)
        {
            // Deduct coins and update database
            var newBalance = currentCoins - wateringCost;
            await _database.UpdateUserCoinsAsync(CurrentUserId, newBalance);
            Preferences.Set("CurrentUserCoins", newBalance);
            
            // Grow plant
            slot.Water();
            
            // Save to database
            await SaveGardenToDatabase();
            
            // Play sound
            _soundService.PlayWaterSound();
            
            RefreshCoins();
            
            string message = slot.GrowthStage switch
            {
                1 => $"🌱 {slot.CurrentPlantName} sprouted!",
                2 => $"🌸 {slot.CurrentPlantName} bloomed! Fully grown!",
                _ => "Plant grew!"
            };
            
            await ShowAlert("💧 Watered!", $"{message}\n\nRemaining: {newBalance} Coins");
        }
        else
        {
            await ShowAlert("❌ Insufficient Coins", 
                $"Watering costs {wateringCost} Coins.\n\nYou have: {currentCoins}\nNeed: {wateringCost - currentCoins} more");
        }
    }

    private async void ExecuteGoToShop()
    {
        try
        {
            if (Shell.Current != null)
            {
                await Shell.Current.GoToAsync($"//MainPage");
                await Task.Delay(100);
                await Shell.Current.GoToAsync($"ShopPage?coins={TotalCoins}");
            }
        }
        catch (Exception ex)
        {
            FileLogger.LogError("❌ Navigation to ShopPage failed", ex);
        }
    }

    private async void ExecuteBack()
    {
        try
        {
            if (Shell.Current != null)
            {
                await Shell.Current.GoToAsync("//MainPage");
            }
        }
        catch (Exception ex)
        {
            FileLogger.LogError("❌ Navigation to MainPage failed", ex);
        }
    }

    private async Task ShowAlert(string title, string message)
    {
        if (Application.Current?.MainPage != null)
        {
            await Application.Current.MainPage.DisplayAlert(title, message, "OK");
        }
    }
}
