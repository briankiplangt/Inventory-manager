using System.ComponentModel.DataAnnotations;
using System.Windows.Input;
using InventoryManager.Commands;
using InventoryManager.Models;
using InventoryManager.Services;

namespace InventoryManager.ViewModels
{
    public class AddEditSupplierViewModel : BaseViewModel
    {
        private readonly ISupplierService? _supplierService;
        private Supplier _supplier;
        private string _dialogTitle;

        public Supplier Supplier
        {
            get => _supplier;
            set => SetProperty(ref _supplier, value);
        }

        public string DialogTitle
        {
            get => _dialogTitle;
            set => SetProperty(ref _dialogTitle, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public bool IsEditMode { get; private set; }

        public AddEditSupplierViewModel()
        {
            // Design-time constructor
            _supplier = new Supplier();
            _dialogTitle = "Add New Supplier";
            SaveCommand = new AsyncRelayCommand(SaveSupplierAsync);
            CancelCommand = new RelayCommand(() => { });
        }

        public AddEditSupplierViewModel(ISupplierService supplierService)
        {
            _supplierService = supplierService;
            _supplier = new Supplier();
            _dialogTitle = "Add New Supplier";

            SaveCommand = new AsyncRelayCommand(SaveSupplierAsync);
            CancelCommand = new RelayCommand(() => { });
        }

        public void SetSupplier(Supplier? supplier)
        {
            if (supplier != null)
            {
                IsEditMode = true;
                DialogTitle = $"Edit Supplier - {supplier.Name}";
                Supplier = new Supplier
                {
                    Id = supplier.Id,
                    Name = supplier.Name,
                    ContactPerson = supplier.ContactPerson,
                    Email = supplier.Email,
                    Phone = supplier.Phone,
                    Address = supplier.Address,
                    IsActive = supplier.IsActive
                };
            }
            else
            {
                IsEditMode = false;
                DialogTitle = "Add New Supplier";
                Supplier = new Supplier
                {
                    IsActive = true
                };
            }
        }

        private async Task SaveSupplierAsync()
        {
            try
            {
                // Validate the supplier
                var validationResults = ValidateSupplier();
                if (validationResults.Any())
                {
                    var errors = string.Join("\n", validationResults.Select(v => v.ErrorMessage));
                    System.Windows.MessageBox.Show($"Please fix the following errors:\n\n{errors}", 
                        "Validation Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    return;
                }

                // Save the supplier
                if (_supplierService != null)
                {
                    if (IsEditMode)
                    {
                        await _supplierService.UpdateSupplierAsync(Supplier);
                        System.Windows.MessageBox.Show("Supplier updated successfully!", "Success", 
                            System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                    }
                    else
                    {
                        await _supplierService.CreateSupplierAsync(Supplier);
                        System.Windows.MessageBox.Show("Supplier created successfully!", "Success", 
                            System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                    }

                    // Close the dialog
                    if (System.Windows.Application.Current.Windows.OfType<Views.Dialogs.AddEditSupplierDialog>().FirstOrDefault() is var dialog)
                    {
                        dialog.DialogResult = true;
                        dialog.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error saving supplier: {ex.Message}", "Error", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private List<ValidationResult> ValidateSupplier()
        {
            var results = new List<ValidationResult>();

            // Custom validation
            if (string.IsNullOrWhiteSpace(Supplier.Name))
                results.Add(new ValidationResult("Company name is required."));

            if (!string.IsNullOrWhiteSpace(Supplier.Email) && !IsValidEmail(Supplier.Email))
                results.Add(new ValidationResult("Please enter a valid email address."));

            return results;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}