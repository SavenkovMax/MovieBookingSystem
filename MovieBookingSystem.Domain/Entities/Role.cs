namespace MovieBookingSystem.Domain.Entities;

public class Role : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public List<Permission> Permissions { get; set; } = [];
    public List<User> Users { get; set; } = [];
}
