using AutoMapper;
using TechnoCurveCore.DTOs;
using TechnoCurveCore.Entities;

namespace TechnoCurveAPI.Mapping {
    public class ProductMapping : Profile {
        public ProductMapping(){
            //Product [ Source ], ProductDTO [ Destination ]
            CreateMap<Product, ProductDTO>()
                .ForMember(
                productCat => productCat.CategoryName,
                options => options.MapFrom(product => product.Category.Name)
                ).ReverseMap();

            CreateMap<Photo, PhotoDTO>().ReverseMap();
        }
    }
}
