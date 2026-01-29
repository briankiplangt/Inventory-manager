using System.Windows;

namespace InventoryManager.Views.Dialogs
{
    public partial class BarcodeScannerDialog : Window
    {
        public string ScannedBarcode { get; set; } = string.Empty;

        public BarcodeScannerDialog()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}