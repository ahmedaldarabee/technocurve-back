using AutoMapper;
using TechnoCurveCore.DTOs;
using TechnoCurveCore.Entities;
using TechnoCurveCore.Entities.Order;

namespace TechnoCurveAPI.Mapping {
    public class OrderMapping : Profile {
        //define mapping rules where the implementation it will apply once do  this._mapper.Map<destination>(source);
        public OrderMapping() {
            //here we define<source,destination>
            //when you want to handle difference data type between src and des you must handle it by using for member to define corrected and matched data.
            
            CreateMap<Orders, ReturnOrderDTO>()
            .ForMember(des => des.deliveryWay,mf => mf.MapFrom(src => src.deliveryWay.Name))    
            .ReverseMap();
            CreateMap<ShippingAddress, ShippingAddressDTO>().ReverseMap();
            CreateMap<OrderItem, OrderItemDTO>().ReverseMap();
            CreateMap<Address, ShippingAddressDTO>().ReverseMap();

        }
    }
}
