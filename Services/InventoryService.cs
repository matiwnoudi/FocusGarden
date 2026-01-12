using System.Collections.ObjectModel;
using FocusGarden.Models;

namespace FocusGarden.Services;

public class InventoryService
{
    private static InventoryService? _instance;
    public static InventoryService Instance => _instance ??= new InventoryService();

    public ObservableCollection<InventoryItem> MyGardenItems { get; }
    public int TotalCoins { get; set; }

    private InventoryService()
    {
        MyGardenItems = new ObservableCollection<InventoryItem>();
        TotalCoins = 0;
        
        // Veriler yüklenecek, yükleme yoksa default değerler
    }

    public void InitializeDefault()
    {
        if (MyGardenItems.Count == 0)
        {
            // Başlangıç hediyesi
            MyGardenItems.Add(new InventoryItem
            {
                Name = "İlk Tohum",
                Icon = "🌱",
                ImageSource = "seed.png",
                Quantity = 1,
                IsUnlocked = true
            });
        }
    }

    public void AddItem(string name, string icon, int quantity = 1)
    {
        var existingItem = MyGardenItems.FirstOrDefault(i => i.Name == name);
        
        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
        }
        else
        {
            MyGardenItems.Add(new InventoryItem
            {
                Name = name,
                Icon = icon,
                ImageSource = icon,
                Quantity = quantity,
                IsUnlocked = true
            });
        }
    }

    public bool PurchaseItem(string name, string icon, int price)
    {
        if (TotalCoins >= price)
        {
            TotalCoins -= price;
            AddItem(name, icon);
            SaveData();
            return true;
        }
        return false;
    }

    public void SaveData()
    {
        var userData = new UserData
        {
            TotalCoins = TotalCoins,
            InventoryItems = MyGardenItems.Select(i => new InventoryItemData
            {
                Name = i.Name,
                Icon = i.Icon,
                Quantity = i.Quantity,
                IsUnlocked = i.IsUnlocked
            }).ToList()
        };

        UserDataService.Instance.SaveUserData(userData);
    }

    public void LoadData(UserData userData)
    {
        TotalCoins = userData.TotalCoins;
        
        MyGardenItems.Clear();
        foreach (var item in userData.InventoryItems)
        {
            MyGardenItems.Add(new InventoryItem
            {
                Name = item.Name,
                Icon = item.Icon,
                Quantity = item.Quantity,
                IsUnlocked = item.IsUnlocked,
                ImageSource = item.Icon
            });
        }
    }
}
