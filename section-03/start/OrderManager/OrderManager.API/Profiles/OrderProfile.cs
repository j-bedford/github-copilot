using AutoMapper;
using OrderManager.API.Entities;
using OrderManager.API.Models;

namespace OrderManager.API.Profiles;

public class OrderProfile : Profile
{
    public OrderProfile()
    {
        CreateMap<Order, OrderDto>();
        CreateMap<OrderWithOrderLinesForCreationDto, Order>();
    }
}
