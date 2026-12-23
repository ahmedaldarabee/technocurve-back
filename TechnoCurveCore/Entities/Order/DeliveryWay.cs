namespace TechnoCurveCore.Entities.Order
{
    public class DeliveryWay: BaseEntity<int> {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string DeliveryTime { get; set; }
        public DeliveryWay(){

        }

        public DeliveryWay(string name, string description, decimal price, string deliveryTime)
        {
            Name = name;
            Description = description;
            Price = price;
            DeliveryTime = deliveryTime;
        }
    }
}