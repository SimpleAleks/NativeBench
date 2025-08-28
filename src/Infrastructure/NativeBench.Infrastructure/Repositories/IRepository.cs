using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;

namespace NativeBench.Infrastructure.Repositories;

/// <summary>
/// Базовый репозиторий.
/// </summary>
/// <typeparam name="T">Тип сущности.</typeparam>
public interface IRepository<T>
{
    /// <summary>
    /// Запрос.
    /// </summary>
    /// <returns></returns>
    IQueryable<T> Query();
    
    /// <summary>
    /// Добавляет сущность.
    /// </summary>
    /// <param name="entity">Сущность.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task AddAsync(T entity, CancellationToken cancellationToken);

    /// <summary>
    /// Добавляет коллекцию сущностей.
    /// </summary>
    /// <param name="entities">Сущности.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken);
}