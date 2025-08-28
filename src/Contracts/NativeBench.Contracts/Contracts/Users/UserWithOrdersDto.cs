namespace NativeBench.Contracts.Contracts.Users;

public class UserWithOrdersDto
{
    public Guid Id { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public DateTime RegisteredAt { get; set; }

    public List<UserOrderShortDto>? Orders { get; set; }
}