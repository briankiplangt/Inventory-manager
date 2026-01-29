using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using InventoryManager.Data;
using InventoryManager.Models;
using InventoryManager.Enums;

namespace InventoryManager.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(int id);
        Task<Product?> GetProductBySkuAsync(string sku);
        Task<Product?> GetProductByBarcodeAsync(string barcode);
        Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm);
        Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);
        Task<IEnumerable<Product>> GetLowStockProductsAsync();
        Task<Product> CreateProductAsync(Product product);
        Task<Product> UpdateProductAsync(Product product);
        Task<bool> DeleteProductAsync(int id);
        Task<string> GenerateBarcodeAsync();
        Task<string> GenerateSkuAsync(int categoryId);
        Task<bool> IsSkuUniqueAsync(string sku, int? excludeId = null);
        Task<bool> IsBarcodeUniqueAsync(string barcode, int? excludeId = null);
    }

    public class ProductService : IProductService
    {
        private readonly InventoryDbContext _context;
        private readonly IAuthenticationService _authService;
        private readonly ILogger<ProductService> _logger;

        public ProductService(InventoryDbContext context, IAuthenticationService authService, ILogger<ProductService> logger)
        {
            _context = context;
            _authService = authService;
            _logger = logger;
        }

        public ProductService(InventoryDbContext context, IAuthenticationService authService)
        {
            _context = context;
            _authService = authService;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Stocks)
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Stocks)
                    .ThenInclude(s => s.Warehouse)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Product?> GetProductBySkuAsync(string sku)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Stocks)
                .FirstOrDefaultAsync(p => p.SKU == sku && p.IsActive);
        }

        public async Task<Product?> GetProductByBarcodeAsync(string barcode)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Stocks)
                .FirstOrDefaultAsync(p => p.Barcode == barcode && p.IsActive);
        }

        public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllProductsAsync();

            searchTerm = searchTerm.ToLower();

            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Stocks)
                .Where(p => p.IsActive && (
                    p.Name.ToLower().Contains(searchTerm) ||
                    p.SKU.ToLower().Contains(searchTerm) ||
                    p.Barcode!.ToLower().Contains(searchTerm) ||
                    p.Description!.ToLower().Contains(searchTerm)
                ))
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Stocks)
                .Where(p => p.CategoryId == categoryId && p.IsActive)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetLowStockProductsAsync()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Stocks)
                .Where(p => p.IsActive && p.IsTrackingStock)
                .ToListAsync();

            return products.Where(p => p.IsLowStock).OrderBy(p => p.Name);
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            // Generate SKU if not provided
            if (string.IsNullOrEmpty(product.SKU))
            {
                product.SKU = await GenerateSkuAsync(product.CategoryId);
            }

            // Generate barcode if not provided and auto-generation is enabled
            if (string.IsNullOrEmpty(product.Barcode))
            {
                var autoGenerate = await GetSettingAsync("AutoGenerateBarcode", "true");
                if (bool.Parse(autoGenerate))
                {
                    product.Barcode = await GenerateBarcodeAsync();
                }
            }

            product.CreatedAt = DateTime.UtcNow;
            product.UpdatedAt = DateTime.UtcNow;

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // Create initial stock record for default warehouse
            var defaultWarehouse = await _context.Warehouses.FirstOrDefaultAsync();
            if (defaultWarehouse != null)
            {
                var stock = new Stock
                {
                    ProductId = product.Id,
                    WarehouseId = defaultWarehouse.Id,
                    Quantity = 0,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.Stocks.Add(stock);
                await _context.SaveChangesAsync();
            }

            var currentUser = await _authService.GetCurrentUserAsync();
            await _authService.LogAuditAsync(
                currentUser?.Id ?? 0,
                AuditAction.Create.ToString(),
                "Products",
                product.Id,
                $"Created product: {product.Name} (SKU: {product.SKU})"
            );

            return product;
        }

        public async Task<Product> UpdateProductAsync(Product product)
        {
            var existingProduct = await _context.Products.FindAsync(product.Id);
            if (existingProduct == null)
                throw new ArgumentException("Product not found");

            // Store old values for audit
            var oldValues = $"Name: {existingProduct.Name}, SKU: {existingProduct.SKU}, Price: {existingProduct.SellingPrice}";

            // Update properties
            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.SKU = product.SKU;
            existingProduct.Barcode = product.Barcode;
            existingProduct.CostPrice = product.CostPrice;
            existingProduct.SellingPrice = product.SellingPrice;
            existingProduct.RetailPrice = product.RetailPrice;
            existingProduct.MinimumStock = product.MinimumStock;
            existingProduct.ReorderLevel = product.ReorderLevel;
            existingProduct.ReorderQuantity = product.ReorderQuantity;
            existingProduct.Unit = product.Unit;
            existingProduct.Weight = product.Weight;
            existingProduct.Dimensions = product.Dimensions;
            existingProduct.ImagePath = product.ImagePath;
            existingProduct.CategoryId = product.CategoryId;
            existingProduct.SupplierId = product.SupplierId;
            existingProduct.IsTrackingStock = product.IsTrackingStock;
            existingProduct.AllowNegativeStock = product.AllowNegativeStock;
            existingProduct.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var newValues = $"Name: {existingProduct.Name}, SKU: {existingProduct.SKU}, Price: {existingProduct.SellingPrice}";

            var currentUser = await _authService.GetCurrentUserAsync();
            await _authService.LogAuditAsync(
                currentUser?.Id ?? 0,
                AuditAction.Update.ToString(),
                "Products",
                product.Id,
                $"Updated product: {product.Name}"
            );

            return existingProduct;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return false;

            // Soft delete
            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var currentUser = await _authService.GetCurrentUserAsync();
            await _authService.LogAuditAsync(
                currentUser?.Id ?? 0,
                AuditAction.Delete.ToString(),
                "Products",
                id,
                $"Deleted product: {product.Name} (SKU: {product.SKU})"
            );

            return true;
        }

        public async Task<string> GenerateBarcodeAsync()
        {
            var prefix = await GetSettingAsync("BarcodePrefix", "INV");
            var lastBarcode = await _context.Products
                .Where(p => p.Barcode!.StartsWith(prefix))
                .OrderByDescending(p => p.Barcode)
                .Select(p => p.Barcode)
                .FirstOrDefaultAsync();

            int nextNumber = 1;
            if (!string.IsNullOrEmpty(lastBarcode))
            {
                var numberPart = lastBarcode.Substring(prefix.Length);
                if (int.TryParse(numberPart, out int currentNumber))
                {
                    nextNumber = currentNumber + 1;
                }
            }

            return $"{prefix}{nextNumber:D8}"; // 8-digit number with leading zeros
        }

        public async Task<string> GenerateSkuAsync(int categoryId)
        {
            var category = await _context.Categories.FindAsync(categoryId);
            var categoryCode = category?.Code ?? "GEN";

            var lastSku = await _context.Products
                .Where(p => p.SKU.StartsWith(categoryCode))
                .OrderByDescending(p => p.SKU)
                .Select(p => p.SKU)
                .FirstOrDefaultAsync();

            int nextNumber = 1;
            if (!string.IsNullOrEmpty(lastSku))
            {
                var numberPart = lastSku.Substring(categoryCode.Length);
                if (int.TryParse(numberPart, out int currentNumber))
                {
                    nextNumber = currentNumber + 1;
                }
            }

            return $"{categoryCode}{nextNumber:D4}"; // 4-digit number with leading zeros
        }

        public async Task<bool> IsSkuUniqueAsync(string sku, int? excludeId = null)
        {
            var query = _context.Products.Where(p => p.SKU == sku);
            if (excludeId.HasValue)
            {
                query = query.Where(p => p.Id != excludeId.Value);
            }
            return !await query.AnyAsync();
        }

        public async Task<bool> IsBarcodeUniqueAsync(string barcode, int? excludeId = null)
        {
            if (string.IsNullOrEmpty(barcode))
                return true;

            var query = _context.Products.Where(p => p.Barcode == barcode);
            if (excludeId.HasValue)
            {
                query = query.Where(p => p.Id != excludeId.Value);
            }
            return !await query.AnyAsync();
        }

        private async Task<string> GetSettingAsync(string key, string defaultValue)
        {
            var setting = await _context.SystemSettings.FirstOrDefaultAsync(s => s.Key == key);
            return setting?.Value ?? defaultValue;
        }
    }
}