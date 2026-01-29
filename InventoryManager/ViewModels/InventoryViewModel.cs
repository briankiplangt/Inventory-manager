using System.Collections.ObjectModel;
using System.Windows.Input;
using InventoryManager.Commands;
using InventoryManager.Models;
using InventoryManager.Services;

namespace InventoryManager.ViewModels
{
    public class InventoryViewModel : BaseViewModel
    {
        private readonly IProductService? _productService;
        private string _searchText = string.Empty;
        private Product? _selectedProduct;

        public ObservableCollection<Product> Products { get; } = new();
        public ObservableCollection<Product> FilteredProducts { get; } = new();

        // Statistics
        private int _totalProducts;
        private int _lowStockProducts;
        private int _outOfStockProducts;
        private decimal _totalInventoryValue;

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    FilterProducts();
                }
            }
        }

        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set => SetProperty(ref _selectedProduct, value);
        }

        public int TotalProducts
        {
            get => _totalProducts;
            set => SetProperty(ref _totalProducts, value);
        }

        public int LowStockProducts
        {
            get => _lowStockProducts;
            set => SetProperty(ref _lowStockProducts, value);
        }

        public int OutOfStockProducts
        {
            get => _outOfStockProducts;
            set => SetProperty(ref _outOfStockProducts, value);
        }

        public decimal TotalInventoryValue
        {
            get => _totalInventoryValue;
            set => SetProperty(ref _totalInventoryValue, value);
        }

        // Commands
        public ICommand RefreshCommand { get; }
        public ICommand AdjustStockCommand { get; }
        public ICommand ViewProductCommand { get; }

        public InventoryViewModel()
        {
            // Design-time constructor
            RefreshCommand = new AsyncRelayCommand(LoadInventoryAsync);
            AdjustStockCommand = new RelayCommand(param => AdjustStock(param as Product));
            ViewProductCommand = new RelayCommand(param => ViewProduct(param as Product));

            LoadSampleInventory();
        }

        public InventoryViewModel(IProductService productService)
        {
            _productService = productService;
            
            RefreshCommand = new AsyncRelayCommand(LoadInventoryAsync);
            AdjustStockCommand = new RelayCommand(param => AdjustStock(param as Product));
            ViewProductCommand = new RelayCommand(param => ViewProduct(param as Product));

            _ = LoadInventoryAsync();
        }

        private void LoadSampleInventory()
        {
            // Sample data for design-time
            Products.Clear();
            Products.Add(new Product 
            { 
                Id = 1, 
                Name = "Office Chair", 
                SKU = "OC002", 
                SellingPrice = 249.99m,
                CostPrice = 150.00m,
                MinimumStock = 5,
                Category = new Category { Name = "Home & Garden" },
                Stocks = new List<Stock> { new Stock { Quantity = 0, WarehouseId = 1 } }
            });
            Products.Add(new Product 
            { 
                Id = 2, 
                Name = "Wireless Headphones", 
                SKU = "WH001", 
                SellingPrice = 99.99m,
                CostPrice = 60.00m,
                MinimumStock = 10,
                Category = new Category { Name = "Electronics" },
                Stocks = new List<Stock> { new Stock { Quantity = 3, WarehouseId = 1 } }
            });
            Products.Add(new Product 
            { 
                Id = 3, 
                Name = "Wireless Keyboard", 
                SKU = "KB004", 
                SellingPrice = 79.99m,
                CostPrice = 45.00m,
                MinimumStock = 10,
                Category = new Category { Name = "Electronics" },
                Stocks = new List<Stock> { new Stock { Quantity = 25, WarehouseId = 1 } }
            });

            // Calculate statistics
            TotalProducts = Products.Count;
            LowStockProducts = Products.Count(p => p.IsLowStock);
            OutOfStockProducts = Products.Count(p => p.TotalStock == 0);
            TotalInventoryValue = Products.Sum(p => p.TotalValue);
            
            FilterProducts();
        }

        private async Task LoadInventoryAsync()
        {
            try
            {
                if (_productService != null)
                {
                    var products = await _productService.GetAllProductsAsync();
                    
                    Products.Clear();
                    foreach (var product in products)
                    {
                        Products.Add(product);
                    }

                    // Calculate statistics
                    TotalProducts = Products.Count;
                    LowStockProducts = Products.Count(p => p.IsLowStock);
                    OutOfStockProducts = Products.Count(p => p.TotalStock == 0);
                    TotalInventoryValue = Products.Sum(p => p.TotalValue);
                    
                    FilterProducts();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading inventory: {ex.Message}");
                LoadSampleInventory(); // Fallback to sample data
            }
        }

        private void FilterProducts()
        {
            FilteredProducts.Clear();
            
            var filtered = string.IsNullOrWhiteSpace(SearchText) 
                ? Products 
                : Products.Where(p => 
                    p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    p.SKU.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    (p.Category?.Name?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false));

            foreach (var product in filtered)
            {
                FilteredProducts.Add(product);
            }
        }

        private void AdjustStock(Product? product)
        {
            var productToAdjust = product ?? SelectedProduct;
            if (productToAdjust != null)
            {
                System.Windows.MessageBox.Show($"Stock adjustment functionality will be implemented for: {productToAdjust.Name}\n\nCurrent Stock: {productToAdjust.TotalStock}\nMinimum Stock: {productToAdjust.MinimumStock}", "Adjust Stock", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
        }

        private void ViewProduct(Product? product)
        {
            var productToView = product ?? SelectedProduct;
            if (productToView != null)
            {
                var stockInfo = $"Current Stock: {productToView.TotalStock}\nMinimum Stock: {productToView.MinimumStock}\nStock Status: {(productToView.IsLowStock ? "Low Stock" : "Good")}\nTotal Value: ${productToView.TotalValue:F2}";

                System.Windows.MessageBox.Show($"Product: {productToView.Name}\nSKU: {productToView.SKU}\nSelling Price: ${productToView.SellingPrice:F2}\nCost Price: ${productToView.CostPrice:F2}\n\n{stockInfo}", 
                    "Product Details", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
        }
    }
}