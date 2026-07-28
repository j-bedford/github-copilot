using AutoMapper;
using OrderManager.API.Entities;
using OrderManager.API.Models;

namespace OrderManager.API.Profiles;

public class CustomerProfile : Profile
{
    public CustomerProfile()
    {
        CreateMap<Customer, CustomerDto>();
    }
}
