using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NativeBench.Domain.Contexts.Users;

namespace NativeBench.Infrastructure.DataAccess.Contexts.Users.Configuration;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.Email).HasMaxLength(150);
        builder.Property(x => x.FullName).HasMaxLength(150);

        builder.HasMany(x => x.Orders)
            .WithOne(x => x.User)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasData(Seed);
    }

    private User[] Seed =>
    [
        new() { Id = 1, FullName = "John Doe", Email = "johndoe@mail.com", Balance = decimal.MaxValue, RegisteredAt = DateTime.SpecifyKind(DateTime.Parse("2025-08-27T15:00:00"), DateTimeKind.Utc) },
    ];
}