namespace NativeBench.Domain.Contexts.Products;

/// <summary>
/// Продукт.
/// </summary>
public class Product
{
    /// <summary>
    /// Идентификатор.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Наименование.
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// Описание.
    /// </summary>
    public string Description { get; set; } = null!;
    
    /// <summary>
    /// Цена.
    /// </summary>
    public decimal Price { get; set; }
}