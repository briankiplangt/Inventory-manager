using System.ComponentModel;
using System.Runtime.CompilerServices;
using InventoryManager.Services;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        private readonly IProductService? _productService;
        private readonly InventoryManager.Data.InventoryDbContext? _context;

        private int _totalProducts;
        private int _lowStockCount;
        private decimal _todaysSales;
        private int _pendingOrders;

        public int TotalProducts
        {
            get => _totalProducts;
            set => SetProperty(ref _totalProducts, value);
        }

        public int LowStockCount
        {
            get => _lowStockCount;
            set => SetProperty(ref _lowStockCount, value);
        }

        public decimal TodaysSales
        {
            get => _todaysSales;
            set => SetProperty(ref _todaysSales, value);
        }

        public int PendingOrders
        {
            get => _pendingOrders;
            set => SetProperty(ref _pendingOrders, value);
        }

        public DashboardViewModel()
        {
            // Default constructor for design-time
            LoadSampleData();
        }

        public DashboardViewModel(IProductService productService, InventoryManager.Data.InventoryDbContext context)
        {
            _productService = productService;
            _context = context;
            _ = LoadDashboardDataAsync();
        }

        private void LoadSampleData()
        {
            // Sample data for design-time
            TotalProducts = 1234;
            LowStockCount = 23;
            TodaysSales = 5420.50m;
            PendingOrders = 8;
        }

        private async Task LoadDashboardDataAsync()
        {
            try
            {
                if (_context != null)
                {
                    // Load real data from database
                    TotalProducts = await _context.Products.CountAsync(p => p.IsActive);
                    
                    // Count low stock products
                    var products = await _context.Products
                        .Include(p => p.Stocks)
                        .Where(p => p.IsActive)
                        .ToListAsync();
                    LowStockCount = products.Count(p => p.IsLowStock);

                    // Calculate today's sales
                    var today = DateTime.Today;
                    TodaysSales = await _context.Sales
                        .Where(s => s.SaleDate.Date == today)
                        .SumAsync(s => s.TotalAmount);

                    // Count pending purchase orders
                    PendingOrders = await _context.PurchaseOrders
                        .CountAsync(po => po.Status == "Pending");
                }
            }
            catch (Exception ex)
            {
                // Log error and use sample data
                System.Diagnostics.Debug.WriteLine($"Error loading dashboard data: {ex.Message}");
                LoadSampleData();
            }
        }

        public async Task RefreshDataAsync()
        {
            await LoadDashboardDataAsync();
        }
    }
}