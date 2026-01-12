using SQLite;

namespace FocusGarden.Models.Database;

[Table("Users")]
public class User
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Unique, NotNull]
    public string Email { get; set; } = string.Empty;

    [NotNull]
    public string Password { get; set; } = string.Empty;

    [NotNull]
    public string FullName { get; set; } = string.Empty;

    public int CoinBalance { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime LastLogin { get; set; } = DateTime.Now;
}
