using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DashboardMVC.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "OrderDate", "Status", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed", 1389.98m, "user1" },
                    { 2, new DateTime(2026, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed", 459.98m, "user2" },
                    { 3, new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed", 299.99m, "user3" },
                    { 4, new DateTime(2026, 2, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed", 549.98m, "user1" },
                    { 5, new DateTime(2026, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed", 89.99m, "user4" },
                    { 6, new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed", 779.97m, "user2" },
                    { 7, new DateTime(2026, 3, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed", 419.97m, "user5" },
                    { 8, new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed", 1299.99m, "user3" },
                    { 9, new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed", 239.98m, "user6" },
                    { 10, new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed", 699.98m, "user1" },
                    { 11, new DateTime(2026, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed", 329.97m, "user7" },
                    { 12, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Processing", 449.98m, "user4" },
                    { 13, new DateTime(2026, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Processing", 149.99m, "user5" },
                    { 14, new DateTime(2025, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed", 300.00m, "user8" },
                    { 15, new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed", 150.00m, "user9" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CreatedAt", "Description", "ImageUrl", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Laptop profesional 15.6 inch", null, "Laptop Dell XPS 15", 1299.99m, 25 },
                    { 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Monitor 4K UHD 27 inch", null, "Monitor Samsung 27\"", 399.99m, 40 },
                    { 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tastierë mekanike wireless", null, "Tastierë Logitech MX", 89.99m, 60 },
                    { 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mouse gaming me DPI të lartë", null, "Mouse Logitech G502", 59.99m, 80 },
                    { 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kufje me noise cancelling", null, "Headset Sony WH-1000XM5", 299.99m, 30 },
                    { 6, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Webcam Full HD 1080p", null, "Webcam Logitech C920", 79.99m, 50 },
                    { 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "SSD NVMe M.2 1TB", null, "SSD Samsung 1TB", 119.99m, 70 },
                    { 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "DDR5 32GB 5600MHz", null, "RAM Corsair 32GB", 149.99m, 45 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "Id", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, 1, 1, 1299.99m },
                    { 2, 1, 3, 1, 89.99m },
                    { 3, 2, 2, 1, 399.99m },
                    { 4, 2, 4, 1, 59.99m },
                    { 5, 3, 5, 1, 299.99m },
                    { 6, 4, 3, 1, 89.99m },
                    { 7, 4, 6, 1, 79.99m },
                    { 8, 4, 7, 1, 119.99m },
                    { 9, 4, 8, 1, 149.99m },
                    { 10, 5, 3, 1, 89.99m },
                    { 11, 6, 2, 1, 399.99m },
                    { 12, 6, 5, 1, 299.99m },
                    { 13, 6, 6, 1, 79.99m },
                    { 14, 7, 4, 3, 59.99m },
                    { 15, 7, 6, 1, 79.99m },
                    { 16, 8, 1, 1, 1299.99m },
                    { 17, 9, 4, 2, 59.99m },
                    { 18, 9, 3, 1, 89.99m },
                    { 19, 10, 7, 1, 119.99m },
                    { 20, 10, 8, 1, 149.99m },
                    { 21, 10, 5, 1, 299.99m },
                    { 22, 10, 6, 1, 79.99m },
                    { 23, 11, 3, 2, 89.99m },
                    { 24, 11, 4, 1, 59.99m },
                    { 25, 12, 2, 1, 399.99m },
                    { 26, 12, 4, 1, 59.99m },
                    { 27, 13, 8, 1, 149.99m },
                    { 28, 14, 2, 1, 300.00m },
                    { 29, 15, 6, 1, 79.99m },
                    { 30, 15, 4, 1, 59.99m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
