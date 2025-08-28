using NativeBench.Contracts.Contracts.Products;
using NativeBench.Contracts.Contracts.Users;

namespace NativeBench.Contracts.Contracts.Orders;

public class OrderFullDto
{
    public Guid Id { get; set; }
    public OrderStatusContracts? StatusContracts { get; set; }
    public DateTime CreatedAt { get; set; }

    public UserDto? User { get; set; }
    public List<ProductDto>? Products { get; set; }
}