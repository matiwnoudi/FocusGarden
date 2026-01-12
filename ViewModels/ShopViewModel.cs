using System.Collections.ObjectModel;
using System.Windows.Input;
using FocusGarden.Models;
using FocusGarden.Services;

namespace FocusGarden.ViewModels;

public class ShopViewModel : BaseViewModel
{
    private int _totalCoins;
    
    public int TotalCoins
    {
        get => _totalCoins;
        set => SetProperty(ref _totalCoins, value);
    }

    public ObservableCollection<ShopItem> ShopItems { get; }
    
    public ICommand PurchaseCommand { get; }
    public ICommand BackCommand { get; }

    public ShopViewModel()
    {
        PurchaseCommand = new Command<ShopItem>(ExecutePurchase);
        BackCommand = new Command(ExecuteBack);
        
        // Dummy ürünler oluştur
        ShopItems = new ObservableCollection<ShopItem>
        {
            new ShopItem
            {
                Name = "🪴 Kırmızı Saksı",
                Description = "Bitkilerine şık bir ev",
                Price = 500,
                Icon = "🪴"
            },
            new ShopItem
            {
                Name = "⚡ Hızlı Gübre",
                Description = "2x Büyüme Hızı",
                Price = 1000,
                Icon = "⚡"
            },
            new ShopItem
            {
                Name = "🌳 Mistik Ağaç Tohumu",
                Description = "Efsanevi bitki tohumu",
                Price = 2500,
                Icon = "🌳"
            },
            new ShopItem
            {
                Name = "💎 Altın Sulama Kabı",
                Description = "Premium sulama ekipmanı",
                Price = 1500,
                Icon = "💎"
            },
            new ShopItem
            {
                Name = "🦋 Kelebek Çeken Çiçek",
                Description = "Bahçeni renklendiren",
                Price = 800,
                Icon = "🦋"
            },
            new ShopItem
            {
                Name = "☀️ Güneş Lambasını",
                Description = "Yapay güneş ışığı",
                Price = 3000,
                Icon = "☀️"
            }
        };
    }

    public void LoadCoins(int coins)
    {
        TotalCoins = coins;
    }

    private async void ExecutePurchase(ShopItem? item)
    {
        if (item == null) return;

        if (TotalCoins >= item.Price)
        {
            TotalCoins -= item.Price;
            
            // Envantere ekle
            InventoryService.Instance.AddItem(item.Name, item.Icon);
            InventoryService.Instance.TotalCoins = TotalCoins;
            
            // Kaydet
            InventoryService.Instance.SaveData();
            
            if (Application.Current?.MainPage != null)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "✅ Bahçene Eklendi!",
                    $"{item.Name} başarıyla satın alındı ve bahçene eklendi!\n\n🌻 Bahçem'den görüntüleyebilirsin.\n\nKalan Bakiye: {TotalCoins} Coin",
                    "Harika!");
            }
        }
        else
        {
            if (Application.Current?.MainPage != null)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "❌ Yetersiz Bakiye",
                    $"Bu ürünü satın almak için yeterli coin'iniz yok.\n\nGerekli: {item.Price} Coin\nMevcut: {TotalCoins} Coin\nEksik: {item.Price - TotalCoins} Coin",
                    "Tamam");
            }
        }
    }

    private async void ExecuteBack()
    {
        await Shell.Current.GoToAsync("..");
    }
}

public class ShopItem
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Price { get; set; }
    public string Icon { get; set; } = string.Empty;
}
