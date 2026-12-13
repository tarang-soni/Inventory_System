using System.Windows;
using Inventory_System.ViewModels;

namespace Inventory_System
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>

   
    public partial class MainWindow : Window
    {
        private readonly MainViewModel viewModel = new MainViewModel();
        public MainWindow()
        {
            InitializeComponent();
            viewModel.ConfirmAction = (message) =>
            {
                return MessageBox.Show(message, "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            };
            DataContext = viewModel;
            viewModel.ProductsRefreshed += ViewModel_ProductsRefreshed;
        }

        private void ViewModel_ProductsRefreshed(object? sender, ProductsRefreshedEventArgs e)
        {
            Title = $"Product Manager - {e.ProductCount} products, refreshed at {e.RefreshedAt:HH:mm:ss}";
        }
    }
}