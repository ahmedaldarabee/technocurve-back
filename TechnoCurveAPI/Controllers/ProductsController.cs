
using Microsoft.AspNetCore.Mvc;
using TechnoCurveCore.Interfaces;

namespace TechnoCurveAPI.Controllers {
    public class ProductsController : BaseController {
        public ProductsController(IUnitOfWork work, ILogger<ProductsController> logger) : base(work, logger){}

        [HttpGet("GetProducts")]
        public async Task<IActionResult> GetProducts(){
            try {

                var IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UnKnown";

                var product = await Work.ProductRepository.GetAllAsync(
                    product => product.Category,
                    product => product.Photos
                );

                if (product is null)
                    return NotFound("there are no category exists");

                _logger.LogInformation($"all category are sent to this address: {IPAddress} successfully");
                return Ok(product);

            }
            catch (Exception ex){
                return BadRequest(ex.Message);
            }
        }
    }
}
