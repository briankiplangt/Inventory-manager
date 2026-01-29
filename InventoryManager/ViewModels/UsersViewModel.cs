using System.Collections.ObjectModel;
using System.Windows.Input;
using InventoryManager.Commands;
using InventoryManager.Models;
using InventoryManager.Services;

namespace InventoryManager.ViewModels
{
    public class UsersViewModel : BaseViewModel
    {
        private readonly IUserService? _userService;
        private string _searchText = string.Empty;
        private User? _selectedUser;

        public ObservableCollection<User> Users { get; } = new();
        public ObservableCollection<User> FilteredUsers { get; } = new();
        public ObservableCollection<Role> Roles { get; } = new();

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    FilterUsers();
                }
            }
        }

        public User? SelectedUser
        {
            get => _selectedUser;
            set => SetProperty(ref _selectedUser, value);
        }

        // Commands
        public ICommand AddUserCommand { get; }
        public ICommand EditUserCommand { get; }
        public ICommand DeleteUserCommand { get; }
        public ICommand ResetPasswordCommand { get; }
        public ICommand RefreshCommand { get; }

        public UsersViewModel()
        {
            // Design-time constructor
            AddUserCommand = new RelayCommand(() => AddUser());
            EditUserCommand = new RelayCommand(param => EditUser(param as User));
            DeleteUserCommand = new RelayCommand(param => DeleteUser(param as User));
            ResetPasswordCommand = new RelayCommand(param => ResetPassword(param as User));
            RefreshCommand = new AsyncRelayCommand(LoadUsersAsync);

            LoadSampleUsers();
        }

        public UsersViewModel(IUserService userService)
        {
            _userService = userService;
            
            AddUserCommand = new RelayCommand(() => AddUser());
            EditUserCommand = new RelayCommand(param => EditUser(param as User));
            DeleteUserCommand = new RelayCommand(param => DeleteUser(param as User));
            ResetPasswordCommand = new RelayCommand(param => ResetPassword(param as User));
            RefreshCommand = new AsyncRelayCommand(LoadUsersAsync);

            _ = LoadUsersAsync();
        }

        private void LoadSampleUsers()
        {
            // Sample data for design-time
            Users.Clear();
            Users.Add(new User { Id = 1, Username = "admin", FirstName = "System", LastName = "Administrator", Email = "admin@company.com", IsActive = true, Role = new Role { Name = "SuperAdmin" } });
            Users.Add(new User { Id = 2, Username = "manager1", FirstName = "John", LastName = "Manager", Email = "john@company.com", IsActive = true, Role = new Role { Name = "Manager" } });
            Users.Add(new User { Id = 3, Username = "staff1", FirstName = "Jane", LastName = "Staff", Email = "jane@company.com", IsActive = true, Role = new Role { Name = "Staff" } });
            
            FilterUsers();
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                if (_userService != null)
                {
                    var users = await _userService.GetAllUsersAsync();
                    var roles = await _userService.GetAllRolesAsync();
                    
                    Users.Clear();
                    foreach (var user in users)
                    {
                        Users.Add(user);
                    }

                    Roles.Clear();
                    foreach (var role in roles)
                    {
                        Roles.Add(role);
                    }
                    
                    FilterUsers();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading users: {ex.Message}");
                LoadSampleUsers(); // Fallback to sample data
            }
        }

        private void FilterUsers()
        {
            FilteredUsers.Clear();
            
            var filtered = string.IsNullOrWhiteSpace(SearchText) 
                ? Users 
                : Users.Where(u => 
                    u.Username.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    (u.FirstName?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (u.LastName?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (u.Email?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false));

            foreach (var user in filtered)
            {
                FilteredUsers.Add(user);
            }
        }

        private void AddUser()
        {
            System.Windows.MessageBox.Show("Add User functionality will be implemented with a dialog.", "Add User", 
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }

        private void EditUser(User? user)
        {
            var userToEdit = user ?? SelectedUser;
            if (userToEdit != null)
            {
                System.Windows.MessageBox.Show($"Edit User functionality will be implemented with a dialog for: {userToEdit.Username}", "Edit User", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
        }

        private async void DeleteUser(User? user)
        {
            var userToDelete = user ?? SelectedUser;
            if (userToDelete != null)
            {
                var result = System.Windows.MessageBox.Show(
                    $"Are you sure you want to deactivate the user '{userToDelete.Username}'?\n\nThis will disable their access to the system.",
                    "Confirm Deactivate",
                    System.Windows.MessageBoxButton.YesNo,
                    System.Windows.MessageBoxImage.Warning);

                if (result == System.Windows.MessageBoxResult.Yes)
                {
                    try
                    {
                        if (_userService != null)
                        {
                            var success = await _userService.DeleteUserAsync(userToDelete.Id);
                            if (success)
                            {
                                System.Windows.MessageBox.Show("User deactivated successfully!", "Success", 
                                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                                await LoadUsersAsync();
                            }
                            else
                            {
                                System.Windows.MessageBox.Show("Failed to deactivate user. Please try again.", "Error", 
                                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error deactivating user: {ex.Message}");
                        System.Windows.MessageBox.Show($"Error deactivating user: {ex.Message}", "Error", 
                            System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                    }
                }
            }
        }

        private async void ResetPassword(User? user)
        {
            var userToReset = user ?? SelectedUser;
            if (userToReset != null)
            {
                var result = System.Windows.MessageBox.Show(
                    $"Are you sure you want to reset the password for '{userToReset.Username}'?\n\nThe password will be reset to 'password123'.",
                    "Confirm Password Reset",
                    System.Windows.MessageBoxButton.YesNo,
                    System.Windows.MessageBoxImage.Question);

                if (result == System.Windows.MessageBoxResult.Yes)
                {
                    try
                    {
                        if (_userService != null)
                        {
                            var success = await _userService.ResetPasswordAsync(userToReset.Id, "password123");
                            if (success)
                            {
                                System.Windows.MessageBox.Show("Password reset successfully!\n\nNew password: password123", "Success", 
                                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                            }
                            else
                            {
                                System.Windows.MessageBox.Show("Failed to reset password. Please try again.", "Error", 
                                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error resetting password: {ex.Message}");
                        System.Windows.MessageBox.Show($"Error resetting password: {ex.Message}", "Error", 
                            System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}