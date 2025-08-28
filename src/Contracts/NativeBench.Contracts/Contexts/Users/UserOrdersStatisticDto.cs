namespace NativeBench.Contracts.Contexts.Users;

/// <summary>
/// Статистика заказов пользователя.
/// </summary>
public class UserOrdersStatisticDto
{
    /// <summary>
    /// Полное имя пользователя.
    /// </summary>
    public required string FullName { get; init; }
    
    /// <summary>
    /// Статистика кол-ва купленных товаров.
    /// </summary>
    public required IEnumerable<ProductNameCountDto> Statistics { get; init; }
    
    /// <summary>
    /// Общее кол-во потраченных денег.
    /// </summary>
    public required decimal TotalPrice { get; init; }
}

public class ProductNameCountDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Quantity { get; set; }
}