using System.Text.Json.Serialization;
using NativeBench.Contracts.Contracts.Orders;
using NativeBench.Contracts.Domain;

namespace NativeBench.Hosts.AspNetNativeAot;

[JsonSerializable(typeof(Order))]
[JsonSerializable(typeof(OrderFullDto))]
[JsonSerializable(typeof(User))]
[JsonSerializable(typeof(Product))]
[JsonSerializable(typeof(List<Product>))]
[JsonSerializable(typeof(OrderStatus))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{
}