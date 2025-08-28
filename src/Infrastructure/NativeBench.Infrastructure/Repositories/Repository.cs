using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace NativeBench.Infrastructure.Repositories;

/// <inheritdoc />
public class Repository<T> : IRepository<T> where T : class
{
    /// <summary>
    /// Инициализирует экземпляр <see cref="Repository{T}"/>.
    /// </summary>
    public Repository(DbContext context)
    {
        Context = context;
        DbSet = Context.Set<T>();
    }
    
    protected DbContext Context { get; }
    private DbSet<T> DbSet { get; }

    /// <inheritdoc />
    public IQueryable<T> Query() => DbSet;

    /// <inheritdoc />
    public Task AddAsync(T entity, CancellationToken cancellationToken)
    {
        DbSet.Add(entity);
        return Context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken)
    {
        DbSet.AddRange(entities);
        return Context.SaveChangesAsync(cancellationToken);
    }
}