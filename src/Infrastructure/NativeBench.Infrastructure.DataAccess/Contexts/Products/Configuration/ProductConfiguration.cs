using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NativeBench.Domain.Contexts.Products;

namespace NativeBench.Infrastructure.DataAccess.Contexts.Products.Configuration;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.Name).HasMaxLength(50);
        builder.Property(x => x.Description).HasMaxLength(150);

        builder.HasData(Seed);
    }

    private Product[] Seed =>
    [
        new() { Id = 1, Name = "Яблоко", Description = "Сочное", Price = 100 },
        new() { Id = 2, Name = "Хлеб пшеничный", Description = "Свежая выпечка", Price = 49 },
        new() { Id = 3, Name = "Молоко 2.5%", Description = "Пастеризованное", Price = 89 },
        new() { Id = 4, Name = "Сыр гауда", Description = "Молодой, сливочный вкус", Price = 450 },
        new() { Id = 5, Name = "Кофе молотый", Description = "Ароматный, средняя обжарка", Price = 399 },
        new() { Id = 6, Name = "Чай чёрный", Description = "Листовой, крепкий", Price = 199 },
        new() { Id = 7, Name = "Шоколад тёмный 72%", Description = "Горький, без добавок", Price = 149 },
        new() { Id = 8, Name = "Сок апельсиновый 1 л", Description = "Без сахара", Price = 119 },
        new() { Id = 9, Name = "Рис басмати", Description = "Длиннозёрный", Price = 159 },
        new() { Id = 10, Name = "Макароны спагетти", Description = "Из твёрдых сортов пшеницы", Price = 109 },
        new() { Id = 11, Name = "Масло оливковое", Description = "Extra virgin, холодный отжим", Price = 699 },
        new() { Id = 12, Name = "Яйца куриные 10 шт.", Description = "Категория С1", Price = 139 },
        new() { Id = 13, Name = "Тунец консервированный", Description = "В собственном соку", Price = 189 },
        new() { Id = 14, Name = "Мёд цветочный", Description = "Натуральный, нефильтрованный", Price = 349 },
        new() { Id = 15, Name = "Грецкий орех", Description = "Очищенный ядро", Price = 299 },
        new() { Id = 16, Name = "Арахисовая паста", Description = "Без сахара и пальмового масла", Price = 259 },
        new() { Id = 17, Name = "Кетчуп", Description = "Классический томатный", Price = 119 },
        new() { Id = 18, Name = "Соль морская", Description = "Крупная, пищевая", Price = 79 },
        new() { Id = 19, Name = "Перец чёрный молотый", Description = "Ароматный, пряный", Price = 99 },
        new() { Id = 20, Name = "Вода минеральная газированная", Description = "1,5 л, сильная газировка", Price = 59 },
    ];
}