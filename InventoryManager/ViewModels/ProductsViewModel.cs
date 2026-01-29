using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using InventoryManager.Commands;
using InventoryManager.Models;
using InventoryManager.Services;

namespace InventoryManager.ViewModels
{
    public class ProductsViewModel : BaseViewModel
    {
        private readonly IProductService? _productService;
        private string _searchText = string.Empty;
        private Product? _selectedProduct;

        public ObservableCollection<Product> Products { get; } = new();
        public ObservableCollection<Product> FilteredProducts { get; } = new();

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

        // Commands
        public ICommand AddProductCommand { get; }
        public ICommand EditProductCommand { get; }
        public ICommand DeleteProductCommand { get; }
        public ICommand RefreshCommand { get; }

        public ProductsViewModel()
        {
            // Design-time constructor
            AddProductCommand = new RelayCommand(() => AddProduct());
            EditProductCommand = new RelayCommand(param => EditProduct(param as Product));
            DeleteProductCommand = new RelayCommand(param => DeleteProduct(param as Product));
            RefreshCommand = new AsyncRelayCommand(RefreshProductsAsync);

            LoadSampleProducts();
        }

        public ProductsViewModel(IProductService productService)
        {
            _productService = productService;
            
            AddProductCommand = new RelayCommand(() => AddProduct());
            EditProductCommand = new RelayCommand(param => EditProduct(param as Product));
            DeleteProductCommand = new RelayCommand(param => DeleteProduct(param as Product));
            RefreshCommand = new AsyncRelayCommand(RefreshProductsAsync);

            _ = LoadProductsAsync();
        }

        private void LoadSampleProducts()
        {
            // Sample data for design-time
            Products.Clear();
            Products.Add(new Product { Id = 1, SKU = "WH001", Name = "Wireless Headphones", SellingPrice = 99.99m, CostPrice = 60.00m });
            Products.Add(new Product { Id = 2, SKU = "OC002", Name = "Office Chair", SellingPrice = 249.99m, CostPrice = 150.00m });
            Products.Add(new Product { Id = 3, SKU = "LS003", Name = "Laptop Stand", SellingPrice = 39.99m, CostPrice = 25.00m });
            
            FilterProducts();
        }

        private async Task LoadProductsAsync()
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
                    
                    FilterProducts();
                }
                else
                {
                    LoadSampleProducts(); // Fallback to sample data
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading products: {ex.Message}");
                LoadSampleProducts(); // Fallback to sample data
            }
        }

        private async Task RefreshProductsAsync()
        {
            try
            {
                // Show refresh feedback only for manual refresh
                System.Windows.MessageBox.Show("Refreshing products data...", "Refresh", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                
                await LoadProductsAsync(); // Use the silent loading method
                
                // Show completion feedback
                System.Windows.MessageBox.Show($"Products refreshed successfully! Loaded {Products.Count} products.", "Refresh Complete", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error during refresh: {ex.Message}", "Refresh Error", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
            }
        }

        private void FilterProducts()
        {
            FilteredProducts.Clear();
            
            var filtered = string.IsNullOrWhiteSpace(SearchText) 
                ? Products 
                : Products.Where(p => 
                    p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    p.SKU.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

            foreach (var product in filtered)
            {
                FilteredProducts.Add(product);
            }
        }

        private async void AddProduct()
        {
            try
            {
                var viewModel = App.GetService<AddEditProductViewModel>();
                await viewModel.InitializeAsync(); // Initialize for new product
                
                var dialog = new Views.Dialogs.AddEditProductDialog(viewModel);
                
                // Set owner safely
                var mainWindow = System.Windows.Application.Current.MainWindow;
                if (mainWindow != null && mainWindow != dialog)
                {
                    dialog.Owner = mainWindow;
                    dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                }
                else
                {
                    dialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                }
                
                var result = dialog.ShowDialog();
                if (result == true)
                {
                    // Refresh the products list
                    await LoadProductsAsync();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error opening Add Product dialog: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                System.Windows.MessageBox.Show($"Error opening Add Product dialog: {ex.Message}\n\nPlease check the debug output for more details.", "Error", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private async void EditProduct(Product? product)
        {
            var productToEdit = product ?? SelectedProduct;
            if (productToEdit != null)
            {
                try
                {
                    var viewModel = App.GetService<AddEditProductViewModel>();
                    await viewModel.InitializeAsync(productToEdit); // Initialize for editing
                    
                    var dialog = new Views.Dialogs.AddEditProductDialog(viewModel);
                    
                    // Set owner safely
                    var mainWindow = System.Windows.Application.Current.MainWindow;
                    if (mainWindow != null && mainWindow != dialog)
                    {
                        dialog.Owner = mainWindow;
                        dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                    }
                    else
                    {
                        dialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                    }
                    
                    var result = dialog.ShowDialog();
                    if (result == true)
                    {
                        // Refresh the products list
                        await LoadProductsAsync();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error opening Edit Product dialog: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                    System.Windows.MessageBox.Show($"Error opening Edit Product dialog: {ex.Message}\n\nPlease check the debug output for more details.", "Error", 
                        System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
        }

        private async void DeleteProduct(Product? product)
        {
            var productToDelete = product ?? SelectedProduct;
            if (productToDelete != null)
            {
                var result = System.Windows.MessageBox.Show(
                    $"Are you sure you want to delete the product '{productToDelete.Name}'?\n\nThis action cannot be undone.",
                    "Confirm Delete",
                    System.Windows.MessageBoxButton.YesNo,
                    System.Windows.MessageBoxImage.Warning);

                if (result == System.Windows.MessageBoxResult.Yes)
                {
                    try
                    {
                        if (_productService != null)
                        {
                            var success = await _productService.DeleteProductAsync(productToDelete.Id);
                            if (success)
                            {
                                System.Windows.MessageBox.Show("Product deleted successfully!", "Success", 
                                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                                await LoadProductsAsync();
                            }
                            else
                            {
                                System.Windows.MessageBox.Show("Failed to delete product. Please try again.", "Error", 
                                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error deleting product: {ex.Message}");
                        System.Windows.MessageBox.Show($"Error deleting product: {ex.Message}", "Error", 
                            System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}