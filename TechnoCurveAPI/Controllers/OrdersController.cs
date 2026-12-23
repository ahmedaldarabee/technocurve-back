using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TechnoCurveCore.DTOs;
using TechnoCurveCore.Services;

namespace TechnoCurveAPI.Controllers {
    
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] //that mean [ registered ] users must have valid token to be created order
    public class OrdersController : ControllerBase{

        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService){
            _orderService = orderService;
        }

        [HttpPost("create-order")]
        public async Task<IActionResult> CreateOrder(OrderDTO order){
            if (!ModelState.IsValid){
                return BadRequest("Oops, you must send required properties.");
            }
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrWhiteSpace(userEmail)){
                return BadRequest("Oops, something wrong about your email");
            }

            var createOrder = await this._orderService.CreateOrderAsync(order, userEmail);

            if(createOrder is null){
                return BadRequest("Oops, something wrong about create order");
            }

            return Ok(new {message = "order created successfully"});
        }

        [HttpGet("get-order")]
        public async Task<IActionResult> GetOrderForUser(string email){
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrWhiteSpace(userEmail) || string.IsNullOrWhiteSpace(email)){
                return BadRequest("Oops, something wrong about your email");
            }

            var orderDetails = await this._orderService.GetOrdersAsync( email);

            if (orderDetails is null){
                return BadRequest("Oops, something wrong about getting orders");
            }

            return Ok(orderDetails);
        }


        [HttpGet("getOrderById/{id}")]
        public async Task<IActionResult> GetOrderForUser(int id){
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrWhiteSpace(userEmail) || id < 0){
                return BadRequest("Oops, something wrong about your data");
            }

            var orderDetails = await this._orderService.GetOrderByIdAsync(id,userEmail);

            if (orderDetails is null){
                return BadRequest("Oops, something wrong about getting orders by id");
            }

            return Ok(orderDetails );
        }

        [HttpGet("getDelivery")]
        public async Task<IActionResult> GetDelivery(){
            var delivery = await this._orderService.GetDeliveryInfoAsync();

            if(delivery == null){
                return BadRequest("Oops, something wrong about delivery data");
            }
            
            return Ok(delivery);

        }
    }
}
