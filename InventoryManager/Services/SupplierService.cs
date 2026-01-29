using Microsoft.EntityFrameworkCore;
using InventoryManager.Data;
using InventoryManager.Models;
using InventoryManager.Enums;

namespace InventoryManager.Services
{
    public interface ISupplierService
    {
        Task<IEnumerable<Supplier>> GetAllSuppliersAsync();
        Task<Supplier?> GetSupplierByIdAsync(int id);
        Task<IEnumerable<Supplier>> SearchSuppliersAsync(string searchTerm);
        Task<Supplier> CreateSupplierAsync(Supplier supplier);
        Task<Supplier> UpdateSupplierAsync(Supplier supplier);
        Task<bool> DeleteSupplierAsync(int id);
        Task<bool> IsSupplierCodeUniqueAsync(string code, int? excludeId = null);
    }

    public class SupplierService : ISupplierService
    {
        private readonly InventoryDbContext _context;
        private readonly IAuthenticationService _authService;

        public SupplierService(InventoryDbContext context, IAuthenticationService authService)
        {
            _context = context;
            _authService = authService;
        }

        public async Task<IEnumerable<Supplier>> GetAllSuppliersAsync()
        {
            return await _context.Suppliers
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<Supplier?> GetSupplierByIdAsync(int id)
        {
            return await _context.Suppliers
                .Include(s => s.Products)
                .Include(s => s.PurchaseOrders)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<Supplier>> SearchSuppliersAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllSuppliersAsync();

            searchTerm = searchTerm.ToLower();
            return await _context.Suppliers
                .Where(s => s.IsActive && (
                    s.Name.ToLower().Contains(searchTerm) ||
                    s.Code!.ToLower().Contains(searchTerm) ||
                    s.ContactPerson!.ToLower().Contains(searchTerm) ||
                    s.Email!.ToLower().Contains(searchTerm)
                ))
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<Supplier> CreateSupplierAsync(Supplier supplier)
        {
            supplier.CreatedAt = DateTime.UtcNow;
            supplier.UpdatedAt = DateTime.UtcNow;

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();

            var currentUser = await _authService.GetCurrentUserAsync();
            await _authService.LogAuditAsync(
                currentUser?.Id ?? 0,
                AuditAction.Create.ToString(),
                "Suppliers",
                supplier.Id,
                $"Created supplier: {supplier.Name}"
            );

            return supplier;
        }

        public async Task<Supplier> UpdateSupplierAsync(Supplier supplier)
        {
            var existing = await _context.Suppliers.FindAsync(supplier.Id);
            if (existing == null)
                throw new ArgumentException("Supplier not found");

            existing.Name = supplier.Name;
            existing.Code = supplier.Code;
            existing.ContactPerson = supplier.ContactPerson;
            existing.Email = supplier.Email;
            existing.Phone = supplier.Phone;
            existing.Mobile = supplier.Mobile;
            existing.Address = supplier.Address;
            existing.City = supplier.City;
            existing.State = supplier.State;
            existing.PostalCode = supplier.PostalCode;
            existing.Country = supplier.Country;
            existing.Website = supplier.Website;
            existing.TaxNumber = supplier.TaxNumber;
            existing.CreditLimit = supplier.CreditLimit;
            existing.PaymentTermsDays = supplier.PaymentTermsDays;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var currentUser = await _authService.GetCurrentUserAsync();
            await _authService.LogAuditAsync(
                currentUser?.Id ?? 0,
                AuditAction.Update.ToString(),
                "Suppliers",
                supplier.Id,
                $"Updated supplier: {supplier.Name}"
            );

            return existing;
        }

        public async Task<bool> DeleteSupplierAsync(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null)
                return false;

            supplier.IsActive = false;
            supplier.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var currentUser = await _authService.GetCurrentUserAsync();
            await _authService.LogAuditAsync(
                currentUser?.Id ?? 0,
                AuditAction.Delete.ToString(),
                "Suppliers",
                id,
                $"Deleted supplier: {supplier.Name}"
            );

            return true;
        }

        public async Task<bool> IsSupplierCodeUniqueAsync(string code, int? excludeId = null)
        {
            if (string.IsNullOrEmpty(code))
                return true;

            var query = _context.Suppliers.Where(s => s.Code == code);
            if (excludeId.HasValue)
                query = query.Where(s => s.Id != excludeId.Value);

            return !await query.AnyAsync();
        }
    }
}