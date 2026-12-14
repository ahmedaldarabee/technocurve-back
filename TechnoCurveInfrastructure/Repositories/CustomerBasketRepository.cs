using StackExchange.Redis;
using System.Text.Json;
using TechnoCurveCore.Entities;
using TechnoCurveCore.Interfaces;

namespace TechnoCurveInfrastructure.Repositories {
    public class CustomerBasketRepository : ICustomerBasketRepository {

        private readonly IDatabase _redis;

        public CustomerBasketRepository(IConnectionMultiplexer redis){
            this._redis = redis.GetDatabase();
        }

        public async Task<bool> DeleteCustomerBasket(string id){
            try
            {
                if (!string.IsNullOrWhiteSpace(id)){
                    return await this._redis.KeyDeleteAsync(id);
                }
                return false;
            }
            catch{
                //logging must handling here (later for all features)
                throw;
            }
        }

        public async Task<CustomerBasket> GetCustomerBasketAsync(string id){
            try {
                var result = await this._redis.StringGetAsync(id);
                
                if (!string.IsNullOrWhiteSpace(result)){
                    return JsonSerializer.Deserialize<CustomerBasket>(result!)!;
                }
            
                return null;
            }catch{
                throw;
            }            
        }

        // we use it for both operations [ Add and Update ]
       public async Task<CustomerBasket> UpdateCustomerBasketAsync(CustomerBasket basket){
            try {
                var result = await 
                this._redis.StringSetAsync(basket.Id, JsonSerializer.Serialize(basket), TimeSpan.FromDays(3));

                if (result){
                    return await GetCustomerBasketAsync(basket.Id);
                }

                return null;
            }
            catch{
                throw;
            }
        }
    }
}
