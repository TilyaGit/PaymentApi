namespace Core.Interfaces
{
    public interface IPaymentRepository
    {
        Task<string> MakePaymentTransactionAsync(int userId, decimal amount);
    }
}
