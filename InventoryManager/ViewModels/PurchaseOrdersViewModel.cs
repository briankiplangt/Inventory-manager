using System.Collections.ObjectModel;
using System.Windows.Input;
using InventoryManager.Commands;
using InventoryManager.Models;
using InventoryManager.Services;

namespace InventoryManager.ViewModels
{
    public class PurchaseOrdersViewModel : BaseViewModel
    {
        private readonly IPurchaseOrderService? _purchaseOrderService;
        private readonly ISupplierService? _supplierService;
        private string _searchText = string.Empty;
        private PurchaseOrder? _selectedPurchaseOrder;
        private string _selectedStatus = "All";

        public ObservableCollection<PurchaseOrder> PurchaseOrders { get; } = new();
        public ObservableCollection<PurchaseOrder> FilteredPurchaseOrders { get; } = new();
        public ObservableCollection<Supplier> Suppliers { get; } = new();
        public ObservableCollection<string> StatusOptions { get; } = new() { "All", "Pending", "Approved", "Completed", "Cancelled" };

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    FilterPurchaseOrders();
                }
            }
        }

        public string SelectedStatus
        {
            get => _selectedStatus;
            set
            {
                if (SetProperty(ref _selectedStatus, value))
                {
                    FilterPurchaseOrders();
                }
            }
        }

        public PurchaseOrder? SelectedPurchaseOrder
        {
            get => _selectedPurchaseOrder;
            set => SetProperty(ref _selectedPurchaseOrder, value);
        }

        // Commands
        public ICommand AddPurchaseOrderCommand { get; }
        public ICommand EditPurchaseOrderCommand { get; }
        public ICommand DeletePurchaseOrderCommand { get; }
        public ICommand ApprovePurchaseOrderCommand { get; }
        public ICommand CompletePurchaseOrderCommand { get; }
        public ICommand RefreshCommand { get; }

        public PurchaseOrdersViewModel()
        {
            // Design-time constructor
            AddPurchaseOrderCommand = new RelayCommand(() => AddPurchaseOrder());
            EditPurchaseOrderCommand = new RelayCommand(param => EditPurchaseOrder(param as PurchaseOrder));
            DeletePurchaseOrderCommand = new RelayCommand(param => DeletePurchaseOrder(param as PurchaseOrder));
            ApprovePurchaseOrderCommand = new RelayCommand(param => ApprovePurchaseOrder(param as PurchaseOrder));
            CompletePurchaseOrderCommand = new RelayCommand(param => CompletePurchaseOrder(param as PurchaseOrder));
            RefreshCommand = new AsyncRelayCommand(LoadPurchaseOrdersAsync);

            LoadSamplePurchaseOrders();
        }

        public PurchaseOrdersViewModel(IPurchaseOrderService purchaseOrderService, ISupplierService supplierService)
        {
            _purchaseOrderService = purchaseOrderService;
            _supplierService = supplierService;
            
            AddPurchaseOrderCommand = new RelayCommand(() => AddPurchaseOrder());
            EditPurchaseOrderCommand = new RelayCommand(param => EditPurchaseOrder(param as PurchaseOrder));
            DeletePurchaseOrderCommand = new RelayCommand(param => DeletePurchaseOrder(param as PurchaseOrder));
            ApprovePurchaseOrderCommand = new RelayCommand(param => ApprovePurchaseOrder(param as PurchaseOrder));
            CompletePurchaseOrderCommand = new RelayCommand(param => CompletePurchaseOrder(param as PurchaseOrder));
            RefreshCommand = new AsyncRelayCommand(LoadPurchaseOrdersAsync);

            _ = LoadPurchaseOrdersAsync();
        }

        private void LoadSamplePurchaseOrders()
        {
            // Sample data for design-time
            PurchaseOrders.Clear();
            PurchaseOrders.Add(new PurchaseOrder 
            { 
                Id = 1, 
                PONumber = "PO-2024-001", 
                OrderDate = DateTime.Now.AddDays(-5), 
                TotalAmount = 1250.00m, 
                Status = "Pending",
                Supplier = new Supplier { Name = "TechCorp Solutions" },
                ExpectedDeliveryDate = DateTime.Now.AddDays(7)
            });
            PurchaseOrders.Add(new PurchaseOrder 
            { 
                Id = 2, 
                PONumber = "PO-2024-002", 
                OrderDate = DateTime.Now.AddDays(-3), 
                TotalAmount = 850.00m, 
                Status = "Approved",
                Supplier = new Supplier { Name = "Office Supplies Inc" },
                ExpectedDeliveryDate = DateTime.Now.AddDays(5)
            });
            PurchaseOrders.Add(new PurchaseOrder 
            { 
                Id = 3, 
                PONumber = "PO-2024-003", 
                OrderDate = DateTime.Now.AddDays(-10), 
                TotalAmount = 2100.00m, 
                Status = "Completed",
                Supplier = new Supplier { Name = "Global Electronics Ltd" },
                ActualDeliveryDate = DateTime.Now.AddDays(-2)
            });
            
            FilterPurchaseOrders();
        }

        private async Task LoadPurchaseOrdersAsync()
        {
            try
            {
                if (_purchaseOrderService != null && _supplierService != null)
                {
                    var purchaseOrders = await _purchaseOrderService.GetAllPurchaseOrdersAsync();
                    var suppliers = await _supplierService.GetAllSuppliersAsync();
                    
                    PurchaseOrders.Clear();
                    foreach (var po in purchaseOrders)
                    {
                        PurchaseOrders.Add(po);
                    }

                    Suppliers.Clear();
                    foreach (var supplier in suppliers)
                    {
                        Suppliers.Add(supplier);
                    }
                    
                    FilterPurchaseOrders();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading purchase orders: {ex.Message}");
                LoadSamplePurchaseOrders(); // Fallback to sample data
            }
        }

        private void FilterPurchaseOrders()
        {
            FilteredPurchaseOrders.Clear();
            
            var filtered = PurchaseOrders.AsEnumerable();

            // Filter by search text
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filtered = filtered.Where(po => 
                    (po.PONumber?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (po.Supplier?.Name?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false));
            }

            // Filter by status
            if (SelectedStatus != "All")
            {
                filtered = filtered.Where(po => po.Status == SelectedStatus);
            }

            foreach (var po in filtered)
            {
                FilteredPurchaseOrders.Add(po);
            }
        }

        private void AddPurchaseOrder()
        {
            System.Windows.MessageBox.Show("Add Purchase Order functionality will be implemented with a dialog.", "Add Purchase Order", 
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }

        private void EditPurchaseOrder(PurchaseOrder? purchaseOrder)
        {
            var poToEdit = purchaseOrder ?? SelectedPurchaseOrder;
            if (poToEdit != null)
            {
                System.Windows.MessageBox.Show($"Edit Purchase Order functionality will be implemented with a dialog for: {poToEdit.PONumber}", "Edit Purchase Order", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
        }

        private async void DeletePurchaseOrder(PurchaseOrder? purchaseOrder)
        {
            var poToDelete = purchaseOrder ?? SelectedPurchaseOrder;
            if (poToDelete != null)
            {
                var result = System.Windows.MessageBox.Show(
                    $"Are you sure you want to delete purchase order '{poToDelete.PONumber}'?\n\nThis action cannot be undone.",
                    "Confirm Delete",
                    System.Windows.MessageBoxButton.YesNo,
                    System.Windows.MessageBoxImage.Warning);

                if (result == System.Windows.MessageBoxResult.Yes)
                {
                    try
                    {
                        if (_purchaseOrderService != null)
                        {
                            var success = await _purchaseOrderService.DeletePurchaseOrderAsync(poToDelete.Id);
                            if (success)
                            {
                                System.Windows.MessageBox.Show("Purchase order deleted successfully!", "Success", 
                                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                                await LoadPurchaseOrdersAsync();
                            }
                            else
                            {
                                System.Windows.MessageBox.Show("Failed to delete purchase order. Only pending orders can be deleted.", "Error", 
                                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error deleting purchase order: {ex.Message}");
                        System.Windows.MessageBox.Show($"Error deleting purchase order: {ex.Message}", "Error", 
                            System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                    }
                }
            }
        }

        private async void ApprovePurchaseOrder(PurchaseOrder? purchaseOrder)
        {
            var poToApprove = purchaseOrder ?? SelectedPurchaseOrder;
            if (poToApprove != null && poToApprove.Status == "Pending")
            {
                try
                {
                    if (_purchaseOrderService != null)
                    {
                        var success = await _purchaseOrderService.ApprovePurchaseOrderAsync(poToApprove.Id);
                        if (success)
                        {
                            System.Windows.MessageBox.Show("Purchase order approved successfully!", "Success", 
                                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                            await LoadPurchaseOrdersAsync();
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("Failed to approve purchase order.", "Error", 
                                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error approving purchase order: {ex.Message}");
                    System.Windows.MessageBox.Show($"Error approving purchase order: {ex.Message}", "Error", 
                        System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
        }

        private async void CompletePurchaseOrder(PurchaseOrder? purchaseOrder)
        {
            var poToComplete = purchaseOrder ?? SelectedPurchaseOrder;
            if (poToComplete != null && poToComplete.Status == "Approved")
            {
                try
                {
                    if (_purchaseOrderService != null)
                    {
                        var success = await _purchaseOrderService.CompletePurchaseOrderAsync(poToComplete.Id);
                        if (success)
                        {
                            System.Windows.MessageBox.Show("Purchase order completed successfully!", "Success", 
                                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                            await LoadPurchaseOrdersAsync();
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("Failed to complete purchase order.", "Error", 
                                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error completing purchase order: {ex.Message}");
                    System.Windows.MessageBox.Show($"Error completing purchase order: {ex.Message}", "Error", 
                        System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
        }
    }
}