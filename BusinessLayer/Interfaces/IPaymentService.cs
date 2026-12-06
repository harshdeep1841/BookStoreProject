using Models.DTOs.Payment;

namespace BusinessLayer.Interfaces;

public interface IPaymentService
{
    Task<CreatePaymentResponse> CreatePaymentAsync(Guid userId);

    Task<PaymentResponse> ProcessPaymentAsync(
        Guid userId,
        Guid paymentId,
        ProcessPaymentRequest request);

    Task<PaymentResponse> GetPaymentByIdAsync(
        Guid userId,
        Guid paymentId);

    Task<List<PaymentResponse>> GetPaymentHistoryAsync(Guid userId);
}
