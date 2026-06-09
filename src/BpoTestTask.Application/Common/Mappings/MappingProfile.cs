using AutoMapper;
using BpoTestTask.Application.Orders.Models;
using BpoTestTask.Application.Products.Models;
using BpoTestTask.Application.Users.Models;
using BpoTestTask.Domain.Entities;

namespace BpoTestTask.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, CustomerDto>()
            .ForMember(
                d => d.Permissions,
                opt => opt.MapFrom(s => s.UserPermissions
                    .Select(up => up.Permission.Code)
                    .OrderBy(code => code)
                    .ToList()));

        CreateMap<Product, ProductDto>();

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(d => d.ProductName, opt => opt.MapFrom(s => s.Product.Name))
            .ForMember(d => d.TotalPrice, opt => opt.MapFrom(s => s.Quantity * s.UnitPrice));

        CreateMap<Order, OrderDto>()
            .ForMember(d => d.Items, opt => opt.MapFrom(s => s.Items));
    }
}
