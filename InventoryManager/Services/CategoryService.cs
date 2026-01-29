using Microsoft.EntityFrameworkCore;
using InventoryManager.Data;
using InventoryManager.Models;
using InventoryManager.Enums;

namespace InventoryManager.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
        Task<Category?> GetCategoryByIdAsync(int id);
        Task<IEnumerable<Category>> GetRootCategoriesAsync();
        Task<Category> CreateCategoryAsync(Category category);
        Task<Category> UpdateCategoryAsync(Category category);
        Task<bool> DeleteCategoryAsync(int id);
    }

    public class CategoryService : ICategoryService
    {
        private readonly InventoryDbContext _context;
        private readonly IAuthenticationService _authService;

        public CategoryService(InventoryDbContext context, IAuthenticationService authService)
        {
            _context = context;
            _authService = authService;
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _context.Categories
                .Include(c => c.ParentCategory)
                .Include(c => c.SubCategories)
                .Where(c => c.IsActive)
                .OrderBy(c => c.SortOrder)
                .ThenBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            return await _context.Categories
                .Include(c => c.ParentCategory)
                .Include(c => c.SubCategories)
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Category>> GetRootCategoriesAsync()
        {
            return await _context.Categories
                .Include(c => c.SubCategories)
                .Where(c => c.IsActive && c.ParentCategoryId == null)
                .OrderBy(c => c.SortOrder)
                .ThenBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category> CreateCategoryAsync(Category category)
        {
            category.CreatedAt = DateTime.UtcNow;
            category.UpdatedAt = DateTime.UtcNow;

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            var currentUser = await _authService.GetCurrentUserAsync();
            await _authService.LogAuditAsync(
                currentUser?.Id ?? 0,
                AuditAction.Create.ToString(),
                "Categories",
                category.Id,
                $"Created category: {category.Name}"
            );

            return category;
        }

        public async Task<Category> UpdateCategoryAsync(Category category)
        {
            var existing = await _context.Categories.FindAsync(category.Id);
            if (existing == null)
                throw new ArgumentException("Category not found");

            existing.Name = category.Name;
            existing.Description = category.Description;
            existing.Code = category.Code;
            existing.ParentCategoryId = category.ParentCategoryId;
            existing.SortOrder = category.SortOrder;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var currentUser = await _authService.GetCurrentUserAsync();
            await _authService.LogAuditAsync(
                currentUser?.Id ?? 0,
                AuditAction.Update.ToString(),
                "Categories",
                category.Id,
                $"Updated category: {category.Name}"
            );

            return existing;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products)
                .Include(c => c.SubCategories)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return false;

            // Check if category has products or subcategories
            if (category.Products.Any() || category.SubCategories.Any())
                throw new InvalidOperationException("Cannot delete category that has products or subcategories");

            category.IsActive = false;
            category.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var currentUser = await _authService.GetCurrentUserAsync();
            await _authService.LogAuditAsync(
                currentUser?.Id ?? 0,
                AuditAction.Delete.ToString(),
                "Categories",
                id,
                $"Deleted category: {category.Name}"
            );

            return true;
        }
    }
}