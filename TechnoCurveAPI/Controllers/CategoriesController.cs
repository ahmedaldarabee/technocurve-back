using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using TechnoCurveCore.DTOs;
using TechnoCurveCore.Entities;
using TechnoCurveCore.Interfaces;

namespace TechnoCurveAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : BaseController{
        public CategoriesController(IUnitOfWork work,ILogger<CategoriesController> logger, IMapper mapper) : base(work,logger,mapper){}

        //[HttpGet("get-all")] it will appear as: https//localhost:7198/api/Categories/get-all
        [HttpGet("GetCategories")]
        public async Task<IActionResult> GetCategories() {
            try {
                var IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UnKnown";

                var category = await Work.CategoryRepository.GetAllAsync();

                if (category.Count == 0) 
                    return NotFound("there are no category exists");

                _logger.LogInformation($"all category are sent to this address: {IPAddress} successfully");
                return Ok(category);
            }
            catch (Exception ex) {
                return BadRequest(ex.Message);
            }
        }

        //we needed to implementing ownership policy here to avoid get id of another category
        [HttpGet("GetCategory/{id}")]
        public async Task<IActionResult> GetCategoryById(int id){
            var IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UnKnown";
            try {

                if (id <= 0) return BadRequest($"Oops, your id: {id} must be grater than 0. ");

                var category = await Work.CategoryRepository.GetByIdAsync(id);

                if (category is null)
                    return NotFound("there are no category exists");

                _logger.LogInformation($"category of {id} are sent to this address: {IPAddress} successfully");
                return Ok(category);
            }
            catch (Exception ex){
                _logger.LogError($"Error about getting category of this id {id} this address: {IPAddress} : {ex.Message}");
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("CreateCategory")]
        public async Task<IActionResult> AddCategory(CategoryDTO category) {
            var IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UnKnown";
            try {

                if (category is null || !ModelState.IsValid){
                    return BadRequest("Oops, data that you send it not corrected.");
                }


                var newCategory = new Category { 
                    Name = category.Name,
                    Description = category.Description
                };
                await Work.CategoryRepository.AddAsync(newCategory);

                _logger.LogInformation($"category created of this address: {IPAddress} successfully");
                return Ok(new {
                    message = "category created successfully",
                    created = newCategory
                });
            }
            catch (Exception ex){
                _logger.LogError($"Error about creating new category to this address: {IPAddress} : {ex.Message}");
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("UpdateCategory")]
        public async Task<IActionResult> UpdateCategory(CategoryUpdateDTO category) {
            var IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UnKnown";
            try {

                if (category is null || category.Id <= 0 || !ModelState.IsValid){
                    return BadRequest("Oops, data that you send it not corrected.");
                }

                var isExist = await Work.CategoryRepository.GetByIdAsync(category.Id);

                if (isExist == null){
                    return NotFound($"Oops, category with id {category.Id} does not exist!");
                }

                isExist.Name = category.Name;
                isExist.Description = category.Description;

                await Work.CategoryRepository.UpdateAsync(isExist);

                _logger.LogInformation($"category updated of this address: {IPAddress} successfully");
                return Ok(new { 
                    message = "category updated successfully",
                    updated = category
                });
            }
            catch (Exception ex) {
                _logger.LogError($"Error about updated category to this address: {IPAddress} : {ex.Message}");
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("DeleteCategory/{Id}")]
        public async Task<IActionResult> DeleteCategory(int Id) {
            var IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UnKnown";
            try {

                if (Id <= 0) {
                    return BadRequest($"Oops, your id: {Id} must be grater than 0. ");
                }

                var category = await Work.CategoryRepository.GetByIdAsync(Id);

                if (category == null) {
                    return BadRequest($"Oops, category with id {Id} does not exist!");
                }

                await Work.CategoryRepository.DeleteByIdAsync(Id);

                _logger.LogInformation($"category deleted by this address: {IPAddress} successfully");
                return Ok(new {
                    message = "category deleted successfully",
                    deleted = category
                });
            }
            catch (Exception ex) {
                _logger.LogError($"Error about creating new category to this address: {IPAddress} : {ex.Message}");
                return BadRequest(ex.Message);
            }
        }

    }
}
