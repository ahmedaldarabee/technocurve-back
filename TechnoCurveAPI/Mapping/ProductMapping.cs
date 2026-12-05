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

            //here, we needed to do ignore to the photos part throw mapping because in Product class that be as list of string and in AddProductDTO that be as IFormFileCollection so we will handle this part manually to avoid show an error 
            CreateMap<Photo, PhotoDTO>().ReverseMap();
            
            CreateMap<AddProductDTO, Product>()
            .ForMember(product => product.Photos, options => options.Ignore()).ReverseMap();

            CreateMap<UpdateProductDTO, Product>()
            .ForMember(product => product.Photos, options => options.Ignore()).ReverseMap();

        }
    }
}
