namespace FocusGarden.Models;

public class UserData
{
    public int TotalCoins { get; set; }
    public List<InventoryItemData> InventoryItems { get; set; } = new();
    public List<GardenSlotData> GardenSlots { get; set; } = new();
}

public class InventoryItemData
{
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public bool IsUnlocked { get; set; }
}

public class GardenSlotData
{
    public int Index { get; set; }
    public bool IsEmpty { get; set; }
    public string CurrentPlantName { get; set; } = string.Empty;
    public string CurrentPlantIcon { get; set; } = string.Empty;
    public int GrowthStage { get; set; } = 0;
}
