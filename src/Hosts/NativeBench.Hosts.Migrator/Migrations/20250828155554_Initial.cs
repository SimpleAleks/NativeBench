using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NativeBench.Hosts.Migrator.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Product",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FullName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Balance = table.Column<decimal>(type: "numeric", nullable: false),
                    RegisteredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Order",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Order", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Order_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItem",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "integer", nullable: false),
                    ProductId = table.Column<int>(type: "integer", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItem", x => new { x.OrderId, x.ProductId });
                    table.ForeignKey(
                        name: "FK_OrderItem_Order_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Order",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItem_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Product",
                columns: new[] { "Id", "Description", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "Сочное", "Яблоко", 100m },
                    { 2, "Свежая выпечка", "Хлеб пшеничный", 49m },
                    { 3, "Пастеризованное", "Молоко 2.5%", 89m },
                    { 4, "Молодой, сливочный вкус", "Сыр гауда", 450m },
                    { 5, "Ароматный, средняя обжарка", "Кофе молотый", 399m },
                    { 6, "Листовой, крепкий", "Чай чёрный", 199m },
                    { 7, "Горький, без добавок", "Шоколад тёмный 72%", 149m },
                    { 8, "Без сахара", "Сок апельсиновый 1 л", 119m },
                    { 9, "Длиннозёрный", "Рис басмати", 159m },
                    { 10, "Из твёрдых сортов пшеницы", "Макароны спагетти", 109m },
                    { 11, "Extra virgin, холодный отжим", "Масло оливковое", 699m },
                    { 12, "Категория С1", "Яйца куриные 10 шт.", 139m },
                    { 13, "В собственном соку", "Тунец консервированный", 189m },
                    { 14, "Натуральный, нефильтрованный", "Мёд цветочный", 349m },
                    { 15, "Очищенный ядро", "Грецкий орех", 299m },
                    { 16, "Без сахара и пальмового масла", "Арахисовая паста", 259m },
                    { 17, "Классический томатный", "Кетчуп", 119m },
                    { 18, "Крупная, пищевая", "Соль морская", 79m },
                    { 19, "Ароматный, пряный", "Перец чёрный молотый", 99m },
                    { 20, "1,5 л, сильная газировка", "Вода минеральная газированная", 59m }
                });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "Id", "Balance", "Email", "FullName", "RegisteredAt" },
                values: new object[] { 1, 79228162514264337593543950335m, "johndoe@mail.com", "John Doe", new DateTime(2025, 8, 27, 15, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.CreateIndex(
                name: "IX_Order_UserId",
                table: "Order",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItem_ProductId",
                table: "OrderItem",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderItem");

            migrationBuilder.DropTable(
                name: "Order");

            migrationBuilder.DropTable(
                name: "Product");

            migrationBuilder.DropTable(
                name: "User");
        }
    }
}
