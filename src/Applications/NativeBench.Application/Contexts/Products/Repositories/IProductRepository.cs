using NativeBench.Contracts.Contexts.Products;

namespace NativeBench.Application.Contexts.Products.Repositories;

/// <summary>
/// Репозиторий продуктов.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Получить продукты по идентификаторам.
    /// </summary>
    /// <param name="ids">Список идентификаторов.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Массив продуктов.</returns>
    Task<ProductDto[]> GetByIdsAsync(ICollection<int> ids, CancellationToken cancellationToken);
}