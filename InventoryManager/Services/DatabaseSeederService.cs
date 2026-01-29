using InventoryManager.Data;
using InventoryManager.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Services
{
    public class DatabaseSeederService
    {
        private readonly InventoryDbContext _context;

        public DatabaseSeederService(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // Ensure database is created
            await _context.Database.EnsureCreatedAsync();

            // Seed additional users if they don't exist
            await SeedUsersAsync();
            
            // Seed suppliers
            await SeedSuppliersAsync();
            
            // Seed products
            await SeedProductsAsync();
            
            // Seed stock
            await SeedStockAsync();
            
            // Seed purchase orders
            await SeedPurchaseOrdersAsync();
            
            // Seed sales
            await SeedSalesAsync();

            await _context.SaveChangesAsync();
        }

        private async Task SeedUsersAsync()
        {
            if (await _context.Users.CountAsync() <= 1) // Only admin exists
            {
                var users = new List<User>
                {
                    new User
                    {
                        Username = "manager1",
                        Email = "manager1@inventory.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("manager123"),
                        FirstName = "John",
                        LastName = "Manager",
                        RoleId = 3, // Manager
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        Username = "staff1",
                        Email = "staff1@inventory.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("staff123"),
                        FirstName = "Sarah",
                        LastName = "Employee",
                        RoleId = 4, // Staff
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        Username = "viewer1",
                        Email = "viewer1@inventory.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("viewer123"),
                        FirstName = "Mike",
                        LastName = "Viewer",
                        RoleId = 5, // Viewer
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    }
                };

                await _context.Users.AddRangeAsync(users);
            }
        }

        private async Task SeedSuppliersAsync()
        {
            if (!await _context.Suppliers.AnyAsync())
            {
                var suppliers = new List<Supplier>
                {
                    new Supplier
                    {
                        Name = "TechCorp Solutions",
                        ContactPerson = "John Anderson",
                        Email = "john@techcorp.com",
                        Phone = "(555) 123-4567",
                        Address = "123 Tech Street, Silicon Valley, CA 94000",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new Supplier
                    {
                        Name = "Office Supplies Inc",
                        ContactPerson = "Sarah Wilson",
                        Email = "sarah@officesupplies.com",
                        Phone = "(555) 987-6543",
                        Address = "456 Office Blvd, Business City, NY 10001",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new Supplier
                    {
                        Name = "Global Electronics Ltd",
                        ContactPerson = "Mike Chen",
                        Email = "mike@globalelectronics.com",
                        Phone = "(555) 456-7890",
                        Address = "789 Electronics Ave, Tech Town, TX 75001",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    }
                };

                await _context.Suppliers.AddRangeAsync(suppliers);
                await _context.SaveChangesAsync();
            }
        }

        private async Task SeedProductsAsync()
        {
            if (!await _context.Products.AnyAsync())
            {
                var products = new List<Product>
                {
                    new Product
                    {
                        SKU = "WH001",
                        Name = "Wireless Headphones",
                        Description = "High-quality wireless headphones with noise cancellation",
                        CategoryId = 1, // Electronics
                        SupplierId = 1, // TechCorp Solutions
                        SellingPrice = 99.99m,
                        CostPrice = 60.00m,
                        MinimumStock = 10,
                        ReorderLevel = 15,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new Product
                    {
                        SKU = "OC002",
                        Name = "Office Chair",
                        Description = "Ergonomic office chair with lumbar support",
                        CategoryId = 4, // Home & Garden
                        SupplierId = 2, // Office Supplies Inc
                        SellingPrice = 249.99m,
                        CostPrice = 150.00m,
                        MinimumStock = 5,
                        ReorderLevel = 8,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new Product
                    {
                        SKU = "LS003",
                        Name = "Laptop Stand",
                        Description = "Adjustable aluminum laptop stand",
                        CategoryId = 1, // Electronics
                        SupplierId = 3, // Global Electronics Ltd
                        SellingPrice = 39.99m,
                        CostPrice = 25.00m,
                        MinimumStock = 15,
                        ReorderLevel = 20,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new Product
                    {
                        SKU = "KB004",
                        Name = "Wireless Keyboard",
                        Description = "Compact wireless keyboard with backlight",
                        CategoryId = 1, // Electronics
                        SupplierId = 1, // TechCorp Solutions
                        SellingPrice = 79.99m,
                        CostPrice = 45.00m,
                        MinimumStock = 8,
                        ReorderLevel = 12,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new Product
                    {
                        SKU = "MO005",
                        Name = "Wireless Mouse",
                        Description = "Precision wireless mouse with ergonomic design",
                        CategoryId = 1, // Electronics
                        SupplierId = 3, // Global Electronics Ltd
                        SellingPrice = 29.99m,
                        CostPrice = 18.00m,
                        MinimumStock = 20,
                        ReorderLevel = 25,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    }
                };

                await _context.Products.AddRangeAsync(products);
                await _context.SaveChangesAsync();
            }
        }

        private async Task SeedStockAsync()
        {
            if (!await _context.Stocks.AnyAsync())
            {
                var products = await _context.Products.ToListAsync();
                var warehouse = await _context.Warehouses.FirstAsync();

                var stocks = new List<Stock>();
                foreach (var product in products)
                {
                    stocks.Add(new Stock
                    {
                        ProductId = product.Id,
                        WarehouseId = warehouse.Id,
                        Quantity = Random.Shared.Next(5, 50),
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    });
                }

                await _context.Stocks.AddRangeAsync(stocks);
                await _context.SaveChangesAsync();
            }
        }

        private async Task SeedPurchaseOrdersAsync()
        {
            if (!await _context.PurchaseOrders.AnyAsync())
            {
                var suppliers = await _context.Suppliers.ToListAsync();
                var products = await _context.Products.ToListAsync();
                var admin = await _context.Users.FirstAsync();

                var purchaseOrders = new List<PurchaseOrder>
                {
                    new PurchaseOrder
                    {
                        PONumber = "PO-2024-001",
                        SupplierId = suppliers[0].Id,
                        OrderDate = DateTime.UtcNow.AddDays(-10),
                        ExpectedDeliveryDate = DateTime.UtcNow.AddDays(-3),
                        ActualDeliveryDate = DateTime.UtcNow.AddDays(-2),
                        Status = "Completed",
                        TotalAmount = 2450.00m,
                        TaxAmount = 245.00m,
                        ShippingCost = 50.00m,
                        CreatedBy = admin.Id,
                        CreatedAt = DateTime.UtcNow.AddDays(-10),
                        UpdatedAt = DateTime.UtcNow.AddDays(-2)
                    },
                    new PurchaseOrder
                    {
                        PONumber = "PO-2024-002",
                        SupplierId = suppliers[1].Id,
                        OrderDate = DateTime.UtcNow.AddDays(-5),
                        ExpectedDeliveryDate = DateTime.UtcNow.AddDays(2),
                        Status = "Pending",
                        TotalAmount = 890.50m,
                        TaxAmount = 89.05m,
                        ShippingCost = 25.00m,
                        CreatedBy = admin.Id,
                        CreatedAt = DateTime.UtcNow.AddDays(-5),
                        UpdatedAt = DateTime.UtcNow.AddDays(-5)
                    }
                };

                await _context.PurchaseOrders.AddRangeAsync(purchaseOrders);
                await _context.SaveChangesAsync();
            }
        }

        private async Task SeedSalesAsync()
        {
            if (!await _context.Sales.AnyAsync())
            {
                var products = await _context.Products.ToListAsync();
                var admin = await _context.Users.FirstAsync();

                var sales = new List<Sale>
                {
                    new Sale
                    {
                        InvoiceNumber = "SAL-001",
                        CustomerName = "John Smith",
                        CustomerEmail = "john.smith@email.com",
                        SaleDate = DateTime.UtcNow.AddHours(-2),
                        TotalAmount = 299.99m,
                        TaxAmount = 30.00m,
                        PaymentStatus = "Paid",
                        UserId = admin.Id,
                        WarehouseId = 1,
                        CreatedAt = DateTime.UtcNow.AddHours(-2),
                        UpdatedAt = DateTime.UtcNow.AddHours(-2)
                    },
                    new Sale
                    {
                        InvoiceNumber = "SAL-002",
                        CustomerName = "Sarah Johnson",
                        CustomerEmail = "sarah.j@email.com",
                        SaleDate = DateTime.UtcNow.AddHours(-4),
                        TotalAmount = 149.50m,
                        TaxAmount = 15.00m,
                        PaymentStatus = "Paid",
                        UserId = admin.Id,
                        WarehouseId = 1,
                        CreatedAt = DateTime.UtcNow.AddHours(-4),
                        UpdatedAt = DateTime.UtcNow.AddHours(-4)
                    },
                    new Sale
                    {
                        InvoiceNumber = "SAL-003",
                        CustomerName = "Mike Wilson",
                        CustomerEmail = "mike.w@email.com",
                        SaleDate = DateTime.UtcNow.AddHours(-6),
                        TotalAmount = 89.99m,
                        TaxAmount = 9.00m,
                        PaymentStatus = "Pending",
                        UserId = admin.Id,
                        WarehouseId = 1,
                        CreatedAt = DateTime.UtcNow.AddHours(-6),
                        UpdatedAt = DateTime.UtcNow.AddHours(-6)
                    }
                };

                await _context.Sales.AddRangeAsync(sales);
                await _context.SaveChangesAsync();
            }
        }
    }
}