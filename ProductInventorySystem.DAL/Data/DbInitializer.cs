using Microsoft.EntityFrameworkCore;
using ProductInventorySystem.DAL.Entities;

namespace ProductInventorySystem.DAL.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            // تأكد من تطبيق المايجريشن
            await context.Database.MigrateAsync();

            // إذا كان الجدول يحتوي على بيانات مسبقاً، لا تقم بإضافة أي شيء
            if (await context.Products.AnyAsync())
            {
                return;
            }

            var sampleProducts = new List<Product>
            {
                new()
                {
                    Name = "Dell XPS 15 Laptop",
                    SKU = "ELC-0001",
                    Description = "High-performance laptop with 16GB RAM and 512GB SSD.",
                    Price = 1499.99m,
                    StockQuantity = 12,
                    Category = ProductCategory.Electronics,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    ExpiryDate = null
                },
                new()
                {
                    Name = "Wireless Noise-Cancelling Headphones",
                    SKU = "ELC-0002",
                    Description = "Over-ear Bluetooth headphones with active noise cancellation.",
                    Price = 199.50m,
                    StockQuantity = 3, // Low stock (< 5) لتجربة شاشة Low Stock
                    Category = ProductCategory.Electronics,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    ExpiryDate = null
                },
                new()
                {
                    Name = "Organic Whole Milk 1L",
                    SKU = "GRO-0001",
                    Description = "Fresh pasteurized whole cow milk.",
                    Price = 2.49m,
                    StockQuantity = 25,
                    Category = ProductCategory.Grocery,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    ExpiryDate = DateTime.Today.AddDays(14)
                },
                new()
                {
                    Name = "Greek Yogurt 500g",
                    SKU = "GRO-0002",
                    Description = "Thick, creamy plain Greek yogurt high in protein.",
                    Price = 3.99m,
                    StockQuantity = 4, // Low stock (< 5)
                    Category = ProductCategory.Grocery,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    ExpiryDate = DateTime.Today.AddDays(7)
                },
                new()
                {
                    Name = "Whole Wheat Bread",
                    SKU = "GRO-0003",
                    Description = "Freshly baked artisan whole wheat bread loaf.",
                    Price = 1.99m,
                    StockQuantity = 18,
                    Category = ProductCategory.Grocery,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    ExpiryDate = DateTime.Today.AddDays(5)
                },
                new()
                {
                    Name = "Classic Cotton T-Shirt (Black - L)",
                    SKU = "CLO-0001",
                    Description = "100% premium combed cotton crew neck t-shirt.",
                    Price = 19.99m,
                    StockQuantity = 40,
                    Category = ProductCategory.Clothing,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    ExpiryDate = null
                },
                new()
                {
                    Name = "Slim Fit Denim Jeans (32x32)",
                    SKU = "CLO-0002",
                    Description = "Durable stretch denim with modern slim fit styling.",
                    Price = 49.99m,
                    StockQuantity = 2, // Low stock (< 5)
                    Category = ProductCategory.Clothing,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    ExpiryDate = null
                },
                new()
                {
                    Name = "Hardcover Dotted Journal / Notebook",
                    SKU = "STA-0001",
                    Description = "A5 160 pages 120gsm paper, ideal for notes and sketching.",
                    Price = 12.50m,
                    StockQuantity = 30,
                    Category = ProductCategory.Stationery,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    ExpiryDate = null
                },
                new()
                {
                    Name = "Gel Pen Set (10 Colors)",
                    SKU = "STA-0002",
                    Description = "Smooth 0.5mm quick-dry gel ink pens.",
                    Price = 8.99m,
                    StockQuantity = 50,
                    Category = ProductCategory.Stationery,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    ExpiryDate = null
                },
                new()
                {
                    Name = "Stainless Steel Water Bottle 750ml",
                    SKU = "OTH-0001",
                    Description = "Double-wall insulated bottle keeps drinks cold for 24h.",
                    Price = 24.95m,
                    StockQuantity = 1, // Low stock (< 5)
                    Category = ProductCategory.Other,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    ExpiryDate = null
                },
                new()
                {
                    Name = "Ergonomic Memory Foam Seat Cushion",
                    SKU = "OTH-0002",
                    Description = "Orthopedic seat cushion for office chairs and car seats.",
                    Price = 34.99m,
                    StockQuantity = 15,
                    Category = ProductCategory.Other,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    ExpiryDate = null
                },
                new()
                {
                    Name = "Mechanical Gaming Keyboard RGB",
                    SKU = "ELC-0003",
                    Description = "Customizable mechanical switches with RGB backlighting.",
                    Price = 89.99m,
                    StockQuantity = 8,
                    Category = ProductCategory.Electronics,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    ExpiryDate = null
                }
            };

            await context.Products.AddRangeAsync(sampleProducts);
            await context.SaveChangesAsync();
        }
    }
}

