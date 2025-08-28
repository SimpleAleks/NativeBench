using NativeBench.Domain.Contexts.Orders;

namespace NativeBench.Domain.Contexts.Users;

/// <summary>
/// Пользователь.
/// </summary>
public class User
{
    /// <summary>
    /// Идентификатор.
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Полное имя.
    /// </summary>
    public string? FullName { get; set; }
    
    /// <summary>
    /// Email адрес.
    /// </summary>
    public string? Email { get; set; }
    
    /// <summary>
    /// Баланс пользователя.
    /// </summary>
    public decimal Balance { get; set; }
    
    /// <summary>
    /// Дата регистрации.
    /// </summary>
    public DateTime RegisteredAt { get; set; }
    
    /// <summary>
    /// Заказы пользователя.
    /// </summary>
    public ICollection<Order>? Orders { get; set; }
}