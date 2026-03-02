using System.Text;
using System.Windows;
using POSSystem.Application.Services;
using POSSystem.Domain.Entities;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media; 
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace POSSystem.UI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ProductService _productService = new ProductService();

        public MainWindow()
        {
            InitializeComponent();

            var product = new Product
            {
                Id = 1,
                Name = "Pen",
                Price = 100,
                StockQuantity = 50
            };

            _productService.AddProduct(product);

            var allProducts = _productService.GetAllProducts();

            MessageBox.Show("Product Count: " + allProducts.Count);

        }
    }
}