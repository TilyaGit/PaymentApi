using Core.Interfaces;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;

    public PaymentService(IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public async Task<string> ProcessPaymentAsync(int userId, decimal paymentAmount)
    {
        return await _paymentRepository.MakePaymentTransactionAsync(userId, paymentAmount);
    }
}
