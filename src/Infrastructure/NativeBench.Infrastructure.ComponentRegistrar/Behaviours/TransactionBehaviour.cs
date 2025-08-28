using Mediator;
using Microsoft.EntityFrameworkCore;

namespace NativeBench.Infrastructure.ComponentRegistrar.Behaviours;

/// <summary>
/// Обработчик транзакции для всех запросов.
/// </summary>
/// <typeparam name="TRequest">Тип запроса.</typeparam>
/// <typeparam name="TResponse">Тип результата.</typeparam>
public class TransactionBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IMessage
{
    private readonly DbContext _dbContext;

    /// <summary>
    /// Инициализирует экземпляр <see cref="TransactionBehaviour{TRequest, TResponse}"/>.
    /// </summary>
    public TransactionBehaviour(DbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async ValueTask<TResponse> Handle(TRequest message, MessageHandlerDelegate<TRequest, TResponse> next, CancellationToken cancellationToken)
    {
        var session = _dbContext.Database;
        var isExternalTransactionOpened = session.CurrentTransaction is not null;
        
        try
        {
            if (!isExternalTransactionOpened)
                await session.BeginTransactionAsync(cancellationToken);

            var result = await next(message, cancellationToken);

            await session.CommitTransactionAsync(cancellationToken);

            return result;
        }
        catch(Exception outer)
        {
            try
            {
                // Не откатываем транзакцию если она была, т.к. ее открывал пользовательский код
                if (!isExternalTransactionOpened)
                    await session.RollbackTransactionAsync(cancellationToken);
            }
            catch (Exception inner)
            {
                throw new AggregateException(inner, outer);
            }

            // Выбрасываем оригинальное исключение дальше.
            throw;
        }
    }
}