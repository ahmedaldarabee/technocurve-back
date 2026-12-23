using TechnoCurveCore.DTOs;
using TechnoCurveCore.Entities.Order;

namespace TechnoCurveCore.Services {
    public interface IOrderService {
        Task<Orders> CreateOrderAsync(OrderDTO order, string userEmail);
        Task<IReadOnlyList<Orders>> GetOrdersAsync(string userEmail);
        Task<Orders> GetOrderByIdAsync(int Id, string userEmail);
        Task<IReadOnlyList<DeliveryWay>> GetDeliveryInfoAsync();
    }
}
