namespace FocusGarden.Models;

public class InventoryItem
{
    public string Name { get; set; } = string.Empty;
    public string ImageSource { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public bool IsUnlocked { get; set; }
    public string Icon { get; set; } = string.Empty; // Emoji için

    // Display helper
    public string QuantityDisplay => $"x{Quantity}";
}
