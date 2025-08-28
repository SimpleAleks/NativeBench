using NativeBench.Contracts.Contexts.Products;
using NativeBench.Contracts.Contexts.Users;

namespace NativeBench.Contracts.Contexts.Orders;

/// <summary>
/// Полная информация о заказе.
/// </summary>
public class OrderFullDto
{
    /// <summary>
    /// Идентификатор.
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Статус заказа.
    /// </summary>
    public OrderStatusContracts? State { get; set; }
    
    /// <summary>
    /// Дата создания.
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// Общая цена заказа.
    /// </summary>
    public decimal TotalPrice { get; set; }

    /// <summary>
    /// Информация о пользователе.
    /// </summary>
    public UserDto? User { get; set; }
    
    /// <summary>
    /// Список продуктов.
    /// </summary>
    public List<ProductDto>? Products { get; set; }
}