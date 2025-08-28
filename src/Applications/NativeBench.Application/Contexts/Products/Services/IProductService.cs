using NativeBench.Contracts.Contexts.Products;

namespace NativeBench.Application.Contexts.Products.Services;

/// <summary>
/// Сервис для работы с продуктами.
/// </summary>
public interface IProductService
{
    /// <summary>
    /// Получить продукты по идентификаторам.
    /// </summary>
    /// <param name="ids">Идентификаторы.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Массив моделей продуктов.</returns>
    Task<ProductDto[]> GetByIdsAsync(ICollection<int> ids, CancellationToken cancellationToken);
}