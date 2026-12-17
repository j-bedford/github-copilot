using AutoMapper;
using OrderManager.API.Entities;
using OrderManager.API.Models;

namespace OrderManager.API.Profiles;

public class OrderProfile : Profile
{
    public OrderProfile()
    {
        CreateMap<Order, OrderDto>()
            .ForMember(dto => dto.OrderLines, options => options.ExplicitExpansion());
        CreateMap<OrderWithOrderLinesForCreationDto, Order>();
    }
}
