
using AutoMapper;
using Ganss.Xss;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TechnoCurveCore.DTOs;
using TechnoCurveCore.Interfaces;

namespace TechnoCurveAPI.Controllers {
    public class ProductsController : BaseController {
        private readonly IHtmlSanitizer _sanitizer;// to handle Stored - XSS

        public ProductsController(IUnitOfWork work,ILogger<ProductsController> logger,IMapper mapper, IHtmlSanitizer sanitizer) 
            : base(work, logger,mapper, sanitizer){
            this._sanitizer = sanitizer;
        }

        [HttpGet("GetProducts")]
        [EnableRateLimiting("AuthLimiter")]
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
        [EnableRateLimiting("AuthLimiter")]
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

        [HttpPost("AddProduct")]
        [Consumes("multipart/form-data")]
        [EnableRateLimiting("AuthLimiter")]
        public async Task<IActionResult> AddProduct([FromForm] AddProductDTO addProductDTO){
            try {
                if (addProductDTO.Photos is null || addProductDTO.Photos.Count == 0)
                    return BadRequest("At least one photo is required.");

                if (addProductDTO.Photos.Any(photo => photo is null || photo.Length == 0))
                    return BadRequest("Photo files cannot be empty.");

                //here, we do _sanitizer.Sanitize(Fields); to clean received data from any script tag content for handling from Storage-XSS

                var isAdded = await Work.ProductRepository.AddAsync(addProductDTO);

                if (!isAdded)
                    return BadRequest($"Oops, something went wrong about adding new product");                

                return Ok(new { message = "new product is created successfully" });
            }
            catch (Exception ex){
                return BadRequest($"Failed to create product. {ex}");
            }
        }

        [HttpPut("UpdateProduct")]
        [Consumes("multipart/form-data")]
        [EnableRateLimiting("AuthLimiter")]
        public async Task<IActionResult> UpdateProduct([FromForm] UpdateProductDTO updateProductDTO){
            try {
                if (updateProductDTO.Id < 0) return BadRequest($"Oops, your sender id {updateProductDTO.Id} must be grater than 0!"); 
                
                if (updateProductDTO.Photos is null || updateProductDTO.Photos.Count == 0)
                    return BadRequest("At least one photo is required.");

                if (updateProductDTO.Photos.Any(photo => photo is null || photo.Length == 0))
                    return BadRequest("Photo files cannot be empty.");               

                var isUpdated = await Work.ProductRepository.UpdateAsync(updateProductDTO);

                if (!isUpdated)
                    return BadRequest($"Oops, something went wrong about updated new product");

                return Ok(new { message = $"updated is happed successfully to this product {updateProductDTO.Id}" });
            }
            catch (Exception ex){
                return BadRequest($"Failed to update product. {ex}");
            }
        }

        [HttpDelete("DeletedProduct/{Id}")]
        [EnableRateLimiting("AuthLimiter")]
        public async Task<IActionResult> DeletedProduct(int Id){
            try{

                if (Id <= 0) return BadRequest($"Oops, your sender id {Id} must be grater than 0!");

                var product = await Work.ProductRepository.GetByIdAsync(Id,
                    photo => photo.Photos,category=> category.Category);

                if (product == null) return NotFound($"Oops, there is no product found with this Id: {Id} !");

                var isDeleted = await Work.ProductRepository.DeleteAsync(product);

                if(!isDeleted) return NotFound($"Oops, something went wrong about delete product!");

                return Ok(new {message = $"deleted product successfully for this id: {Id}"});
            }
            catch (Exception ex){
                return BadRequest($"Failed to delete product. {ex}");
            }

        }
    }
}
