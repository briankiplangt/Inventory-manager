using Microsoft.EntityFrameworkCore;
using InventoryManager.Models;

namespace InventoryManager.Data
{
    public class InventoryDbContext : DbContext
    {
        public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options)
        {
        }

        // DbSets for existing models only
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<SystemSetting> SystemSettings { get; set; }
        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
        public DbSet<PurchaseOrderItem> PurchaseOrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure basic relationships
            ConfigureUserRelationships(modelBuilder);
            ConfigurePermissionRelationships(modelBuilder);
            ConfigureProductRelationships(modelBuilder);
            ConfigureStockRelationships(modelBuilder);
            ConfigureSaleRelationships(modelBuilder);
            ConfigurePurchaseOrderRelationships(modelBuilder);
            ConfigureIndexes(modelBuilder);
            SeedData(modelBuilder);
        }

        private void ConfigureUserRelationships(ModelBuilder modelBuilder)
        {
            // User-Role relationship
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany()
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        private void ConfigurePermissionRelationships(ModelBuilder modelBuilder)
        {
            // RolePermission relationships
            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(rp => rp.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(rp => rp.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique constraint for Role-Permission combination
            modelBuilder.Entity<RolePermission>()
                .HasIndex(rp => new { rp.RoleId, rp.PermissionId })
                .IsUnique();
        }

        private void ConfigureProductRelationships(ModelBuilder modelBuilder)
        {
            // Product-Category relationship
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany()
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product-Supplier relationship
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Supplier)
                .WithMany()
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unique constraints
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.SKU)
                .IsUnique();

            // Configure navigation properties properly
            modelBuilder.Entity<Product>()
                .HasMany(p => p.Stocks)
                .WithOne(s => s.Product)
                .HasForeignKey(s => s.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureStockRelationships(ModelBuilder modelBuilder)
        {
            // Stock relationships - explicitly configure both sides
            modelBuilder.Entity<Stock>()
                .HasOne(s => s.Product)
                .WithMany(p => p.Stocks)
                .HasForeignKey(s => s.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Stock>()
                .HasOne(s => s.Warehouse)
                .WithMany()
                .HasForeignKey(s => s.WarehouseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique constraint for Product-Warehouse combination
            modelBuilder.Entity<Stock>()
                .HasIndex(s => new { s.ProductId, s.WarehouseId })
                .IsUnique();
        }

        private void ConfigureSaleRelationships(ModelBuilder modelBuilder)
        {
            // Sale relationships
            modelBuilder.Entity<Sale>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unique constraint for Invoice number
            modelBuilder.Entity<Sale>()
                .HasIndex(s => s.InvoiceNumber)
                .IsUnique();
        }

        private void ConfigurePurchaseOrderRelationships(ModelBuilder modelBuilder)
        {
            // PurchaseOrder relationships
            modelBuilder.Entity<PurchaseOrder>()
                .HasOne(po => po.Supplier)
                .WithMany()
                .HasForeignKey(po => po.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PurchaseOrder>()
                .HasOne(po => po.CreatedByUser)
                .WithMany()
                .HasForeignKey(po => po.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // PurchaseOrderItem relationships
            modelBuilder.Entity<PurchaseOrderItem>()
                .HasOne(poi => poi.PurchaseOrder)
                .WithMany(po => po.Items)
                .HasForeignKey(poi => poi.PurchaseOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PurchaseOrderItem>()
                .HasOne(poi => poi.Product)
                .WithMany()
                .HasForeignKey(poi => poi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unique constraint for PO number
            modelBuilder.Entity<PurchaseOrder>()
                .HasIndex(po => po.PONumber)
                .IsUnique();
        }

        private void ConfigureIndexes(ModelBuilder modelBuilder)
        {
            // Performance indexes
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Name);

            modelBuilder.Entity<Supplier>()
                .HasIndex(s => s.Name);

            modelBuilder.Entity<Category>()
                .HasIndex(c => c.Name);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Roles
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "SuperAdmin", Description = "Full system access", CreatedAt = DateTime.UtcNow },
                new Role { Id = 2, Name = "Admin", Description = "Administrative access", CreatedAt = DateTime.UtcNow },
                new Role { Id = 3, Name = "Manager", Description = "Management access", CreatedAt = DateTime.UtcNow },
                new Role { Id = 4, Name = "Staff", Description = "Staff access", CreatedAt = DateTime.UtcNow },
                new Role { Id = 5, Name = "Viewer", Description = "Read-only access", CreatedAt = DateTime.UtcNow }
            );

            // Seed Default Admin User (password: admin123)
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@inventory.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"), // Properly hashed password
                    FirstName = "System",
                    LastName = "Administrator",
                    RoleId = 1,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            );

            // Seed Default Warehouse
            modelBuilder.Entity<Warehouse>().HasData(
                new Warehouse
                {
                    Id = 1,
                    Name = "Main Warehouse",
                    Location = "123 Main Street, City, State",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            );

            // Seed Default Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electronics", Code = "ELEC", Description = "Electronic items", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Category { Id = 2, Name = "Clothing", Code = "CLTH", Description = "Clothing items", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Category { Id = 3, Name = "Books", Code = "BOOK", Description = "Books and publications", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Category { Id = 4, Name = "Home & Garden", Code = "HOME", Description = "Home and garden items", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Category { Id = 5, Name = "Sports", Code = "SPRT", Description = "Sports equipment", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            );

            // Seed Basic Permissions
            modelBuilder.Entity<Permission>().HasData(
                new Permission { Id = 1, Name = "ViewDashboard", Description = "View dashboard", Category = "Dashboard", IsActive = true },
                new Permission { Id = 2, Name = "ManageProducts", Description = "Manage products", Category = "Products", IsActive = true },
                new Permission { Id = 3, Name = "ManageUsers", Description = "Manage users", Category = "Users", IsActive = true },
                new Permission { Id = 4, Name = "ViewReports", Description = "View reports", Category = "Reports", IsActive = true },
                new Permission { Id = 5, Name = "ManageSettings", Description = "Manage settings", Category = "Settings", IsActive = true }
            );
        }
    }
}