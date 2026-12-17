using TechnoCurveCore.DTOs;
using TechnoCurveCore.Entities;

namespace TechnoCurveCore.Interfaces {
    public interface IProductRepository : IGenericRepository<Product> {
        //for define futures specific methods/services about product class and implement it into repo of infrastructure...
        public Task<ReturnProductDTO> GetAll(ProductQuery productParams);
        public Task<bool> Add(AddProductDTO addProductDTO);
        public Task<bool> Update(UpdateProductDTO updateProductDTO);
        public Task<bool> Delete(Product product);

    }
}
