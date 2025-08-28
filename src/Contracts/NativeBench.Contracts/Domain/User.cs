namespace NativeBench.Contracts.Domain;

public class User
{
    public Guid Id { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public DateTime RegisteredAt { get; set; }
    public ICollection<Order>? Orders { get; set; }
}