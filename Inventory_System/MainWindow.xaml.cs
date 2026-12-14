using System.Windows;
using Inventory_System.Helpers;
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
                return MessageBox.Show(message, LocalizedStrings.Instance["ConfirmTitle"], MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            };
            DataContext = viewModel;
            viewModel.ProductsRefreshed += ViewModel_ProductsRefreshed;
            viewModel.ProductsRefreshed += (sender, e) =>
            {
                Logger.Info($"Loaded {e.ProductCount} products from the database");

            };
        }

        private void ViewModel_ProductsRefreshed(object? sender, ProductsRefreshedEventArgs e)
        {
            Title = string.Format(LocalizedStrings.Instance["TitleWithRefresh"], e.ProductCount, e.RefreshedAt);
        }
    }
}