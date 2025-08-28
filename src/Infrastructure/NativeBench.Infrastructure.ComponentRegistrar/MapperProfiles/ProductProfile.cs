using AutoMapper;
using NativeBench.Contracts.Contexts.Products;
using NativeBench.Domain.Contexts.Products;

namespace NativeBench.Infrastructure.ComponentRegistrar.MapperProfiles;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductDto>();
    }
}