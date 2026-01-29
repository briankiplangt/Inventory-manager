using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using InventoryManager.Models;
using InventoryManager.Services;

namespace InventoryManager.ViewModels
{
    public class AddEditProductViewModel : BaseViewModel
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly ISupplierService _supplierService;

        public AddEditProductViewModel(IProductService productService, ICategoryService categoryService, ISupplierService supplierService)
        {
            _productService = productService;
            _categoryService = categoryService;
            _supplierService = supplierService;

            // Initialize commands
            SaveCommand = new AsyncRelayCommand(SaveProductAsync, CanSave);
            CancelCommand = new RelayCommand(Cancel);
            GenerateBarcodeCommand = new AsyncRelayCommand(GenerateBarcodeAsync);
            GenerateSkuCommand = new AsyncRelayCommand(GenerateSkuAsync);
            GenerateSKUCommand = new AsyncRelayCommand(GenerateSkuAsync); // Alias for compatibility

            // Initialize collections
            Categories = new ObservableCollection<Category>();
            Suppliers = new ObservableCollection<Supplier>();

            // Initialize product
            Product = new Product();
        }

        // Properties
        private Product _product = new();
        public Product Product
        {
            get => _product;
            set => SetProperty(ref _product, value);
        }

        private string _imagePath = string.Empty;
        public string ImagePath
        {
            get => _imagePath;
            set => SetProperty(ref _imagePath, value);
        }

        private bool _isEditMode;
        public bool IsEditMode
        {
            get => _isEditMode;
            set
            {
                if (SetProperty(ref _isEditMode, value))
                {
                    OnPropertyChanged(nameof(WindowTitle));
                    OnPropertyChanged(nameof(SaveButtonText));
                }
            }
        }

        public string WindowTitle => IsEditMode ? "Edit Product" : "Add New Product";
        public string SaveButtonText => IsEditMode ? "Update" : "Save";

        // Collections
        public ObservableCollection<Category> Categories { get; }
        public ObservableCollection<Supplier> Suppliers { get; }

        // Form Properties (for data binding)
        public string Name
        {
            get => Product.Name;
            set
            {
                Product.Name = value;
                OnPropertyChanged();
                // Command will automatically update CanExecute state
            }
        }

        public string Description
        {
            get => Product.Description ?? string.Empty;
            set
            {
                Product.Description = value;
                OnPropertyChanged();
            }
        }

        public string SKU
        {
            get => Product.SKU;
            set
            {
                Product.SKU = value;
                OnPropertyChanged();
                // Command will automatically update CanExecute state
            }
        }

        public string Barcode
        {
            get => Product.Barcode ?? string.Empty;
            set
            {
                Product.Barcode = value;
                OnPropertyChanged();
            }
        }

        public decimal CostPrice
        {
            get => Product.CostPrice;
            set
            {
                Product.CostPrice = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ProfitMargin));
            }
        }

        public decimal SellingPrice
        {
            get => Product.SellingPrice;
            set
            {
                Product.SellingPrice = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ProfitMargin));
                // Command will automatically update CanExecute state
            }
        }

        public decimal? RetailPrice
        {
            get => Product.RetailPrice;
            set
            {
                Product.RetailPrice = value;
                OnPropertyChanged();
            }
        }

        public int MinimumStock
        {
            get => Product.MinimumStock;
            set
            {
                Product.MinimumStock = value;
                OnPropertyChanged();
            }
        }

        public int ReorderLevel
        {
            get => Product.ReorderLevel;
            set
            {
                Product.ReorderLevel = value;
                OnPropertyChanged();
            }
        }

        public int ReorderQuantity
        {
            get => Product.ReorderQuantity;
            set
            {
                Product.ReorderQuantity = value;
                OnPropertyChanged();
            }
        }

        public string Unit
        {
            get => Product.Unit;
            set
            {
                Product.Unit = value;
                OnPropertyChanged();
            }
        }

        public decimal? Weight
        {
            get => Product.Weight;
            set
            {
                Product.Weight = value;
                OnPropertyChanged();
            }
        }

        public string Dimensions
        {
            get => Product.Dimensions ?? string.Empty;
            set
            {
                Product.Dimensions = value;
                OnPropertyChanged();
            }
        }

        public int CategoryId
        {
            get => Product.CategoryId;
            set
            {
                Product.CategoryId = value;
                OnPropertyChanged();
                // Command will automatically update CanExecute state
            }
        }

        public int SupplierId
        {
            get => Product.SupplierId;
            set
            {
                Product.SupplierId = value;
                OnPropertyChanged();
                // Command will automatically update CanExecute state
            }
        }

        public bool IsTrackingStock
        {
            get => Product.IsTrackingStock;
            set
            {
                Product.IsTrackingStock = value;
                OnPropertyChanged();
            }
        }

        public bool AllowNegativeStock
        {
            get => Product.AllowNegativeStock;
            set
            {
                Product.AllowNegativeStock = value;
                OnPropertyChanged();
            }
        }

        // Computed Properties
        public decimal ProfitMargin => Product.ProfitMargin;

        // Commands
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand GenerateBarcodeCommand { get; }
        public ICommand GenerateSkuCommand { get; }
        public ICommand GenerateSKUCommand { get; } // Alias for compatibility

        // Events
        public event EventHandler<Product>? ProductSaved;
        public event EventHandler? Cancelled;

        public async Task InitializeAsync(Product? productToEdit = null)
        {
            await LoadCategoriesAsync();
            await LoadSuppliersAsync();

            if (productToEdit != null)
            {
                IsEditMode = true;
                Product = await _productService.GetProductByIdAsync(productToEdit.Id) ?? new Product();
                
                // Trigger property change notifications
                OnPropertyChanged(nameof(Name));
                OnPropertyChanged(nameof(Description));
                OnPropertyChanged(nameof(SKU));
                OnPropertyChanged(nameof(Barcode));
                OnPropertyChanged(nameof(CostPrice));
                OnPropertyChanged(nameof(SellingPrice));
                OnPropertyChanged(nameof(RetailPrice));
                OnPropertyChanged(nameof(MinimumStock));
                OnPropertyChanged(nameof(ReorderLevel));
                OnPropertyChanged(nameof(ReorderQuantity));
                OnPropertyChanged(nameof(Unit));
                OnPropertyChanged(nameof(Weight));
                OnPropertyChanged(nameof(Dimensions));
                OnPropertyChanged(nameof(CategoryId));
                OnPropertyChanged(nameof(SupplierId));
                OnPropertyChanged(nameof(IsTrackingStock));
                OnPropertyChanged(nameof(AllowNegativeStock));
            }
            else
            {
                IsEditMode = false;
                Product = new Product
                {
                    Unit = "PCS",
                    IsTrackingStock = true,
                    AllowNegativeStock = false
                };
            }
        }

        private async Task LoadCategoriesAsync()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            
            Categories.Clear();
            foreach (var category in categories)
            {
                Categories.Add(category);
            }
        }

        private async Task LoadSuppliersAsync()
        {
            var suppliers = await _supplierService.GetAllSuppliersAsync();
            
            Suppliers.Clear();
            foreach (var supplier in suppliers)
            {
                Suppliers.Add(supplier);
            }
        }

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(Name) &&
                   !string.IsNullOrWhiteSpace(SKU) &&
                   SellingPrice > 0 &&
                   CategoryId > 0 &&
                   SupplierId > 0 &&
                   !IsBusy;
        }

        private async Task SaveProductAsync()
        {
            await ExecuteAsync(async () =>
            {
                // Validate SKU uniqueness
                if (!await _productService.IsSkuUniqueAsync(SKU, IsEditMode ? Product.Id : null))
                {
                    ShowError("SKU already exists. Please use a different SKU.");
                    return;
                }

                // Validate Barcode uniqueness
                if (!string.IsNullOrEmpty(Barcode) && !await _productService.IsBarcodeUniqueAsync(Barcode, IsEditMode ? Product.Id : null))
                {
                    ShowError("Barcode already exists. Please use a different barcode.");
                    return;
                }

                Product savedProduct;
                
                if (IsEditMode)
                {
                    savedProduct = await _productService.UpdateProductAsync(Product);
                    ShowSuccess("Product updated successfully.");
                }
                else
                {
                    savedProduct = await _productService.CreateProductAsync(Product);
                    ShowSuccess("Product created successfully.");
                }

                ProductSaved?.Invoke(this, savedProduct);
                
            }, IsEditMode ? "Updating product..." : "Creating product...");
        }

        private void Cancel()
        {
            Cancelled?.Invoke(this, EventArgs.Empty);
        }

        private async Task GenerateBarcodeAsync()
        {
            await ExecuteAsync(async () =>
            {
                var barcode = await _productService.GenerateBarcodeAsync();
                Barcode = barcode;
                ShowSuccess("Barcode generated successfully.");
            }, "Generating barcode...");
        }

        private async Task GenerateSkuAsync()
        {
            await ExecuteAsync(async () =>
            {
                if (CategoryId <= 0)
                {
                    ShowError("Please select a category first.");
                    return;
                }

                var sku = await _productService.GenerateSkuAsync(CategoryId);
                SKU = sku;
                ShowSuccess("SKU generated successfully.");
            }, "Generating SKU...");
        }

        public void ResetForm()
        {
            Product = new Product
            {
                Unit = "PCS",
                IsTrackingStock = true,
                AllowNegativeStock = false
            };
            
            IsEditMode = false;
            ClearMessages();
            
            // Trigger property change notifications
            OnPropertyChanged(nameof(Name));
            OnPropertyChanged(nameof(Description));
            OnPropertyChanged(nameof(SKU));
            OnPropertyChanged(nameof(Barcode));
            OnPropertyChanged(nameof(CostPrice));
            OnPropertyChanged(nameof(SellingPrice));
            OnPropertyChanged(nameof(RetailPrice));
            OnPropertyChanged(nameof(MinimumStock));
            OnPropertyChanged(nameof(ReorderLevel));
            OnPropertyChanged(nameof(ReorderQuantity));
            OnPropertyChanged(nameof(Unit));
            OnPropertyChanged(nameof(Weight));
            OnPropertyChanged(nameof(Dimensions));
            OnPropertyChanged(nameof(CategoryId));
            OnPropertyChanged(nameof(SupplierId));
            OnPropertyChanged(nameof(IsTrackingStock));
            OnPropertyChanged(nameof(AllowNegativeStock));
        }
    }
}