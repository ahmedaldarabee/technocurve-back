using Microsoft.AspNetCore.Http;
using TechnoCurveCore.Entities;

namespace TechnoCurveCore.DTOs {
    public record ProductDTO {
        public int Id { get; set; }
        public string Name { get; set; } 
        public string Description { get; set; } 
        public decimal NewPrice { get; set; }
        public decimal OldPrice { get; set; }
        public virtual List<PhotoDTO> Photos { get; set; }
        public string? CategoryName { get; set; }
    }

    public record AddProductDTO{
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal NewPrice { get; set; }
        public decimal OldPrice { get; set; }
        public int CategoryId { get; set; }
        public IFormFileCollection Photos { get; set; }
    }

    public record UpdateProductDTO : AddProductDTO {
        public int Id { get; set; }
    }

    public record ReturnProductDTO{
        public List<ProductDTO> Products { get; set; }
        public int TotalCount { get; set; }
    }

    public class ProductQuery {
        public string? Sort { get; set; }
        public int? categoryId { get; set; }
        public int maxPageSize { get; set; } = 6;
        
        private int _pageSize = 3; // prop full

        public int pageSize {
            get { return _pageSize; }
            set { _pageSize = value > maxPageSize ? maxPageSize : value; }
        }
        public int pageNumber { get; set; }
        public string? searchKeyword { get; set; }
    }
}
