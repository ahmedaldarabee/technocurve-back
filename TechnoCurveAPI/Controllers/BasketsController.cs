using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TechnoCurveCore.Entities;
using TechnoCurveCore.Interfaces;

namespace TechnoCurveAPI.Controllers {
    public class BasketsController : BaseController{
        private readonly ILogger<BasketsController> _logger;
        public BasketsController(IUnitOfWork work, ILogger<BasketsController> logger, IMapper mapper) : base(work, logger, mapper){
            this._logger = logger;
        }

        [HttpGet("GetBasketItem/{id}")]
        public async Task<IActionResult> GetBasketItem(string id){
            try {
                if (string.IsNullOrWhiteSpace(id)) 
                    return BadRequest("Oops, your id is not corrected!");

                var basket = await this.Work.CustomerBasket.GetCustomerBasketAsync(id);

                if (basket == null) 
                    return Ok(new CustomerBasket());

                return Ok(basket);
            
            }catch(Exception ex){
                return BadRequest(ex.Message);
            }
        }
        
        [HttpDelete("DeleteBasketItem/{id}")]
        public async Task<IActionResult> DeleteBasketItem(string id){
            try {
                if (string.IsNullOrWhiteSpace(id))
                    return BadRequest("Oops, your id is not corrected!");
                
                var basket = await this.Work.CustomerBasket.DeleteCustomerBasket(id);

                if (!basket)
                    return BadRequest("Oops, something went wrong about deleting customer basket!");

                return Ok(new { message = "basket deleted successfully" });

            }
            catch (Exception ex){
                return BadRequest(ex.Message);
            }
        }
        
        [HttpPost("AddBasketItem")]
        public async Task<IActionResult> AddBasketItem(CustomerBasket basket){
            try{
                if(!ModelState.IsValid)
                    return BadRequest("Oops, your basket data is not corrected!");

                if (basket == null)
                    return BadRequest("Oops, basket object is not corrected!");

                if (string.IsNullOrWhiteSpace(basket.Id))
                    return BadRequest("Oops, your id is not corrected!");
                
                if (basket.basketItems.Count() <= 0)
                    return BadRequest("Oops, can not add an empty basket");

                var result = await this.Work.CustomerBasket.UpdateCustomerBasketAsync(basket);

                if(result == null){
                    return BadRequest("Oops, something went wrong about add customer basket!");
                }

                return Ok(result);

            }
            catch (Exception ex){
                return BadRequest(ex.Message);
            }
        }
    }
}
