using Microsoft.EntityFrameworkCore;
using InventoryManager.Data;
using InventoryManager.Models;

namespace InventoryManager.Services
{
    public class SaleService : ISaleService
    {
        private readonly InventoryDbContext _context;

        public SaleService(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Sale>> GetAllSalesAsync()
        {
            return await _context.Sales
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();
        }

        public async Task<Sale?> GetSaleByIdAsync(int id)
        {
            return await _context.Sales
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Sale> CreateSaleAsync(Sale sale)
        {
            sale.SaleDate = DateTime.UtcNow;
            
            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();
            
            return sale;
        }

        public async Task<Sale> UpdateSaleAsync(Sale sale)
        {
            var existingSale = await _context.Sales.FindAsync(sale.Id);
            if (existingSale == null)
                throw new ArgumentException("Sale not found");

            existingSale.CustomerName = sale.CustomerName;
            existingSale.CustomerEmail = sale.CustomerEmail;
            existingSale.TotalAmount = sale.TotalAmount;
            existingSale.PaymentMethod = sale.PaymentMethod;
            existingSale.PaymentStatus = sale.PaymentStatus;
            existingSale.Notes = sale.Notes;

            await _context.SaveChangesAsync();
            return existingSale;
        }

        public async Task<bool> DeleteSaleAsync(int id)
        {
            var sale = await _context.Sales.FindAsync(id);
            if (sale == null)
                return false;

            _context.Sales.Remove(sale);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Sale>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Sales
                .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate)
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalSalesAmountAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.Sales.AsQueryable();

            if (startDate.HasValue)
                query = query.Where(s => s.SaleDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(s => s.SaleDate <= endDate.Value);

            return await query.SumAsync(s => s.TotalAmount);
        }

        public async Task<int> GetTotalSalesCountAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.Sales.AsQueryable();

            if (startDate.HasValue)
                query = query.Where(s => s.SaleDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(s => s.SaleDate <= endDate.Value);

            return await query.CountAsync();
        }

        public async Task<IEnumerable<Sale>> GetTodaysSalesAsync()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            return await _context.Sales
                .Where(s => s.SaleDate >= today && s.SaleDate < tomorrow)
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();
        }

        public async Task<decimal> GetTodaysSalesAmountAsync()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            return await _context.Sales
                .Where(s => s.SaleDate >= today && s.SaleDate < tomorrow)
                .SumAsync(s => s.TotalAmount);
        }
    }
}