namespace NativeBench.Contracts.Contexts.Orders;

public class OrderCreateDto
{
    /// <summary>
    /// Идентификатор пользователя.
    /// </summary>
    public int UserId { get; set; }
    
    /// <summary>
    /// Позиции в заказе.
    /// </summary>
    public IDictionary<int, int>? Products { get; set; }
}