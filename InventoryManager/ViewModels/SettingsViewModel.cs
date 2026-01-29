using System.Collections.ObjectModel;
using System.Windows.Input;
using InventoryManager.Commands;
using InventoryManager.Models;

namespace InventoryManager.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        // General Settings
        private string _companyName = "Inventory Management System";
        private string _companyAddress = "123 Business Street, City, State 12345";
        private string _companyPhone = "(555) 123-4567";
        private string _companyEmail = "info@company.com";
        private string _currency = "USD";
        private string _timezone = "UTC-5";

        // Inventory Settings
        private int _lowStockThreshold = 10;
        private int _criticalStockThreshold = 5;
        private bool _autoReorderEnabled = false;
        private string _skuFormat = "SKU-{0:D6}";
        private bool _trackSerialNumbers = false;

        // Security Settings
        private int _sessionTimeoutMinutes = 30;
        private int _passwordMinLength = 8;
        private bool _requireSpecialCharacters = true;
        private bool _enableTwoFactor = false;
        private int _maxLoginAttempts = 3;

        // System Settings
        private bool _enableAuditLog = true;
        private bool _enableBackups = true;
        private int _backupRetentionDays = 30;
        private bool _enableNotifications = true;
        private string _theme = "Light";

        public ObservableCollection<string> CurrencyOptions { get; } = new()
        {
            "USD", "EUR", "GBP", "CAD", "AUD", "JPY", "CNY"
        };

        public ObservableCollection<string> TimezoneOptions { get; } = new()
        {
            "UTC-12", "UTC-11", "UTC-10", "UTC-9", "UTC-8", "UTC-7", "UTC-6", 
            "UTC-5", "UTC-4", "UTC-3", "UTC-2", "UTC-1", "UTC", "UTC+1", 
            "UTC+2", "UTC+3", "UTC+4", "UTC+5", "UTC+6", "UTC+7", "UTC+8", 
            "UTC+9", "UTC+10", "UTC+11", "UTC+12"
        };

        public ObservableCollection<string> ThemeOptions { get; } = new()
        {
            "Light", "Dark", "Auto"
        };

        // General Settings Properties
        public string CompanyName
        {
            get => _companyName;
            set => SetProperty(ref _companyName, value);
        }

        public string CompanyAddress
        {
            get => _companyAddress;
            set => SetProperty(ref _companyAddress, value);
        }

        public string CompanyPhone
        {
            get => _companyPhone;
            set => SetProperty(ref _companyPhone, value);
        }

        public string CompanyEmail
        {
            get => _companyEmail;
            set => SetProperty(ref _companyEmail, value);
        }

        public string Currency
        {
            get => _currency;
            set => SetProperty(ref _currency, value);
        }

        public string Timezone
        {
            get => _timezone;
            set => SetProperty(ref _timezone, value);
        }

        // Inventory Settings Properties
        public int LowStockThreshold
        {
            get => _lowStockThreshold;
            set => SetProperty(ref _lowStockThreshold, value);
        }

        public int CriticalStockThreshold
        {
            get => _criticalStockThreshold;
            set => SetProperty(ref _criticalStockThreshold, value);
        }

        public bool AutoReorderEnabled
        {
            get => _autoReorderEnabled;
            set => SetProperty(ref _autoReorderEnabled, value);
        }

        public string SkuFormat
        {
            get => _skuFormat;
            set => SetProperty(ref _skuFormat, value);
        }

        public bool TrackSerialNumbers
        {
            get => _trackSerialNumbers;
            set => SetProperty(ref _trackSerialNumbers, value);
        }

        // Security Settings Properties
        public int SessionTimeoutMinutes
        {
            get => _sessionTimeoutMinutes;
            set => SetProperty(ref _sessionTimeoutMinutes, value);
        }

        public int PasswordMinLength
        {
            get => _passwordMinLength;
            set => SetProperty(ref _passwordMinLength, value);
        }

        public bool RequireSpecialCharacters
        {
            get => _requireSpecialCharacters;
            set => SetProperty(ref _requireSpecialCharacters, value);
        }

        public bool EnableTwoFactor
        {
            get => _enableTwoFactor;
            set => SetProperty(ref _enableTwoFactor, value);
        }

        public int MaxLoginAttempts
        {
            get => _maxLoginAttempts;
            set => SetProperty(ref _maxLoginAttempts, value);
        }

        // System Settings Properties
        public bool EnableAuditLog
        {
            get => _enableAuditLog;
            set => SetProperty(ref _enableAuditLog, value);
        }

        public bool EnableBackups
        {
            get => _enableBackups;
            set => SetProperty(ref _enableBackups, value);
        }

        public int BackupRetentionDays
        {
            get => _backupRetentionDays;
            set => SetProperty(ref _backupRetentionDays, value);
        }

        public bool EnableNotifications
        {
            get => _enableNotifications;
            set => SetProperty(ref _enableNotifications, value);
        }

        public string Theme
        {
            get => _theme;
            set => SetProperty(ref _theme, value);
        }

        // Commands
        public ICommand SaveSettingsCommand { get; }
        public ICommand ResetSettingsCommand { get; }
        public ICommand ExportSettingsCommand { get; }
        public ICommand ImportSettingsCommand { get; }
        public ICommand TestEmailCommand { get; }
        public ICommand BackupNowCommand { get; }
        public ICommand RestoreBackupCommand { get; }

        public SettingsViewModel()
        {
            SaveSettingsCommand = new AsyncRelayCommand(SaveSettingsAsync);
            ResetSettingsCommand = new RelayCommand(() => ResetSettings());
            ExportSettingsCommand = new RelayCommand(() => ExportSettings());
            ImportSettingsCommand = new RelayCommand(() => ImportSettings());
            TestEmailCommand = new RelayCommand(() => TestEmail());
            BackupNowCommand = new AsyncRelayCommand(BackupNowAsync);
            RestoreBackupCommand = new RelayCommand(() => RestoreBackup());

            LoadSettings();
        }

        private void LoadSettings()
        {
            // In a real application, load settings from database or configuration file
            // For now, using default values set in field initializers
        }

        private async Task SaveSettingsAsync()
        {
            try
            {
                // Validate settings
                if (string.IsNullOrWhiteSpace(CompanyName))
                {
                    System.Windows.MessageBox.Show("Company name is required.", "Validation Error", 
                        System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    return;
                }

                if (LowStockThreshold <= CriticalStockThreshold)
                {
                    System.Windows.MessageBox.Show("Low stock threshold must be greater than critical stock threshold.", "Validation Error", 
                        System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    return;
                }

                if (PasswordMinLength < 6)
                {
                    System.Windows.MessageBox.Show("Password minimum length must be at least 6 characters.", "Validation Error", 
                        System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    return;
                }

                // Simulate saving settings
                await Task.Delay(500);

                System.Windows.MessageBox.Show("Settings saved successfully!", "Success", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving settings: {ex.Message}");
                System.Windows.MessageBox.Show($"Error saving settings: {ex.Message}", "Error", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void ResetSettings()
        {
            var result = System.Windows.MessageBox.Show(
                "Are you sure you want to reset all settings to default values?\n\nThis action cannot be undone.",
                "Confirm Reset",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Warning);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                // Reset to default values
                CompanyName = "Inventory Management System";
                CompanyAddress = "123 Business Street, City, State 12345";
                CompanyPhone = "(555) 123-4567";
                CompanyEmail = "info@company.com";
                Currency = "USD";
                Timezone = "UTC-5";

                LowStockThreshold = 10;
                CriticalStockThreshold = 5;
                AutoReorderEnabled = false;
                SkuFormat = "SKU-{0:D6}";
                TrackSerialNumbers = false;

                SessionTimeoutMinutes = 30;
                PasswordMinLength = 8;
                RequireSpecialCharacters = true;
                EnableTwoFactor = false;
                MaxLoginAttempts = 3;

                EnableAuditLog = true;
                EnableBackups = true;
                BackupRetentionDays = 30;
                EnableNotifications = true;
                Theme = "Light";

                System.Windows.MessageBox.Show("Settings have been reset to default values.", "Settings Reset", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
        }

        private void ExportSettings()
        {
            System.Windows.MessageBox.Show("Export settings functionality will be implemented.\n\nThis will save current settings to a file.", "Export Settings", 
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }

        private void ImportSettings()
        {
            System.Windows.MessageBox.Show("Import settings functionality will be implemented.\n\nThis will load settings from a file.", "Import Settings", 
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }

        private void TestEmail()
        {
            if (string.IsNullOrWhiteSpace(CompanyEmail))
            {
                System.Windows.MessageBox.Show("Please enter a company email address first.", "Email Required", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            System.Windows.MessageBox.Show($"Test email will be sent to: {CompanyEmail}\n\nEmail functionality will be implemented.", "Test Email", 
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }

        private async Task BackupNowAsync()
        {
            try
            {
                System.Windows.MessageBox.Show("Creating backup...", "Backup", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);

                // Simulate backup process
                await Task.Delay(2000);

                System.Windows.MessageBox.Show($"Backup completed successfully!\n\nBackup saved to: backup_{DateTime.Now:yyyyMMdd_HHmmss}.db", "Backup Complete", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creating backup: {ex.Message}");
                System.Windows.MessageBox.Show($"Error creating backup: {ex.Message}", "Backup Error", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void RestoreBackup()
        {
            var result = System.Windows.MessageBox.Show(
                "Are you sure you want to restore from backup?\n\nThis will replace all current data with backup data.\n\nThis action cannot be undone.",
                "Confirm Restore",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Warning);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                System.Windows.MessageBox.Show("Restore functionality will be implemented.\n\nThis will restore data from a selected backup file.", "Restore Backup", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
        }
    }
}