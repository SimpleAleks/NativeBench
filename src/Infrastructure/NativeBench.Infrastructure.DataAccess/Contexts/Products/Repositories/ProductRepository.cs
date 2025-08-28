using Microsoft.EntityFrameworkCore;
using NativeBench.Application.Contexts.Products.Repositories;
using NativeBench.Contracts.Contexts.Products;
using NativeBench.Domain.Contexts.Products;
using NativeBench.Infrastructure.MapperConfiguration;
using NativeBench.Infrastructure.Repositories;

namespace NativeBench.Infrastructure.DataAccess.Contexts.Products.Repositories;

/// <inheritdoc />
public class ProductRepository : IProductRepository
{
    private readonly IRepository<Product> _repository;

    /// <summary>
    /// Инициализирует экземпляр <see cref="ProductRepository"/>.
    /// </summary>
    public ProductRepository(IRepository<Product> repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    public Task<ProductDto[]> GetByIdsAsync(ICollection<int> ids, CancellationToken cancellationToken)
    {
        return _repository.Query()
            .Where(x => ids.Contains(x.Id))
            .ProjectTo<Product, ProductDto>()
            .ToArrayAsync(cancellationToken);
    }
}