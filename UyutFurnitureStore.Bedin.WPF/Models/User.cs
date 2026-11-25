namespace UyutFurnitureStore.Bedin.WPF.Models;

public sealed class User
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Role { get; set; } = "client";
    public DateTime CreatedAt { get; set; }

    public bool IsAdmin => string.Equals(Role, "admin", StringComparison.OrdinalIgnoreCase);
    public string RoleDisplay => IsAdmin ? "Администратор" : "Клиент";
}
