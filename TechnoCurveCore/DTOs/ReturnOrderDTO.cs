using TechnoCurveCore.Entities.Order;

namespace TechnoCurveCore.DTOs {
    public record ReturnOrderDTO {
        public int Id { get; set; }
        public string buyerEmail { get; set; }
        public decimal subTotal { get; set; }
        public DateTime orderDate { get; set; }
        public decimal Total { get; set; }

        public ShippingAddress shippingAddress { get; set; }

        public string deliveryWay { get; set; }
        public IReadOnlyList<OrderItemDTO> orderItems { get; set; }
        public string status { get; set; }
    }

    public record OrderItemDTO{
        public int ProductItemId { get; set; }
        public string ProductImage { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
