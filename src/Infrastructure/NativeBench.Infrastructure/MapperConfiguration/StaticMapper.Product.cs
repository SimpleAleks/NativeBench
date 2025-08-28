using NativeBench.Contracts.Contexts.Products;
using NativeBench.Domain.Contexts.Products;

namespace NativeBench.Infrastructure.MapperConfiguration;

public partial class StaticMapper
{
    private static partial ProductDto MapToProductDto(Product product);
    public static partial IQueryable<ProductDto> ProjectToProductDto(this IQueryable<Product> product);
}