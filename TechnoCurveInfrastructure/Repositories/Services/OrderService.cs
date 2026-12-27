using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TechnoCurveCore.DTOs;
using TechnoCurveCore.Entities.Order;
using TechnoCurveCore.Interfaces;
using TechnoCurveCore.Services;
using TechnoCurveInfrastructure.Data;

namespace TechnoCurveInfrastructure.Repositories.Services {

    public class OrderService : IOrderService {
        private readonly AppDbContext _context;
        private readonly IUnitOfWork _unitOFWork;
        private readonly IMapper _mapper;
        public OrderService(){}

        public OrderService(AppDbContext context, IUnitOfWork unitOFWork, IMapper mapper){
            _context = context;
            _unitOFWork = unitOFWork;
            _mapper = mapper;
        }

        public async Task<Orders> CreateOrderAsync(OrderDTO order, string userEmail){
            var delivery =
            await this._context.DeliveryWays.FirstOrDefaultAsync(info => info.Id == order.deliveryId);

            if (delivery == null)
                return null;

            var basket = await this._unitOFWork.CustomerBasket.GetCustomerBasket(order.basketId);

            if(basket == null){
                return null;
            }

            List<OrderItem> products = new List<OrderItem>();

            foreach (var item in basket.basketItems){
                var product = await this._unitOFWork.ProductRepository.GetById(item.Id);
                //item.Image: here that represent main image not list of images
                var orderItem =
                new OrderItem(product.Id,item.Image,product.Name,item.Price,item.Quantity);
                products.Add(orderItem);
            }
            
            var shipping = this._mapper.Map<ShippingAddress>(order.shippingAddress);

            var subTotal = products.Sum(product => product.Price * product.Quantity);

            var createdOrder =
            new Orders(userEmail, subTotal, shipping, delivery, products);

            await this._context.Orders.AddAsync(createdOrder);
            await this._context.SaveChangesAsync();

            //after we create order and all operations that be success , we will remove basket items from database.
            await this._unitOFWork.CustomerBasket.DeleteCustomerBasket(order.basketId);
            return createdOrder;
        }

        public async Task<IReadOnlyList<DeliveryWay>> GetDeliveryInfoAsync(){

            var delivery = await this._context.DeliveryWays.AsNoTracking().ToListAsync();
            if(delivery == null){
                return null;
            }

            return delivery;
        }

        public async Task<ReturnOrderDTO> GetOrderByIdAsync(int Id, string userEmail){
            var order = await this._context.Orders
            .Where(order => order.Id == Id && order.buyerEmail == userEmail)
            .Include(item => item.orderItems)
            .Include(delivery => delivery.deliveryWay)
            .FirstOrDefaultAsync();

            if (order is null) 
                return null;

            var mappedOrder = this._mapper.Map<ReturnOrderDTO>(order);

            if (mappedOrder is null)
                return null;

            return mappedOrder;
        }

        //For Users
        public async Task<IReadOnlyList<ReturnOrderDTO>> GetOrdersAsync(string userEmail){

            var order = await this._context.Orders
            .Where(order => order.buyerEmail == userEmail)
            .Include(item => item.orderItems)
            .Include(delivery => delivery.deliveryWay)
            .ToListAsync(); 

            if (order is null)
                return null;

            var mappedOrder = this._mapper.Map<IReadOnlyList<ReturnOrderDTO>>(order);

            if (mappedOrder is null)
                return null;

            return mappedOrder;
        }
    }
}
