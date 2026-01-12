using System.Text.Json;
using FocusGarden.Models;

namespace FocusGarden.Services;

public class UserDataService
{
    private static UserDataService? _instance;
    public static UserDataService Instance => _instance ??= new UserDataService();

    private readonly string _dataFilePath;

    private UserDataService()
    {
        _dataFilePath = Path.Combine(FileSystem.AppDataDirectory, "userdata.json");
    }

    public async Task SaveUserDataAsync(UserData userData)
    {
        try
        {
            var json = JsonSerializer.Serialize(userData, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(_dataFilePath, json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Save error: {ex.Message}");
        }
    }

    public void SaveUserData(UserData userData)
    {
        try
        {
            var json = JsonSerializer.Serialize(userData, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_dataFilePath, json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Save error: {ex.Message}");
        }
    }

    public async Task<UserData?> LoadUserDataAsync()
    {
        try
        {
            if (!File.Exists(_dataFilePath))
                return null;

            var json = await File.ReadAllTextAsync(_dataFilePath);
            return JsonSerializer.Deserialize<UserData>(json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Load error: {ex.Message}");
            return null;
        }
    }

    public UserData? LoadUserData()
    {
        try
        {
            if (!File.Exists(_dataFilePath))
                return null;

            var json = File.ReadAllText(_dataFilePath);
            return JsonSerializer.Deserialize<UserData>(json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Load error: {ex.Message}");
            return null;
        }
    }

    public bool HasSavedData()
    {
        return File.Exists(_dataFilePath);
    }

    // Garden-specific metodlar
    public void SaveGarden(List<GardenSlot> slots)
    {
        try
        {
            var userData = LoadUserData() ?? new UserData();
            
            // Garden slots'ları kaydet
            userData.GardenSlots = slots.Select(s => new GardenSlotData
            {
                Index = s.Index,
                IsEmpty = s.IsEmpty,
                CurrentPlantName = s.CurrentPlantName,
                CurrentPlantIcon = s.CurrentPlantIcon,
                GrowthStage = s.GrowthStage
            }).ToList();

            SaveUserData(userData);
            
            System.Diagnostics.Debug.WriteLine($"Garden saved: {slots.Count} slots");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"SaveGarden error: {ex.Message}");
        }
    }

    public List<GardenSlot> LoadGarden()
    {
        try
        {
            var userData = LoadUserData();
            
            if (userData?.GardenSlots != null && userData.GardenSlots.Count == 9)
            {
                // Kayıtlı veri var - yükle
                var slots = new List<GardenSlot>();
                
                for (int i = 0; i < 9; i++)
                {
                    var slotData = userData.GardenSlots[i];
                    var slot = new GardenSlot { Index = i };
                    
                    if (!slotData.IsEmpty)
                    {
                        slot.PlantSeed(slotData.CurrentPlantName, slotData.CurrentPlantIcon);
                        slot.GrowthStage = slotData.GrowthStage;
                    }
                    
                    slots.Add(slot);
                }
                
                System.Diagnostics.Debug.WriteLine($"Garden loaded: {slots.Count} slots");
                return slots;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"LoadGarden error: {ex.Message}");
        }
        
        // Varsayılan: 9 boş slot
        System.Diagnostics.Debug.WriteLine("Creating new garden: 9 empty slots");
        var defaultSlots = new List<GardenSlot>();
        for (int i = 0; i < 9; i++)
        {
            defaultSlots.Add(new GardenSlot { Index = i });
        }
        return defaultSlots;
    }
}
