using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DashboardMVC.Models;

namespace DashboardMVC.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<OrderDetail>()
                .Ignore(od => od.Subtotal);

            
            builder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop Dell XPS 15", Description = "Laptop profesional 15.6 inch", Price = 1299.99m, Stock = 25, CreatedAt = new DateTime(2025, 1, 1) },
                new Product { Id = 2, Name = "Monitor Samsung 27\"", Description = "Monitor 4K UHD 27 inch", Price = 399.99m, Stock = 40, CreatedAt = new DateTime(2025, 1, 1) },
                new Product { Id = 3, Name = "Tastierë Logitech MX", Description = "Tastierë mekanike wireless", Price = 89.99m, Stock = 60, CreatedAt = new DateTime(2025, 1, 1) },
                new Product { Id = 4, Name = "Mouse Logitech G502", Description = "Mouse gaming me DPI të lartë", Price = 59.99m, Stock = 80, CreatedAt = new DateTime(2025, 1, 1) },
                new Product { Id = 5, Name = "Headset Sony WH-1000XM5", Description = "Kufje me noise cancelling", Price = 299.99m, Stock = 30, CreatedAt = new DateTime(2025, 1, 1) },
                new Product { Id = 6, Name = "Webcam Logitech C920", Description = "Webcam Full HD 1080p", Price = 79.99m, Stock = 50, CreatedAt = new DateTime(2025, 1, 1) },
                new Product { Id = 7, Name = "SSD Samsung 1TB", Description = "SSD NVMe M.2 1TB", Price = 119.99m, Stock = 70, CreatedAt = new DateTime(2025, 1, 1) },
                new Product { Id = 8, Name = "RAM Corsair 32GB", Description = "DDR5 32GB 5600MHz", Price = 149.99m, Stock = 45, CreatedAt = new DateTime(2025, 1, 1) }
            );

            
            builder.Entity<Order>().HasData(
                new Order { Id = 1, UserId = "user1", OrderDate = new DateTime(2026, 1, 5), Status = "Completed", TotalAmount = 1389.98m },
                new Order { Id = 2, UserId = "user2", OrderDate = new DateTime(2026, 1, 12), Status = "Completed", TotalAmount = 459.98m },
                new Order { Id = 3, UserId = "user3", OrderDate = new DateTime(2026, 1, 20), Status = "Completed", TotalAmount = 299.99m },
                new Order { Id = 4, UserId = "user1", OrderDate = new DateTime(2026, 2, 3), Status = "Completed", TotalAmount = 549.98m },
                new Order { Id = 5, UserId = "user4", OrderDate = new DateTime(2026, 2, 14), Status = "Completed", TotalAmount = 89.99m },
                new Order { Id = 6, UserId = "user2", OrderDate = new DateTime(2026, 2, 25), Status = "Completed", TotalAmount = 779.97m },
                new Order { Id = 7, UserId = "user5", OrderDate = new DateTime(2026, 3, 7), Status = "Completed", TotalAmount = 419.97m },
                new Order { Id = 8, UserId = "user3", OrderDate = new DateTime(2026, 3, 15), Status = "Completed", TotalAmount = 1299.99m },
                new Order { Id = 9, UserId = "user6", OrderDate = new DateTime(2026, 3, 28), Status = "Completed", TotalAmount = 239.98m },
                new Order { Id = 10, UserId = "user1", OrderDate = new DateTime(2026, 4, 2), Status = "Completed", TotalAmount = 699.98m },
                new Order { Id = 11, UserId = "user7", OrderDate = new DateTime(2026, 4, 10), Status = "Completed", TotalAmount = 329.97m },
                new Order { Id = 12, UserId = "user4", OrderDate = new DateTime(2026, 4, 18), Status = "Processing", TotalAmount = 449.98m },
                new Order { Id = 13, UserId = "user5", OrderDate = new DateTime(2026, 4, 22), Status = "Processing", TotalAmount = 149.99m },
                new Order { Id = 14, UserId = "user8", OrderDate = new DateTime(2025, 4, 5), Status = "Completed", TotalAmount = 300.00m },
                new Order { Id = 15, UserId = "user9", OrderDate = new DateTime(2025, 4, 15), Status = "Completed", TotalAmount = 150.00m }
            );

            
            builder.Entity<OrderDetail>().HasData(
                new OrderDetail { Id = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 1299.99m },
                new OrderDetail { Id = 2, OrderId = 1, ProductId = 3, Quantity = 1, UnitPrice = 89.99m },
                new OrderDetail { Id = 3, OrderId = 2, ProductId = 2, Quantity = 1, UnitPrice = 399.99m },
                new OrderDetail { Id = 4, OrderId = 2, ProductId = 4, Quantity = 1, UnitPrice = 59.99m },
                new OrderDetail { Id = 5, OrderId = 3, ProductId = 5, Quantity = 1, UnitPrice = 299.99m },
                new OrderDetail { Id = 6, OrderId = 4, ProductId = 3, Quantity = 1, UnitPrice = 89.99m },
                new OrderDetail { Id = 7, OrderId = 4, ProductId = 6, Quantity = 1, UnitPrice = 79.99m },
                new OrderDetail { Id = 8, OrderId = 4, ProductId = 7, Quantity = 1, UnitPrice = 119.99m },
                new OrderDetail { Id = 9, OrderId = 4, ProductId = 8, Quantity = 1, UnitPrice = 149.99m },
                new OrderDetail { Id = 10, OrderId = 5, ProductId = 3, Quantity = 1, UnitPrice = 89.99m },
                new OrderDetail { Id = 11, OrderId = 6, ProductId = 2, Quantity = 1, UnitPrice = 399.99m },
                new OrderDetail { Id = 12, OrderId = 6, ProductId = 5, Quantity = 1, UnitPrice = 299.99m },
                new OrderDetail { Id = 13, OrderId = 6, ProductId = 6, Quantity = 1, UnitPrice = 79.99m },
                new OrderDetail { Id = 14, OrderId = 7, ProductId = 4, Quantity = 3, UnitPrice = 59.99m },
                new OrderDetail { Id = 15, OrderId = 7, ProductId = 6, Quantity = 1, UnitPrice = 79.99m },
                new OrderDetail { Id = 16, OrderId = 8, ProductId = 1, Quantity = 1, UnitPrice = 1299.99m },
                new OrderDetail { Id = 17, OrderId = 9, ProductId = 4, Quantity = 2, UnitPrice = 59.99m },
                new OrderDetail { Id = 18, OrderId = 9, ProductId = 3, Quantity = 1, UnitPrice = 89.99m },
                new OrderDetail { Id = 19, OrderId = 10, ProductId = 7, Quantity = 1, UnitPrice = 119.99m },
                new OrderDetail { Id = 20, OrderId = 10, ProductId = 8, Quantity = 1, UnitPrice = 149.99m },
                new OrderDetail { Id = 21, OrderId = 10, ProductId = 5, Quantity = 1, UnitPrice = 299.99m },
                new OrderDetail { Id = 22, OrderId = 10, ProductId = 6, Quantity = 1, UnitPrice = 79.99m },
                new OrderDetail { Id = 23, OrderId = 11, ProductId = 3, Quantity = 2, UnitPrice = 89.99m },
                new OrderDetail { Id = 24, OrderId = 11, ProductId = 4, Quantity = 1, UnitPrice = 59.99m },
                new OrderDetail { Id = 25, OrderId = 12, ProductId = 2, Quantity = 1, UnitPrice = 399.99m },
                new OrderDetail { Id = 26, OrderId = 12, ProductId = 4, Quantity = 1, UnitPrice = 59.99m },
                new OrderDetail { Id = 27, OrderId = 13, ProductId = 8, Quantity = 1, UnitPrice = 149.99m },
                new OrderDetail { Id = 28, OrderId = 14, ProductId = 2, Quantity = 1, UnitPrice = 300.00m },
                new OrderDetail { Id = 29, OrderId = 15, ProductId = 6, Quantity = 1, UnitPrice = 79.99m },
                new OrderDetail { Id = 30, OrderId = 15, ProductId = 4, Quantity = 1, UnitPrice = 59.99m }
            );
        }
    }
}
