using TechnoCurveCore.DTOs;
using TechnoCurveCore.Entities;

namespace TechnoCurveCore.Interfaces {
    public interface IProductRepository : IGenericRepository<Product> {
        //for define futures specific methods/services about product class and implement it into repo of infrastructure...
        public Task<ReturnProductDTO> GetAllAsync(ProductQuery productParams);
        public Task<bool> AddAsync(AddProductDTO addProductDTO);
        public Task<bool> UpdateAsync(UpdateProductDTO updateProductDTO);
        public Task<bool> DeleteAsync(Product product);

    }
}
