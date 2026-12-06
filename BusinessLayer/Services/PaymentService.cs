using BusinessLayer.Interfaces;
using Models.DTOs.Payment;
using Models.Entities;
using RepositoryLayer.Interfaces;
using RepositoryLayer.Interfaces.Repositories;

namespace BusinessLayer.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly ICartRepository _cartRepository;

    public PaymentService(
        IPaymentRepository paymentRepository,
        ICartRepository cartRepository)
    {
        _paymentRepository = paymentRepository;
        _cartRepository = cartRepository;
    }

    public async Task<CreatePaymentResponse> CreatePaymentAsync(Guid userId)
    {
        var cart = await _cartRepository.GetCartByUserIdAsync(userId);

        if (cart == null || !cart.Items.Any())
        {
            throw new InvalidOperationException(
                "Your cart is empty. Add books before creating a payment.");
        }

        var payment = new Payment
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Status = PaymentStatus.Pending,
            PaymentMethod = "Mock",
            CreatedAt = DateTime.UtcNow
        };

        decimal totalAmount = 0;

        foreach (var cartItem in cart.Items)
        {
            var book = await _cartRepository.GetBookByIdAsync(
                cartItem.BookId);

            if (book == null)
            {
                throw new KeyNotFoundException(
                    $"Book with ID {cartItem.BookId} was not found.");
            }

            if (book.Stock < cartItem.Quantity)
            {
                throw new InvalidOperationException(
                    $"Insufficient stock for '{book.Title}'. " +
                    $"Available stock: {book.Stock}.");
            }

            if (book.Price <= 0)
            {
                throw new InvalidOperationException(
                    $"Invalid price for '{book.Title}'.");
            }

            totalAmount += book.Price * cartItem.Quantity;

            payment.Items.Add(new PaymentItem
            {
                BookId = book.Id,
                BookTitle = book.Title,
                UnitPrice = book.Price,
                Quantity = cartItem.Quantity
            });
        }

        if (totalAmount <= 0)
        {
            throw new InvalidOperationException(
                "Payment amount must be greater than zero.");
        }

        payment.Amount = totalAmount;

        await _paymentRepository.AddPaymentAsync(payment);

        return new CreatePaymentResponse
        {
            PaymentId = payment.Id,
            Amount = payment.Amount,
            Status = payment.Status.ToString(),
            CreatedAt = payment.CreatedAt
        };
    }

    public async Task<PaymentResponse> ProcessPaymentAsync(
        Guid userId,
        Guid paymentId,
        ProcessPaymentRequest request)
    {
        if (!Enum.TryParse<PaymentStatus>(
                request.Status,
                true,
                out var requestedStatus) ||
            (requestedStatus != PaymentStatus.Success &&
             requestedStatus != PaymentStatus.Failed))
        {
            throw new InvalidOperationException(
                "Status must be Success or Failed.");
        }

        var payment = await _paymentRepository.ProcessPaymentAsync(
            paymentId,
            userId,
            requestedStatus);

        return MapToResponse(payment);
    }

    public async Task<PaymentResponse> GetPaymentByIdAsync(
        Guid userId,
        Guid paymentId)
    {
        var payment = await _paymentRepository.GetPaymentByIdAsync(
            paymentId,
            userId);

        if (payment == null)
            throw new KeyNotFoundException("Payment not found.");

        return MapToResponse(payment);
    }

    public async Task<List<PaymentResponse>> GetPaymentHistoryAsync(
        Guid userId)
    {
        var payments = await _paymentRepository.GetPaymentHistoryAsync(
            userId);

        return payments.Select(MapToResponse).ToList();
    }

    private static PaymentResponse MapToResponse(Payment payment)
    {
        return new PaymentResponse
        {
            PaymentId = payment.Id,
            Amount = payment.Amount,
            Status = payment.Status.ToString(),
            PaymentMethod = payment.PaymentMethod,
            TransactionReference = payment.TransactionReference,
            CreatedAt = payment.CreatedAt,
            ProcessedAt = payment.ProcessedAt,

            Items = payment.Items.Select(item => new PaymentItemResponse
            {
                BookId = item.BookId,
                BookTitle = item.BookTitle,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity
            }).ToList()
        };
    }
}
