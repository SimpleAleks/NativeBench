namespace NativeBench.Domain.Contexts.Orders;

public enum OrderStatus
{
    Undefined = 0,
    Created = 1,
    Packed = 2,
    Send = 3,
    Completed = 4,
}