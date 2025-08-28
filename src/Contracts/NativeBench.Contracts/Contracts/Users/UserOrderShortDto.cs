using NativeBench.Contracts.Contracts.Orders;
using NativeBench.Contracts.Contracts.Products;

namespace NativeBench.Contracts.Contracts.Users;

public class UserOrderShortDto
{
    public Guid Id { get; set; }
    public OrderStatusContracts StatusContracts { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<ProductShortDto>? Products { get; set; }
}