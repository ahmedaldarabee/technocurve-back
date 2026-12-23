namespace TechnoCurveCore.Entities {
    public class BasketItem {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; } // that represent final quantity 
        public decimal Price { get; set; }
    }
}