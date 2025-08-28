using NativeBench.Domain.Contexts.Products;

namespace NativeBench.Domain.Contexts.Orders;

/// <summary>
/// Позиция в заказе.
/// </summary>
public class OrderItem
{
    /// <summary>
    /// Идентификатор заказа.
    /// </summary>
    public int OrderId { get; set; }
    
    /// <summary>
    /// Идентификатор продукта.
    /// </summary>
    public int ProductId { get; set; }
    
    /// <summary>
    /// Кол-во.
    /// </summary>
    public int Quantity { get; set; }
    
    /// <summary>
    /// Продукт.
    /// </summary>
    public Product? Product { get; set; }
    
    /// <summary>
    /// Заказ.
    /// </summary>
    public Order? Order { get; set; }
}