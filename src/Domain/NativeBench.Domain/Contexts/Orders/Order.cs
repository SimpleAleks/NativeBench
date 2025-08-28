using NativeBench.Domain.Contexts.Products;
using NativeBench.Domain.Contexts.Users;

namespace NativeBench.Domain.Contexts.Orders;

/// <summary>
/// Заказ.
/// </summary>
public class Order
{
    /// <summary>
    /// Идентификатор.
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Статус.
    /// </summary>
    public OrderStatus Status { get; set; }
    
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
    
    /// <summary>
    /// Пользователь.
    /// </summary>
    public User? User { get; set; }
    
    /// <summary>
    /// Продукты в заказе.
    /// </summary>
    public List<Product>? Products { get; set; }
    
    /// <summary>
    /// Позиции в заказе.
    /// </summary>
    public List<OrderItem>? OrderItems { get; set; }
}