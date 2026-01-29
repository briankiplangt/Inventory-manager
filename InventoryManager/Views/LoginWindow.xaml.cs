using System.Windows;
using InventoryManager.ViewModels;

namespace InventoryManager.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            DataContext = App.GetService<LoginViewModel>();
            
            // Wire up events
            var viewModel = (LoginViewModel)DataContext;
            viewModel.LoginSuccessful += OnLoginSuccessful;
            viewModel.LoginFailed += OnLoginFailed;
            
            // Handle password changes since PasswordBox doesn't support binding
            txtPassword.PasswordChanged += (s, e) => {
                viewModel.Password = txtPassword.Password;
            };
            
            // Load saved credentials
            viewModel.LoadSavedCredentials();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var viewModel = (LoginViewModel)DataContext;
            // Update password from PasswordBox since it doesn't support binding
            viewModel.Password = txtPassword.Password;
            
            if (viewModel.LoginCommand.CanExecute(null))
            {
                viewModel.LoginCommand.Execute(null);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void OnLoginSuccessful(object? sender, Models.User user)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Login successful for user: {user.Username}");
                
                // Open main window from Views namespace
                var mainWindow = new Views.MainWindow();
                var mainViewModel = App.GetService<MainViewModel>();
                mainWindow.DataContext = mainViewModel;
                
                System.Diagnostics.Debug.WriteLine("Main window created and ViewModel assigned");
                
                // Initialize main window with user
                _ = mainViewModel.InitializeAsync(user);
                
                System.Diagnostics.Debug.WriteLine("ViewModel initialized, showing main window");
                
                mainWindow.Show();
                this.Close();
                
                System.Diagnostics.Debug.WriteLine("Main window shown, login window closed");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in OnLoginSuccessful: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                MessageBox.Show($"Error opening main window: {ex.Message}\n\nInner Exception: {ex.InnerException?.Message}", 
                    "Main Window Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnLoginFailed(object? sender, System.EventArgs e)
        {
            // Clear password field on failed login
            txtPassword.Clear();
            txtPassword.Focus();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // Clean up event handlers
            var viewModel = (LoginViewModel)DataContext;
            viewModel.LoginSuccessful -= OnLoginSuccessful;
            viewModel.LoginFailed -= OnLoginFailed;
        }
    }
}