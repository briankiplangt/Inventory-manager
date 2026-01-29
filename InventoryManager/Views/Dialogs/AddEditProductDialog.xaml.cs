using System.Windows;
using InventoryManager.ViewModels;

namespace InventoryManager.Views.Dialogs
{
    public partial class AddEditProductDialog : Window
    {
        public AddEditProductDialog()
        {
            InitializeComponent();
        }

        public AddEditProductDialog(AddEditProductViewModel viewModel) : this()
        {
            DataContext = viewModel;
        }
    }
}