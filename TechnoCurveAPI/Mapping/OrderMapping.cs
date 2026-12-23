using AutoMapper;
using TechnoCurveCore.DTOs;
using TechnoCurveCore.Entities.Order;

namespace TechnoCurveAPI.Mapping {
    public class OrderMapping : Profile {
        public OrderMapping() {
            //here we define<source,destination>
            CreateMap<ShippingAddress, ShippingAddressDTO>().ReverseMap();
        }
    }
}
