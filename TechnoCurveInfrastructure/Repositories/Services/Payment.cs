using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Stripe;
using TechnoCurveCore.Entities;
using TechnoCurveCore.Interfaces;
using TechnoCurveInfrastructure.Data;

namespace TechnoCurveInfrastructure.Repositories.Services {
    public class Payment : IPayment {

        private readonly IUnitOfWork _work;
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;


        public Payment(IUnitOfWork work, AppDbContext context, IConfiguration config){
            this._work = work;
            _context = context;
            _config = config;
        }

        public async Task<CustomerBasket> CreatePaymentAsync(string basketId, int deliveryMethodId){

            var basket = await this._work.CustomerBasket.GetCustomerBasket(basketId);
            var delivery = await this._context.DeliveryWays
                .AsNoTracking()
                .FirstOrDefaultAsync(delivery => delivery.Id == deliveryMethodId);
            
            if(basket == null)
                return null;

            if (delivery == null)
                return null;

            decimal shippingPrice = delivery.Price;            
            
            //this part exist where if user try to change price from inspect or another way, we use corrected value from our db.
            foreach (var item in basket.basketItems){
                var product = await this._work.ProductRepository.GetById(item.Id);
                item.Price = product.NewPrice;
            }

            var APISecretKey = this._config["Stipe:SecretKey"];
            StripeConfiguration.ApiKey = APISecretKey;

            PaymentIntentService paymentIntentService = new PaymentIntentService();
            PaymentIntent intent = new PaymentIntent();

            if (string.IsNullOrWhiteSpace(basket.PaymentIntentId)){
                //here we will create new payment process

                PaymentIntentCreateOptions options = new PaymentIntentCreateOptions(){
                    // Price*100 to get value without comma like from 12.33 to 1233
                    Amount = (long)basket.basketItems.Sum(m => ((m.Price * 100) * m.Quantity)) + (long)(shippingPrice * 100),
                    Currency="USD",
                    AllowedPaymentMethodTypes = new List<string> { "card"}
                };

                intent = await paymentIntentService.CreateAsync(options);
                basket.PaymentIntentId = intent.Id;
                basket.ClientSecret = intent.ClientSecret;
            }
            else {
                PaymentIntentUpdateOptions options = new PaymentIntentUpdateOptions(){
                    Amount = (long)basket.basketItems.Sum(m => ((m.Price * 100) * m.Quantity)) + (long)(shippingPrice * 100),
                };
                await paymentIntentService.UpdateAsync(basket.PaymentIntentId,options);
            }

            await this._work.CustomerBasket.UpdateCustomerBasket(basket);
            return basket;
        }
    }
}
