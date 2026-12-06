using Models.Entities;

namespace RepositoryLayer.Interfaces;

public interface IPaymentRepository
{
    Task<Payment?> GetPaymentByIdAsync(Guid paymentId, Guid userId);

    Task AddPaymentAsync(Payment payment);

    Task<List<Payment>> GetPaymentHistoryAsync(Guid userId);

    // Processes payment, stock updates and cart clearing atomically.
    Task<Payment> ProcessPaymentAsync(
        Guid paymentId,
        Guid userId,
        PaymentStatus requestedStatus);
}
