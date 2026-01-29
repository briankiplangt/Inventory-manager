using System.Windows.Controls;
using InventoryManager.ViewModels;

namespace InventoryManager.Views
{
    public partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            InitializeComponent();
            
            // Wire up quick action buttons
            btnQuickSale.Click += (s, e) => NavigateToSales();
            btnAddProduct.Click += (s, e) => NavigateToAddProduct();
            btnViewReports.Click += (s, e) => NavigateToReports();
        }

        private void NavigateToSales()
        {
            // Navigate to sales view
            var mainWindow = System.Windows.Application.Current.MainWindow as MainWindow;
            // Implementation would depend on your navigation system
        }

        private void NavigateToAddProduct()
        {
            // Open add product dialog
            var dialog = new Dialogs.AddEditProductDialog();
            dialog.DataContext = App.GetService<AddEditProductViewModel>();
            dialog.ShowDialog();
        }

        private void NavigateToReports()
        {
            // Navigate to reports view
            var mainWindow = System.Windows.Application.Current.MainWindow as MainWindow;
            // Implementation would depend on your navigation system
        }
    }
}