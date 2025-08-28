using System.Text.Json.Serialization;
using NativeBench.Contracts.Contexts.Orders;
using NativeBench.Contracts.Contexts.Products;
using NativeBench.Contracts.Contexts.Users;

namespace NativeBench.Infrastructure.JsonContexts;

[JsonSerializable(typeof(OrderCreateDto))]
[JsonSerializable(typeof(OrderFullDto))]
[JsonSerializable(typeof(OrderStatusContracts))]
[JsonSerializable(typeof(ProductDto))]
[JsonSerializable(typeof(UserDto))]
[JsonSerializable(typeof(UserOrdersStatisticDto))]
public partial class NativeBenchJsonContext : JsonSerializerContext;