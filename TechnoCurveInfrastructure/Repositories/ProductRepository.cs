using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using TechnoCurveCore.DTOs;
using TechnoCurveCore.Entities;
using TechnoCurveCore.Interfaces;
using TechnoCurveCore.Services;
using TechnoCurveInfrastructure.Data;

namespace TechnoCurveInfrastructure.Repositories {
    public class ProductRepository : GenericRepository<Product>, IProductRepository {
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;
        private readonly IImageManagementService _imgService;

        public ProductRepository(AppDbContext context, IMapper mapper,IImageManagementService imgService) : base(context){
            this._mapper = mapper;
            this._context = context;
            this._imgService = imgService;
        }
 
        public async Task<bool> AddAsync(AddProductDTO productDTO){
            try {
                bool addResult = false;
                if (productDTO == null) throw new ArgumentException("No images were saved.");

                var mappedProduct = this._mapper.Map<Product>(productDTO);
                if (mappedProduct == null)
                    throw new InvalidOperationException("Failed to map product.");

                await this._context.products.AddAsync(mappedProduct);
                await this._context.SaveChangesAsync();

                var imgPaths = await this._imgService.AddImageAsync(productDTO.Photos, productDTO.Name);
                if (imgPaths == null || imgPaths.Count == 0)
                    throw new InvalidOperationException("No images were saved.");

                //manual mapping 
                var photos = imgPaths.Select(path => new Photo{
                    ImgName = path,
                    productId = mappedProduct.Id
                }).ToList();
                addResult = true;
                await _context.photos.AddRangeAsync(photos);
                await _context.SaveChangesAsync();
                return addResult;
            }
            catch (Exception) {               
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Product product){
            try {
                var isDeleted = false;

                var ourProduct = await _context.products
                    .Include(cat => cat.Category)
                    .Include(photo => photo.Photos)
                    .FirstOrDefaultAsync(pro => pro.Id == product.Id);

                if(ourProduct != null){
                    if (ourProduct.Photos != null && ourProduct.Photos.Count > 0) {                    
                        foreach (var item in ourProduct.Photos) 
                            this._imgService.DeleteImage(item.ImgName);

                        _context.photos.RemoveRange(ourProduct.Photos);
                    }

                    _context.products.Remove(ourProduct);
                    await _context.SaveChangesAsync();
                    isDeleted = true;
                }

                return isDeleted;
            }
            catch (Exception){
                throw;
            }
        }

        public async Task<bool> UpdateAsync(UpdateProductDTO productDTO){
            try {
                var updateResult = false;
                if (productDTO == null) throw new ArgumentException("Oops, product can not be null!");

                var product = await _context.products
                    .Include(model => model.Category)
                    .Include(model => model.Photos)
                    .FirstOrDefaultAsync(model => model.Id == productDTO.Id);

                if (product != null){
                    var mappedProduct = this._mapper.Map(productDTO, product);

                    var photos = await _context.photos
                        .Where(model => model.productId == productDTO.Id)
                        .ToListAsync();

                    //if there is an images exist in our db, delete it!
                    if(photos != null && photos?.Count > 0) {
                        foreach (var photo in photos){
                            this._imgService.DeleteImage(photo.ImgName);
                        }
                        this._context.photos.RemoveRange(photos);
                    }

                   var paths = await this._imgService.AddImageAsync(productDTO.Photos,productDTO.Name);

                    var images = paths.Select(path => new Photo {
                        ImgName = path,
                        productId = product.Id
                    }).ToList();
                    
                    await this._context.photos.AddRangeAsync(images);
                    await this._context.SaveChangesAsync();

                    updateResult = true;
                }

                return updateResult;
            }
            catch (Exception){
                throw;
            }
        }

        public async Task<ReturnProductDTO> GetAllAsync(ProductQuery productParams){
            try{
                //here, projection way that be better than include ?
                var query = this._context.products
                .Include(model => model.Category)
                .Include(model => model.Photos)
                .AsNoTracking();

                bool isExist = 
                this._context.products.Any(pro => pro.CategoryId == productParams.categoryId);

                //Searching
                if (!string.IsNullOrWhiteSpace(productParams.searchKeyword)){

                    var words = productParams.searchKeyword.Split(" ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                    query = query.Where(
                    pro => 
                           words.All(key => pro.Name.ToLower().Contains(key.ToLower()) ||
                           pro.Description.ToLower().Contains(key.ToLower())
                        )
                    );
                }

                //filtering by category id
                if (isExist)
                    query = query.Where(product=> product.CategoryId == productParams.categoryId);
                
                //sorting
                if (!string.IsNullOrWhiteSpace(productParams.Sort)){
                    query = productParams.Sort switch {
                        "PriceAs" => query.OrderBy(product => product.NewPrice),
                        "PriceDs" => query.OrderByDescending(product => product.NewPrice),
                        _ => query.OrderBy(product => product.Name),
                    };
                }

                ReturnProductDTO returnedProductDTO = new ReturnProductDTO();

                returnedProductDTO.TotalCount = query.Count();

                query = query.Skip((productParams.pageSize) * (productParams.pageNumber - 1)).Take(productParams.pageSize);

                returnedProductDTO.Products = this._mapper.Map<List<ProductDTO>>(query);
                return returnedProductDTO;
            }
            catch (Exception){
                throw;
            }
        }
        
    }
}
