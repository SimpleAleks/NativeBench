using NativeBench.Application.Contexts.Products.Repositories;
using NativeBench.Contracts.Contexts.Products;

namespace NativeBench.Application.Contexts.Products.Services;

/// <inheritdoc />
public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    /// <summary>
    /// Инициализирует экземпляр <see cref="ProductService"/>.
    /// </summary>
    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    /// <inheritdoc />
    public Task<ProductDto[]> GetByIdsAsync(ICollection<int> ids, CancellationToken cancellationToken)
    {
        return _productRepository.GetByIdsAsync(ids, cancellationToken);
    }
}