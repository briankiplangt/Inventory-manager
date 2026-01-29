using System.Windows;
using InventoryManager.ViewModels;

namespace InventoryManager.Views.Dialogs
{
    public partial class AddEditSupplierDialog : Window
    {
        public AddEditSupplierDialog()
        {
            InitializeComponent();
        }

        public AddEditSupplierDialog(AddEditSupplierViewModel viewModel) : this()
        {
            DataContext = viewModel;
        }
    }
}