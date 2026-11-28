using AutoMapper;
using TechnoCurveCore.DTOs;
using TechnoCurveCore.Entities;

namespace TechnoCurveAPI.Mapping {
    public class CategoryMapping : Profile {
        public CategoryMapping() {
            CreateMap<CategoryDTO, Category>().ReverseMap();
            CreateMap<CategoryUpdateDTO, Category>().ReverseMap();
        }
    }
}
