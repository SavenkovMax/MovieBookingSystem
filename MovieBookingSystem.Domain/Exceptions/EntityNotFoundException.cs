namespace MovieBookingSystem.Domain.Exceptions;

public class EntityNotFoundException(string name, object key) : DomainException($"{name} (key: {key}) was not found")
{
    public string EntityName { get; set; } = name;
}
