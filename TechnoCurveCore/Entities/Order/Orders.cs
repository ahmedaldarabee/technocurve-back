namespace TechnoCurveCore.Entities.Order {
    public class Orders:BaseEntity<int> {
        //BaseEntity<int> that be about order id
        public string buyerEmail { get; set; }
        public decimal subTotal { get; set; }
        public DateTime orderDate { get; set; } = DateTime.UtcNow;

        //here user address information
        public ShippingAddress shippingAddress { get; set; }
        //here information about delivery third-party of our products to specific customer.

        public DeliveryWay deliveryWay { get; set; }
        public IReadOnlyList<OrderItem> orderItems { get; set; }
        public Status status { get; set; } = Status.Pending;
        public string PaymentIntentId { get; set; }

        public Orders(){}

        public Orders(string buyerEmail, decimal subTotal,ShippingAddress shippingAddress, DeliveryWay deliveryWay, IReadOnlyList<OrderItem> orderItems,string paymentIntentId){
            this.buyerEmail = buyerEmail;
            this.subTotal = subTotal;
            this.shippingAddress = shippingAddress;
            this.deliveryWay = deliveryWay;
            this.orderItems = orderItems;
            this.PaymentIntentId = paymentIntentId;
        }

        public decimal GetTotalOrderPrice(){
            return this.subTotal + this.deliveryWay.Price;
        }
    }
}
