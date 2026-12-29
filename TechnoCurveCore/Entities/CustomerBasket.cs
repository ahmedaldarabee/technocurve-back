namespace TechnoCurveCore.Entities {

    public class CustomerBasket {
        public string Id { get; set; }//key
        public string? PaymentIntentId { get; set; }
        public string? ClientSecret { get; set; }
        public List<BasketItem> basketItems { get; set; } = new List<BasketItem>(); //value

        public CustomerBasket(){
        }

        //public CustomerBasket(string id)
        //{
        //    this.Id = id;
        //}
    }
}
