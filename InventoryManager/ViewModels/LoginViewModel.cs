using System.Windows.Input;
using InventoryManager.Commands;
using InventoryManager.Models;
using InventoryManager.Services;

namespace InventoryManager.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly IAuthenticationService _authService;

        public LoginViewModel(IAuthenticationService authService)
        {
            _authService = authService;
            LoginCommand = new AsyncRelayCommand(LoginAsync, CanLogin);
        }

        private string _username = string.Empty;
        public string Username
        {
            get => _username;
            set
            {
                if (SetProperty(ref _username, value))
                {
                    ((AsyncRelayCommand)LoginCommand).RaiseCanExecuteChanged();
                }
            }
        }

        private string _password = string.Empty;
        public string Password
        {
            get => _password;
            set
            {
                if (SetProperty(ref _password, value))
                {
                    ((AsyncRelayCommand)LoginCommand).RaiseCanExecuteChanged();
                }
            }
        }

        private bool _rememberMe;
        public bool RememberMe
        {
            get => _rememberMe;
            set => SetProperty(ref _rememberMe, value);
        }

        public ICommand LoginCommand { get; }

        public event EventHandler<User>? LoginSuccessful;
        public event EventHandler? LoginFailed;

        private bool CanLogin()
        {
            return !string.IsNullOrWhiteSpace(Username) && 
                   !string.IsNullOrWhiteSpace(Password) && 
                   !IsBusy;
        }

        private async Task LoginAsync()
        {
            await ExecuteAsync(async () =>
            {
                System.Diagnostics.Debug.WriteLine($"Attempting login for username: {Username}");
                
                var user = await _authService.LoginAsync(Username, Password);
                
                System.Diagnostics.Debug.WriteLine($"Login result: {(user != null ? "SUCCESS" : "FAILED")}");
                
                if (user != null)
                {
                    System.Diagnostics.Debug.WriteLine($"User details: {user.FullName}, Role: {user.Role?.Name}");
                    
                    ShowSuccess($"Welcome, {user.FullName}!");
                    
                    // Save credentials if remember me is checked
                    if (RememberMe)
                    {
                        SaveCredentials();
                    }
                    else
                    {
                        ClearSavedCredentials();
                    }

                    System.Diagnostics.Debug.WriteLine("Firing LoginSuccessful event...");
                    LoginSuccessful?.Invoke(this, user);
                    System.Diagnostics.Debug.WriteLine("LoginSuccessful event fired");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Login failed - checking if user is locked");
                    
                    // Check if user is locked
                    if (await _authService.IsUserLockedAsync(Username))
                    {
                        ShowError("Account is locked due to multiple failed login attempts. Please try again later or contact administrator.");
                    }
                    else
                    {
                        ShowError("Invalid username or password. Please try again.");
                    }
                    
                    System.Diagnostics.Debug.WriteLine("Firing LoginFailed event...");
                    LoginFailed?.Invoke(this, EventArgs.Empty);
                }
            }, "Signing in...");
        }

        public void LoadSavedCredentials()
        {
            try
            {
                // TODO: Implement proper settings storage
                // For now, disable remember me feature
                RememberMe = false;
                Username = string.Empty;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading saved credentials: {ex.Message}");
            }
        }

        private void SaveCredentials()
        {
            try
            {
                // TODO: Implement proper settings storage
                // For now, disable credential saving
                System.Diagnostics.Debug.WriteLine("Credential saving disabled - implement proper storage");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving credentials: {ex.Message}");
            }
        }

        private void ClearSavedCredentials()
        {
            try
            {
                // TODO: Implement proper settings storage
                // For now, disable credential clearing
                System.Diagnostics.Debug.WriteLine("Credential clearing disabled - implement proper storage");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error clearing credentials: {ex.Message}");
            }
        }

        public void ClearForm()
        {
            Username = string.Empty;
            Password = string.Empty;
            RememberMe = false;
            ClearMessages();
        }
    }
}