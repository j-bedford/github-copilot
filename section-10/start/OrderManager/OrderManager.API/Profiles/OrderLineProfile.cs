using AutoMapper;
using OrderManager.API.Entities;
using OrderManager.API.Models;

namespace OrderManager.API.Profiles;

public class OrderLineProfile : Profile
{
    public OrderLineProfile()
    {
        CreateMap<OrderLine, OrderLineDto>();
        CreateMap<OrderLineForCreationDto, OrderLine>();
    }
}
