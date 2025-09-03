namespace MovieBookingSystem.Domain.Exceptions;

public class FailedToLoginException(string message) : DomainException(message)
{
}
