namespace TechnoCurveCore.Entities.Order {
    public class OrderItem:BaseEntity<int> {
        public int ProductItemId { get; set; }
        public string ProductImage { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public OrderItem(){}

        public OrderItem(int productItemId, string productImage, string productName, decimal price, int quantity)
        {
            ProductItemId = productItemId;
            ProductImage = productImage;
            ProductName = productName;
            Price = price;
            Quantity = quantity;
        }
    }
}