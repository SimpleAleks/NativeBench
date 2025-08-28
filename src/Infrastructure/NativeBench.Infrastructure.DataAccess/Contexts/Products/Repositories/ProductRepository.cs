using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using NativeBench.Application.Contexts.Products.Repositories;
using NativeBench.Contracts.Contexts.Products;
using NativeBench.Domain.Contexts.Products;
using NativeBench.Infrastructure.Repositories;

namespace NativeBench.Infrastructure.DataAccess.Contexts.Products.Repositories;

/// <inheritdoc />
public class ProductRepository : IProductRepository
{
    private readonly IRepository<Product> _repository;
    private readonly IMapper _mapper;

    /// <summary>
    /// Инициализирует экземпляр <see cref="ProductRepository"/>.
    /// </summary>
    public ProductRepository(IRepository<Product> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    /// <inheritdoc />
    public Task<ProductDto[]> GetByIdsAsync(ICollection<int> ids, CancellationToken cancellationToken)
    {
        return _repository.Query()
            .Where(x => ids.Contains(x.Id))
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
            .ToArrayAsync(cancellationToken);
    }
}