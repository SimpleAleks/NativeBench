namespace NativeBench.Contracts.Domain;

public class Order
{
    public Guid Id { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public User? User { get; set; }
    public Guid UserId { get; set; }
    
    public List<Product>? Products { get; set; }
}