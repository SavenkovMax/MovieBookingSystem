using MovieBookingSystem.Domain.Entities;

namespace MovieBookingSystem.Domain.Interfaces.Services;

public interface IPaymentService
{
    Task<Payment> ProcessPaymentAsync(int bookingId, PaymentMethod method, CancellationToken cancellationToken = default); 
    Task RefundPaymentAsync(int paymentId, CancellationToken cancellationToken = default);
}
