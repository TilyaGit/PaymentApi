using Core.Interfaces;
using Core.Models;
using Infrastructure.Data;

public class PaymentRepository : IPaymentRepository
{
    private readonly AppDbContext _context;

    public PaymentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<string> MakePaymentTransactionAsync(int userId, decimal amount)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return "User not found.";

            if (user.Balance < amount)
                return "Insufficient funds.";

            user.Balance -= amount;
            _context.Users.Update(user);

            var payment = new Payment
            {
                UserId = userId,
                Amount = amount,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Payments.AddAsync(payment);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return "Payment successful.";
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return $"Payment failed: {ex.Message}";
        }
    }
}
