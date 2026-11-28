
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TechnoCurveCore.DTOs;
using TechnoCurveCore.Interfaces;

namespace TechnoCurveAPI.Controllers {
    public class ProductsController : BaseController {
        public ProductsController(IUnitOfWork work,ILogger<ProductsController> logger,IMapper mapper): base(work, logger,mapper){}

        [HttpGet("GetProducts")]
        public async Task<IActionResult> GetProducts(){
            try {

                var IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UnKnown";

                var products = await Work.ProductRepository.GetAllAsync(
                    product => product.Category,
                    product => product.Photos
                );

                if (products.Count == 0)
                    return NotFound("there are no products exists");

                var mappedProducts = _mapper.Map<List<ProductDTO>>(products);

                if (mappedProducts.Count == 0)
                    return NotFound("there are no products exists");

                _logger.LogInformation($"all products are sent to this address: {IPAddress} successfully");
                return Ok(mappedProducts);
            }
            catch (Exception ex){
                return BadRequest(ex.Message);
            }
        }

        //try to implementing ownership policy
        [HttpGet("GetProductById/{id}")]
        public async Task<IActionResult> GetProductById(int id){
            try {

                if (id <= 0) return BadRequest($"Oops, your {id} must be grater than 0");

                var IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UnKnown";

                var products = await Work.ProductRepository.GetByIdAsync(id,
                    product => product.Category,
                    product => product.Photos
                );

                if (products == null)
                    return NotFound($"there are no products exists to this id {id}");

                var mappedProduct = _mapper.Map<ProductDTO>(products);

                if (mappedProduct == null)
                    return NotFound($"something went wrong about getting product to this id {id}");

                _logger.LogInformation($"product of {id} is sent to this address: {IPAddress} successfully");
                return Ok(mappedProduct);
            }
            catch (Exception ex){
                return BadRequest(ex.Message);
            }
        }
    }
}
