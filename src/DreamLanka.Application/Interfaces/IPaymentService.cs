using DreamLanka.Domain.Enums;

namespace DreamLanka.Application.Interfaces;

public interface IPaymentService
{
    Task<object> ProcessCardPaymentAsync(decimal amount, string cardToken, string orderId);
    Task<bool> VerifyPaymentAsync(string transactionId);
    Task<bool> ProcessRefundAsync(string transactionId, decimal amount);
}


