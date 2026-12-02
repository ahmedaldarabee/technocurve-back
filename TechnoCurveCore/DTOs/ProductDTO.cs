using Microsoft.AspNetCore.Http;

namespace TechnoCurveCore.DTOs {
    public record ProductDTO {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal NewPrice { get; set; }
        public decimal OldPrice { get; set; }
        public virtual List<PhotoDTO> Photos { get; set; } = null!;
        public string? CategoryName { get; set; }
    }

    public record AddProductDTO{
        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public decimal NewPrice { get; set; }

        public decimal OldPrice { get; set; }

        public int CategoryId { get; set; }

        public IFormFileCollection Photos { get; set; }
    }

    public record UpdateProductDTO : AddProductDTO {
        public int Id { get; set; }
    }

}
