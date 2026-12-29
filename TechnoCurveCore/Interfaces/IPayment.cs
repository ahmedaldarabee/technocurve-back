using TechnoCurveCore.Entities;

namespace TechnoCurveCore.Interfaces {
    public interface IPayment {
        Task<CustomerBasket> CreatePaymentAsync(string basketId,int deliveryMethodId);
    }
}
