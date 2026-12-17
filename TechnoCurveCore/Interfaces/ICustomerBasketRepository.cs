using TechnoCurveCore.Entities;

namespace TechnoCurveCore.Interfaces {
    public interface ICustomerBasketRepository {
        public Task<CustomerBasket> GetCustomerBasket(string id);
        public Task<bool> DeleteCustomerBasket(string id);
        public Task<CustomerBasket> UpdateCustomerBasket(CustomerBasket basket);
    }
}
