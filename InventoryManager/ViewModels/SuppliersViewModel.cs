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
    public class SuppliersViewModel : BaseViewModel
    {
        private readonly ISupplierService? _supplierService;
        private string _searchText = string.Empty;
        private Supplier? _selectedSupplier;

        public ObservableCollection<Supplier> Suppliers { get; } = new();
        public ObservableCollection<Supplier> FilteredSuppliers { get; } = new();

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    FilterSuppliers();
                }
            }
        }

        public Supplier? SelectedSupplier
        {
            get => _selectedSupplier;
            set => SetProperty(ref _selectedSupplier, value);
        }

        // Commands
        public ICommand AddSupplierCommand { get; }
        public ICommand EditSupplierCommand { get; }
        public ICommand DeleteSupplierCommand { get; }
        public ICommand EmailSupplierCommand { get; }
        public ICommand RefreshCommand { get; }

        public SuppliersViewModel()
        {
            // Design-time constructor
            AddSupplierCommand = new RelayCommand(() => AddSupplier());
            EditSupplierCommand = new RelayCommand(param => EditSupplier(param as Supplier));
            DeleteSupplierCommand = new RelayCommand(param => DeleteSupplier(param as Supplier));
            EmailSupplierCommand = new RelayCommand(param => EmailSupplier(param as Supplier));
            RefreshCommand = new AsyncRelayCommand(LoadSuppliersAsync);

            LoadSampleSuppliers();
        }

        public SuppliersViewModel(ISupplierService supplierService)
        {
            _supplierService = supplierService;
            
            AddSupplierCommand = new RelayCommand(() => AddSupplier());
            EditSupplierCommand = new RelayCommand(param => EditSupplier(param as Supplier));
            DeleteSupplierCommand = new RelayCommand(param => DeleteSupplier(param as Supplier));
            EmailSupplierCommand = new RelayCommand(param => EmailSupplier(param as Supplier));
            RefreshCommand = new AsyncRelayCommand(LoadSuppliersAsync);

            _ = LoadSuppliersAsync();
        }

        private void LoadSampleSuppliers()
        {
            // Sample data for design-time
            Suppliers.Clear();
            Suppliers.Add(new Supplier { Id = 1, Name = "TechCorp Solutions", ContactPerson = "John Anderson", Email = "john@techcorp.com", Phone = "(555) 123-4567", IsActive = true });
            Suppliers.Add(new Supplier { Id = 2, Name = "Office Supplies Inc", ContactPerson = "Sarah Wilson", Email = "sarah@officesupplies.com", Phone = "(555) 987-6543", IsActive = true });
            Suppliers.Add(new Supplier { Id = 3, Name = "Global Electronics Ltd", ContactPerson = "Mike Chen", Email = "mike@globalelectronics.com", Phone = "(555) 456-7890", IsActive = false });
            
            FilterSuppliers();
        }

        private async Task LoadSuppliersAsync()
        {
            try
            {
                if (_supplierService != null)
                {
                    var suppliers = await _supplierService.GetAllSuppliersAsync();
                    
                    Suppliers.Clear();
                    foreach (var supplier in suppliers)
                    {
                        Suppliers.Add(supplier);
                    }
                    
                    FilterSuppliers();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading suppliers: {ex.Message}");
                LoadSampleSuppliers(); // Fallback to sample data
            }
        }

        private void FilterSuppliers()
        {
            FilteredSuppliers.Clear();
            
            var filtered = string.IsNullOrWhiteSpace(SearchText) 
                ? Suppliers 
                : Suppliers.Where(s => 
                    s.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    (s.ContactPerson?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (s.Email?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false));

            foreach (var supplier in filtered)
            {
                FilteredSuppliers.Add(supplier);
            }
        }

        private void AddSupplier()
        {
            try
            {
                var viewModel = App.GetService<AddEditSupplierViewModel>();
                viewModel.SetSupplier(null);
                var dialog = new Views.Dialogs.AddEditSupplierDialog(viewModel);
                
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
                
                if (dialog.ShowDialog() == true)
                {
                    // Refresh the suppliers list
                    _ = LoadSuppliersAsync();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error opening Add Supplier dialog: {ex.Message}");
                System.Windows.MessageBox.Show("Error opening Add Supplier dialog. Please try again.", "Error", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void EditSupplier(Supplier? supplier)
        {
            var supplierToEdit = supplier ?? SelectedSupplier;
            if (supplierToEdit != null)
            {
                try
                {
                    var viewModel = App.GetService<AddEditSupplierViewModel>();
                    viewModel.SetSupplier(supplierToEdit);
                    var dialog = new Views.Dialogs.AddEditSupplierDialog(viewModel);
                    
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
                    
                    if (dialog.ShowDialog() == true)
                    {
                        // Refresh the suppliers list
                        _ = LoadSuppliersAsync();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error opening Edit Supplier dialog: {ex.Message}");
                    System.Windows.MessageBox.Show("Error opening Edit Supplier dialog. Please try again.", "Error", 
                        System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
        }

        private async void DeleteSupplier(Supplier? supplier)
        {
            var supplierToDelete = supplier ?? SelectedSupplier;
            if (supplierToDelete != null)
            {
                var result = System.Windows.MessageBox.Show(
                    $"Are you sure you want to delete the supplier '{supplierToDelete.Name}'?\n\nThis action cannot be undone.",
                    "Confirm Delete",
                    System.Windows.MessageBoxButton.YesNo,
                    System.Windows.MessageBoxImage.Warning);

                if (result == System.Windows.MessageBoxResult.Yes)
                {
                    try
                    {
                        if (_supplierService != null)
                        {
                            var success = await _supplierService.DeleteSupplierAsync(supplierToDelete.Id);
                            if (success)
                            {
                                System.Windows.MessageBox.Show("Supplier deleted successfully!", "Success", 
                                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                                await LoadSuppliersAsync();
                            }
                            else
                            {
                                System.Windows.MessageBox.Show("Failed to delete supplier. Please try again.", "Error", 
                                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error deleting supplier: {ex.Message}");
                        System.Windows.MessageBox.Show($"Error deleting supplier: {ex.Message}", "Error", 
                            System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                    }
                }
            }
        }

        private void EmailSupplier(Supplier? supplier)
        {
            var supplierToEmail = supplier ?? SelectedSupplier;
            if (supplierToEmail != null)
            {
                if (string.IsNullOrWhiteSpace(supplierToEmail.Email))
                {
                    System.Windows.MessageBox.Show($"No email address found for supplier '{supplierToEmail.Name}'.", "No Email", 
                        System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    return;
                }

                try
                {
                    // Create email content
                    var subject = $"Business Inquiry - {supplierToEmail.Name}";
                    var body = $"Dear {supplierToEmail.ContactPerson ?? "Sir/Madam"},%0D%0A%0D%0A" +
                              $"We hope this email finds you well.%0D%0A%0D%0A" +
                              $"We are reaching out regarding our business relationship and would like to discuss:%0D%0A" +
                              $"- Current product availability%0D%0A" +
                              $"- Pricing updates%0D%0A" +
                              $"- New product offerings%0D%0A%0D%0A" +
                              $"Please let us know a convenient time to connect.%0D%0A%0D%0A" +
                              $"Best regards,%0D%0A" +
                              $"Inventory Management Team";

                    // Create mailto URL
                    var mailtoUrl = $"mailto:{supplierToEmail.Email}?subject={subject}&body={body}";
                    
                    // Open default email client
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = mailtoUrl,
                        UseShellExecute = true
                    });

                    System.Windows.MessageBox.Show($"Email client opened for: {supplierToEmail.Email}", "Email Sent", 
                        System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error opening email client: {ex.Message}");
                    System.Windows.MessageBox.Show($"Could not open email client.\n\nSupplier Email: {supplierToEmail.Email}\nContact: {supplierToEmail.ContactPerson}", "Email Error", 
                        System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
        }
    }
}