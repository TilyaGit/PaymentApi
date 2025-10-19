namespace Core.Interfaces
{
    public interface IPaymentService
    {
        Task<string> ProcessPaymentAsync(int userId, decimal paymentAmount);
    }
}
