using TechnoCurveCore.Entities;

namespace TechnoCurveCore.Interfaces {
    public interface ICustomerBasketRepository {
        public Task<CustomerBasket> GetCustomerBasketAsync(string id);
        public Task<bool> DeleteCustomerBasket(string id);
        public Task<CustomerBasket> UpdateCustomerBasketAsync(CustomerBasket basket);
    }
}
