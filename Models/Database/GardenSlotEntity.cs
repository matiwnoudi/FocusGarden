using SQLite;

namespace FocusGarden.Models.Database;

[Table("GardenSlots")]
public class GardenSlotEntity
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int UserId { get; set; }

    [NotNull]
    public int SlotIndex { get; set; } // 0 to 8

    public bool IsPlanted { get; set; } = false;

    public int PlantStage { get; set; } = 0; // 0: Seed, 1: Sprout, 2: Flower

    public string PlantType { get; set; } = string.Empty;

    public string PlantIcon { get; set; } = string.Empty;

    public DateTime PlantedAt { get; set; }

    public DateTime LastWatered { get; set; }
}
