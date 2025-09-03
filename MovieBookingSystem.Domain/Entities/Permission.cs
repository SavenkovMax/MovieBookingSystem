namespace MovieBookingSystem.Domain.Entities;

public class Permission : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public List<Role> Roles { get; set; } = [];
}
