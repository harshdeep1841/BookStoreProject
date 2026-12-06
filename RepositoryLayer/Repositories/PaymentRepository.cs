using System.Data;
using Microsoft.EntityFrameworkCore;
using Models.Entities;
using RepositoryLayer.Context;
using RepositoryLayer.Interfaces;

namespace RepositoryLayer.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly BookStoreDbContext _context;

    public PaymentRepository(BookStoreDbContext context)
    {
        _context = context;
    }

    public async Task<Payment?> GetPaymentByIdAsync(
        Guid paymentId,
        Guid userId)
    {
        return await _context.Payments
            .Include(payment => payment.Items)
            .AsNoTracking()
            .FirstOrDefaultAsync(payment =>
                payment.Id == paymentId &&
                payment.UserId == userId);
    }

    public async Task AddPaymentAsync(Payment payment)
    {
        await _context.Payments.AddAsync(payment);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Payment>> GetPaymentHistoryAsync(Guid userId)
    {
        return await _context.Payments
            .Include(payment => payment.Items)
            .AsNoTracking()
            .Where(payment => payment.UserId == userId)
            .OrderByDescending(payment => payment.CreatedAt)
            .ToListAsync();
    }

    public async Task<Payment> ProcessPaymentAsync(
        Guid paymentId,
        Guid userId,
        PaymentStatus requestedStatus)
    {
        if (requestedStatus != PaymentStatus.Success &&
            requestedStatus != PaymentStatus.Failed)
        {
            throw new InvalidOperationException(
                "Payment status must be Success or Failed.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        try
        {
            var payment = await _context.Payments
                .Include(p => p.Items)
                .FirstOrDefaultAsync(p =>
                    p.Id == paymentId &&
                    p.UserId == userId);

            if (payment == null)
                throw new KeyNotFoundException("Payment not found.");

            if (payment.Status != PaymentStatus.Pending)
            {
                throw new InvalidOperationException(
                    "This payment has already been processed.");
            }

            if (requestedStatus == PaymentStatus.Failed)
            {
                payment.Status = PaymentStatus.Failed;
                payment.ProcessedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return payment;
            }

            // Load the user's current cart and its items.
            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.Items.Any())
            {
                throw new InvalidOperationException(
                    "Cart is empty. Cannot complete payment.");
            }

            // Ensure the cart has not changed since payment creation.
            var cartItemsMatch =
                cart.Items.Count == payment.Items.Count &&
                cart.Items.All(cartItem =>
                    payment.Items.Any(paymentItem =>
                        paymentItem.BookId == cartItem.BookId &&
                        paymentItem.Quantity == cartItem.Quantity));

            if (!cartItemsMatch)
            {
                throw new InvalidOperationException(
                    "Your cart has changed since payment creation. " +
                    "Please create a new payment.");
            }

            var bookIds = payment.Items
                .Select(item => item.BookId)
                .Distinct()
                .ToList();

            var books = await _context.Books
                .Where(book => bookIds.Contains(book.Id))
                .ToListAsync();

            if (books.Count != bookIds.Count)
            {
                throw new InvalidOperationException(
                    "One or more books are no longer available.");
            }

            // Validate stock for every book before deducting anything.
            foreach (var paymentItem in payment.Items)
            {
                var book = books.First(b => b.Id == paymentItem.BookId);

                if (book.Stock < paymentItem.Quantity)
                {
                    throw new InvalidOperationException(
                        $"Insufficient stock for '{book.Title}'. " +
                        $"Available stock: {book.Stock}.");
                }
            }

            // Deduct stock only after all items pass validation.
            foreach (var paymentItem in payment.Items)
            {
                var book = books.First(b => b.Id == paymentItem.BookId);
                book.Stock -= paymentItem.Quantity;
            }

            // Mark payment successful.
            payment.Status = PaymentStatus.Success;
            payment.ProcessedAt = DateTime.UtcNow;
            payment.TransactionReference =
                $"MOCK-{Guid.NewGuid():N}";

            // Clear cart within the same transaction.
            _context.CartItems.RemoveRange(cart.Items);
            cart.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return payment;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
