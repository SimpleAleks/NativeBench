using NativeBench.Contracts.Contexts.Orders;

namespace NativeBench.Application.Contexts.Orders.Models;

public class OrderCreateModel
{
    /// <summary>
    /// Статус.
    /// </summary>
    public OrderStatusContracts Status { get; set; }
    
    /// <summary>
    /// Дата создания.
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// Идентификатор пользователя.
    /// </summary>
    public int UserId { get; set; }
    
    /// <summary>
    /// Общая цена заказа.
    /// </summary>
    public decimal TotalPrice { get; set; }
}