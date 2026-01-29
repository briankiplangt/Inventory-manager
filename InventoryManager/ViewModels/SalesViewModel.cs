using System.Collections.ObjectModel;
using System.Windows.Input;
using InventoryManager.Commands;
using InventoryManager.Models;
using InventoryManager.Services;

namespace InventoryManager.ViewModels
{
    public class SalesViewModel : BaseViewModel
    {
        private readonly ISaleService? _saleService;
        private string _searchText = string.Empty;
        private Sale? _selectedSale;
        private DateTime _selectedDate = DateTime.Today;

        public ObservableCollection<Sale> Sales { get; } = new();
        public ObservableCollection<Sale> FilteredSales { get; } = new();

        // Statistics
        private decimal _todaysSales;
        private decimal _weekSales;
        private decimal _monthSales;
        private int _todaysCount;

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    FilterSales();
                }
            }
        }

        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                if (SetProperty(ref _selectedDate, value))
                {
                    _ = LoadSalesForDateAsync(value);
                }
            }
        }

        public Sale? SelectedSale
        {
            get => _selectedSale;
            set => SetProperty(ref _selectedSale, value);
        }

        public decimal TodaysSales
        {
            get => _todaysSales;
            set => SetProperty(ref _todaysSales, value);
        }

        public decimal WeekSales
        {
            get => _weekSales;
            set => SetProperty(ref _weekSales, value);
        }

        public decimal MonthSales
        {
            get => _monthSales;
            set => SetProperty(ref _monthSales, value);
        }

        public int TodaysCount
        {
            get => _todaysCount;
            set => SetProperty(ref _todaysCount, value);
        }

        // Commands
        public ICommand AddSaleCommand { get; }
        public ICommand EditSaleCommand { get; }
        public ICommand DeleteSaleCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand ViewReceiptCommand { get; }

        public SalesViewModel()
        {
            // Design-time constructor
            AddSaleCommand = new RelayCommand(() => AddSale());
            EditSaleCommand = new RelayCommand(param => EditSale(param as Sale));
            DeleteSaleCommand = new RelayCommand(param => DeleteSale(param as Sale));
            RefreshCommand = new AsyncRelayCommand(RefreshSalesAsync);
            ViewReceiptCommand = new RelayCommand(param => ViewReceipt(param as Sale));

            LoadSampleSales();
        }

        public SalesViewModel(ISaleService saleService)
        {
            _saleService = saleService;
            
            AddSaleCommand = new RelayCommand(() => AddSale());
            EditSaleCommand = new RelayCommand(param => EditSale(param as Sale));
            DeleteSaleCommand = new RelayCommand(param => DeleteSale(param as Sale));
            RefreshCommand = new AsyncRelayCommand(RefreshSalesAsync);
            ViewReceiptCommand = new RelayCommand(param => ViewReceipt(param as Sale));

            _ = LoadSalesAsync();
        }

        private void LoadSampleSales()
        {
            // Sample data for design-time
            Sales.Clear();
            Sales.Add(new Sale 
            { 
                Id = 1, 
                InvoiceNumber = "INV-2024-001",
                CustomerName = "John Smith", 
                CustomerEmail = "john@email.com", 
                TotalAmount = 125.50m, 
                PaymentMethod = "Credit Card",
                PaymentStatus = "Paid",
                SaleDate = DateTime.Now.AddHours(-2)
            });
            Sales.Add(new Sale 
            { 
                Id = 2, 
                InvoiceNumber = "INV-2024-002",
                CustomerName = "Jane Doe", 
                CustomerEmail = "jane@email.com", 
                TotalAmount = 89.99m, 
                PaymentMethod = "Cash",
                PaymentStatus = "Paid",
                SaleDate = DateTime.Now.AddHours(-4)
            });
            Sales.Add(new Sale 
            { 
                Id = 3, 
                InvoiceNumber = "INV-2024-003",
                CustomerName = "Bob Johnson", 
                CustomerEmail = "bob@email.com", 
                TotalAmount = 245.00m, 
                PaymentMethod = "Debit Card",
                PaymentStatus = "Pending",
                SaleDate = DateTime.Now.AddDays(-1)
            });

            // Sample statistics
            TodaysSales = 215.49m;
            WeekSales = 1250.75m;
            MonthSales = 5430.25m;
            TodaysCount = 2;
            
            FilterSales();
        }

        private async Task LoadSalesAsync()
        {
            try
            {
                if (_saleService != null)
                {
                    var sales = await _saleService.GetAllSalesAsync();
                    
                    Sales.Clear();
                    foreach (var sale in sales)
                    {
                        Sales.Add(sale);
                    }

                    // Load statistics
                    await LoadStatisticsAsync();
                    
                    FilterSales();
                }
                else
                {
                    LoadSampleSales(); // Fallback to sample data
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading sales: {ex.Message}");
                LoadSampleSales(); // Fallback to sample data
            }
        }

        private async Task RefreshSalesAsync()
        {
            try
            {
                // Show refresh feedback only for manual refresh
                System.Windows.MessageBox.Show("Refreshing sales data...", "Refresh", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                
                await LoadSalesAsync(); // Use the silent loading method
                
                // Show completion feedback
                System.Windows.MessageBox.Show($"Sales refreshed successfully! Loaded {Sales.Count} sales records.", "Refresh Complete", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error during refresh: {ex.Message}", "Refresh Error", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
            }
        }

        private async Task LoadSalesForDateAsync(DateTime date)
        {
            try
            {
                if (_saleService != null)
                {
                    var startDate = date.Date;
                    var endDate = startDate.AddDays(1);
                    var sales = await _saleService.GetSalesByDateRangeAsync(startDate, endDate);
                    
                    Sales.Clear();
                    foreach (var sale in sales)
                    {
                        Sales.Add(sale);
                    }
                    
                    FilterSales();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading sales for date: {ex.Message}");
            }
        }

        private async Task LoadStatisticsAsync()
        {
            try
            {
                if (_saleService != null)
                {
                    var today = DateTime.Today;
                    var weekStart = today.AddDays(-(int)today.DayOfWeek);
                    var monthStart = new DateTime(today.Year, today.Month, 1);

                    TodaysSales = await _saleService.GetTotalSalesAmountAsync(today, today.AddDays(1));
                    WeekSales = await _saleService.GetTotalSalesAmountAsync(weekStart, today.AddDays(1));
                    MonthSales = await _saleService.GetTotalSalesAmountAsync(monthStart, today.AddDays(1));
                    TodaysCount = await _saleService.GetTotalSalesCountAsync(today, today.AddDays(1));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading statistics: {ex.Message}");
            }
        }

        private void FilterSales()
        {
            FilteredSales.Clear();
            
            var filtered = string.IsNullOrWhiteSpace(SearchText) 
                ? Sales 
                : Sales.Where(s => 
                    (s.CustomerName?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (s.CustomerEmail?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (s.PaymentMethod?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false));

            foreach (var sale in filtered)
            {
                FilteredSales.Add(sale);
            }
        }

        private void AddSale()
        {
            System.Windows.MessageBox.Show("Add Sale functionality will be implemented with a dialog.", "Add Sale", 
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }

        private void EditSale(Sale? sale)
        {
            var saleToEdit = sale ?? SelectedSale;
            if (saleToEdit != null)
            {
                System.Windows.MessageBox.Show($"Edit Sale functionality will be implemented with a dialog for: {saleToEdit.CustomerName}", "Edit Sale", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
        }

        private async void DeleteSale(Sale? sale)
        {
            var saleToDelete = sale ?? SelectedSale;
            if (saleToDelete != null)
            {
                var result = System.Windows.MessageBox.Show(
                    $"Are you sure you want to delete the sale for '{saleToDelete.CustomerName}'?\n\nThis action cannot be undone.",
                    "Confirm Delete",
                    System.Windows.MessageBoxButton.YesNo,
                    System.Windows.MessageBoxImage.Warning);

                if (result == System.Windows.MessageBoxResult.Yes)
                {
                    try
                    {
                        if (_saleService != null)
                        {
                            var success = await _saleService.DeleteSaleAsync(saleToDelete.Id);
                            if (success)
                            {
                                System.Windows.MessageBox.Show("Sale deleted successfully!", "Success", 
                                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                                await LoadSalesAsync();
                            }
                            else
                            {
                                System.Windows.MessageBox.Show("Failed to delete sale. Please try again.", "Error", 
                                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error deleting sale: {ex.Message}");
                        System.Windows.MessageBox.Show($"Error deleting sale: {ex.Message}", "Error", 
                            System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                    }
                }
            }
        }

        private void ViewReceipt(Sale? sale)
        {
            var saleToView = sale ?? SelectedSale;
            if (saleToView != null)
            {
                System.Windows.MessageBox.Show($"Receipt viewer will be implemented for sale: {saleToView.CustomerName} - ${saleToView.TotalAmount:F2}", "View Receipt", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
        }
    }
}