using Microsoft.EntityFrameworkCore;
using InventoryManager.Data;
using InventoryManager.Models;

namespace InventoryManager.Services
{
    public class PurchaseOrderService : IPurchaseOrderService
    {
        private readonly InventoryDbContext _context;

        public PurchaseOrderService(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PurchaseOrder>> GetAllPurchaseOrdersAsync()
        {
            return await _context.PurchaseOrders
                .Include(po => po.Supplier)
                .OrderByDescending(po => po.OrderDate)
                .ToListAsync();
        }

        public async Task<PurchaseOrder?> GetPurchaseOrderByIdAsync(int id)
        {
            return await _context.PurchaseOrders
                .Include(po => po.Supplier)
                .FirstOrDefaultAsync(po => po.Id == id);
        }

        public async Task<PurchaseOrder> CreatePurchaseOrderAsync(PurchaseOrder purchaseOrder)
        {
            purchaseOrder.OrderDate = DateTime.UtcNow;
            purchaseOrder.Status = "Pending";
            
            _context.PurchaseOrders.Add(purchaseOrder);
            await _context.SaveChangesAsync();
            
            return await GetPurchaseOrderByIdAsync(purchaseOrder.Id) ?? purchaseOrder;
        }

        public async Task<PurchaseOrder> UpdatePurchaseOrderAsync(PurchaseOrder purchaseOrder)
        {
            var existingOrder = await _context.PurchaseOrders.FindAsync(purchaseOrder.Id);
            if (existingOrder == null)
                throw new ArgumentException("Purchase order not found");

            existingOrder.SupplierId = purchaseOrder.SupplierId;
            existingOrder.TotalAmount = purchaseOrder.TotalAmount;
            existingOrder.Status = purchaseOrder.Status;
            existingOrder.Notes = purchaseOrder.Notes;
            existingOrder.ExpectedDeliveryDate = purchaseOrder.ExpectedDeliveryDate;

            await _context.SaveChangesAsync();
            return await GetPurchaseOrderByIdAsync(purchaseOrder.Id) ?? existingOrder;
        }

        public async Task<bool> DeletePurchaseOrderAsync(int id)
        {
            var purchaseOrder = await _context.PurchaseOrders.FindAsync(id);
            if (purchaseOrder == null)
                return false;

            // Only allow deletion if status is Pending
            if (purchaseOrder.Status != "Pending")
                return false;

            _context.PurchaseOrders.Remove(purchaseOrder);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<PurchaseOrder>> GetPurchaseOrdersBySupplierAsync(int supplierId)
        {
            return await _context.PurchaseOrders
                .Include(po => po.Supplier)
                .Where(po => po.SupplierId == supplierId)
                .OrderByDescending(po => po.OrderDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<PurchaseOrder>> GetPurchaseOrdersByStatusAsync(string status)
        {
            return await _context.PurchaseOrders
                .Include(po => po.Supplier)
                .Where(po => po.Status == status)
                .OrderByDescending(po => po.OrderDate)
                .ToListAsync();
        }

        public async Task<bool> ApprovePurchaseOrderAsync(int id)
        {
            var purchaseOrder = await _context.PurchaseOrders.FindAsync(id);
            if (purchaseOrder == null || purchaseOrder.Status != "Pending")
                return false;

            purchaseOrder.Status = "Approved";
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CompletePurchaseOrderAsync(int id)
        {
            var purchaseOrder = await _context.PurchaseOrders.FindAsync(id);
            if (purchaseOrder == null || purchaseOrder.Status != "Approved")
                return false;

            purchaseOrder.Status = "Completed";
            purchaseOrder.ActualDeliveryDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<decimal> GetTotalPurchaseAmountAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.PurchaseOrders.AsQueryable();

            if (startDate.HasValue)
                query = query.Where(po => po.OrderDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(po => po.OrderDate <= endDate.Value);

            return await query.SumAsync(po => po.TotalAmount);
        }
    }
}