using System.Globalization;
using System.Windows;
using System.Windows.Data;
using InventoryManager.ViewModels;
using InventoryManager.Views;

namespace InventoryManager.Views
{
    public class ViewVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string currentView && parameter is string targetView)
            {
                if (targetView == "Default")
                {
                    // Show default content for views that don't have specific content yet
                    return (currentView != "Dashboard" && currentView != "Products") 
                        ? Visibility.Visible 
                        : Visibility.Collapsed;
                }
                
                return currentView == targetView ? Visibility.Visible : Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public partial class MainWindow : Window
    {
        private MainViewModel? _viewModel;

        public MainWindow()
        {
            InitializeComponent();
        }

        protected override void OnSourceInitialized(System.EventArgs e)
        {
            base.OnSourceInitialized(e);
            
            // Set DataContext after window is initialized
            if (DataContext is MainViewModel viewModel)
            {
                _viewModel = viewModel;
                _viewModel.LogoutRequested += OnLogoutRequested;
            }
        }

        private void OnLogoutRequested(object? sender, System.EventArgs e)
        {
            // Show confirmation dialog
            var result = MessageBox.Show(
                "Are you sure you want to logout?", 
                "Confirm Logout", 
                MessageBoxButton.YesNo, 
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // Clear any cached data
                _viewModel?.ClearForm();
                
                // Show login window
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                
                // Close main window
                this.Close();
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // Clean up
            if (_viewModel != null)
            {
                _viewModel.LogoutRequested -= OnLogoutRequested;
            }
        }
    }
}