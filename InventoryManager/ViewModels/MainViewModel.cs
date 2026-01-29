using System.Collections.ObjectModel;
using System.Windows.Input;
using InventoryManager.Commands;
using InventoryManager.Models;
using InventoryManager.Services;

namespace InventoryManager.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly IAuthenticationService _authService;
        private object _currentViewModel;

        public MainViewModel(IAuthenticationService authService)
        {
            _authService = authService;
            
            // Initialize with Dashboard
            _currentViewModel = new DashboardViewModel();
            
            // Initialize commands
            NavigateCommand = new RelayCommand(param => Navigate(param?.ToString()));
            LogoutCommand = new AsyncRelayCommand(LogoutAsync);
            RefreshCommand = new AsyncRelayCommand(RefreshDataAsync);

            // Initialize menu items
            InitializeMenuItems();
        }

        public object CurrentViewModel
        {
            get => _currentViewModel;
            set => SetProperty(ref _currentViewModel, value);
        }

        private User? _currentUser;
        public User? CurrentUser
        {
            get => _currentUser;
            set
            {
                if (SetProperty(ref _currentUser, value))
                {
                    OnPropertyChanged(nameof(WelcomeMessage));
                    OnPropertyChanged(nameof(UserRole));
                    OnPropertyChanged(nameof(IsAdmin));
                    UpdateMenuVisibility();
                }
            }
        }

        public string WelcomeMessage => CurrentUser != null ? $"Welcome, {CurrentUser.FullName}" : "Welcome";
        public string UserRole => CurrentUser?.Role?.Name ?? "Unknown";
        public bool IsAdmin => CurrentUser?.Role?.Name is "SuperAdmin" or "Admin";

        // Menu Items
        public ObservableCollection<MenuItemViewModel> MenuItems { get; } = new();

        // Commands
        public ICommand NavigateCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand RefreshCommand { get; }

        // Events
        public event EventHandler? LogoutRequested;

        private void Navigate(string? destination)
        {
            if (string.IsNullOrEmpty(destination)) return;

            try
            {
                CurrentViewModel = destination switch
                {
                    "Dashboard" => App.GetService<DashboardViewModel>(),
                    "Products" => App.GetService<ProductsViewModel>(),
                    "Suppliers" => App.GetService<SuppliersViewModel>(),
                    "Inventory" => App.GetService<InventoryViewModel>(),
                    "PurchaseOrders" => App.GetService<PurchaseOrdersViewModel>(),
                    "Sales" => App.GetService<SalesViewModel>(),
                    "Reports" => App.GetService<ReportsViewModel>(),
                    "Settings" => App.GetService<SettingsViewModel>(),
                    "Users" => App.GetService<UsersViewModel>(),
                    _ => App.GetService<DashboardViewModel>()
                };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Navigation error: {ex.Message}");
                // Fallback to parameterless constructors
                CurrentViewModel = destination switch
                {
                    "Dashboard" => new DashboardViewModel(),
                    "Products" => new ProductsViewModel(),
                    "Suppliers" => new SuppliersViewModel(),
                    "Inventory" => new InventoryViewModel(),
                    "PurchaseOrders" => new PurchaseOrdersViewModel(),
                    "Sales" => new SalesViewModel(),
                    "Reports" => new ReportsViewModel(),
                    "Settings" => new SettingsViewModel(),
                    "Users" => new UsersViewModel(),
                    _ => new DashboardViewModel()
                };
            }
        }

        public async Task InitializeAsync(User user)
        {
            CurrentUser = user;
            await RefreshDataAsync();
        }

        public void ClearForm()
        {
            CurrentUser = null;
            CurrentViewModel = new DashboardViewModel();
        }

        private void InitializeMenuItems()
        {
            MenuItems.Clear();
            
            MenuItems.Add(new MenuItemViewModel
            {
                Title = "Dashboard",
                Icon = "🏠",
                Command = new RelayCommand(() => Navigate("Dashboard")),
                IsVisible = true
            });

            MenuItems.Add(new MenuItemViewModel
            {
                Title = "Products",
                Icon = "📦",
                Command = new RelayCommand(() => Navigate("Products")),
                IsVisible = true
            });

            MenuItems.Add(new MenuItemViewModel
            {
                Title = "Suppliers",
                Icon = "🏢",
                Command = new RelayCommand(() => Navigate("Suppliers")),
                IsVisible = true
            });

            MenuItems.Add(new MenuItemViewModel
            {
                Title = "Inventory",
                Icon = "📊",
                Command = new RelayCommand(() => Navigate("Inventory")),
                IsVisible = true
            });

            MenuItems.Add(new MenuItemViewModel
            {
                Title = "Purchase Orders",
                Icon = "🛒",
                Command = new RelayCommand(() => Navigate("PurchaseOrders")),
                IsVisible = true
            });

            MenuItems.Add(new MenuItemViewModel
            {
                Title = "Sales",
                Icon = "💰",
                Command = new RelayCommand(() => Navigate("Sales")),
                IsVisible = true
            });

            MenuItems.Add(new MenuItemViewModel
            {
                Title = "Reports",
                Icon = "📈",
                Command = new RelayCommand(() => Navigate("Reports")),
                IsVisible = true
            });

            MenuItems.Add(new MenuItemViewModel
            {
                Title = "Settings",
                Icon = "⚙️",
                Command = new RelayCommand(() => Navigate("Settings")),
                IsVisible = false // Will be updated based on user role
            });

            MenuItems.Add(new MenuItemViewModel
            {
                Title = "Users",
                Icon = "👥",
                Command = new RelayCommand(() => Navigate("Users")),
                IsVisible = false // Will be updated based on user role
            });
        }

        private void UpdateMenuVisibility()
        {
            if (CurrentUser == null) return;

            var settingsItem = MenuItems.FirstOrDefault(m => m.Title == "Settings");
            if (settingsItem != null)
                settingsItem.IsVisible = CanAccessSettings();

            var usersItem = MenuItems.FirstOrDefault(m => m.Title == "Users");
            if (usersItem != null)
                usersItem.IsVisible = CanAccessUsers();
        }

        private bool CanAccessSettings()
        {
            return CurrentUser?.Role?.Name is "SuperAdmin" or "Admin" or "Manager";
        }

        private bool CanAccessUsers()
        {
            return CurrentUser?.Role?.Name is "SuperAdmin" or "Admin";
        }

        private async Task LogoutAsync()
        {
            await ExecuteAsync(async () =>
            {
                await _authService.LogoutAsync();
                LogoutRequested?.Invoke(this, EventArgs.Empty);
            }, "Logging out...");
        }

        private async Task RefreshDataAsync()
        {
            await ExecuteAsync(async () =>
            {
                // Refresh current user data
                CurrentUser = await _authService.GetCurrentUserAsync();
                
                // TODO: Refresh dashboard data, notifications, etc.
                await Task.Delay(500); // Simulate data loading
                
            }, "Refreshing data...");
        }
    }

    public class MenuItemViewModel : BaseViewModel
    {
        private string _title = string.Empty;
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        private string _icon = string.Empty;
        public string Icon
        {
            get => _icon;
            set => SetProperty(ref _icon, value);
        }

        private bool _isVisible = true;
        public bool IsVisible
        {
            get => _isVisible;
            set => SetProperty(ref _isVisible, value);
        }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        public ICommand? Command { get; set; }
    }
}