using ProductCatalog;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;


namespace ProductCatalogWPF
{
    public partial class MainWindow : Window
    {
        private Product? _selectedProduct;
        private ObservableCollection<Product> _products;
        public double WarehouseTotal { get; }

        public MainWindow()
        {

            InitializeComponent();

            _products = new ObservableCollection<Product>
            {
                new Product { Name = "Prebuild PC", Price = 2499.99, Category = 'C', Quantity = 3 },
                new Parts { Name = "Motherboard", Price = 155.99, Category = 'P', Quantity = 5, Producer = "MSI" },
                new Service { Name = "Reapply Thermal Interface", Price = 20.0, Category = 'S', Quantity = 3, Producer = "ASUS" },
                new Accessory { Name = "Pink Catgirl-headphones for Tomasz", Price = 15.0, Category = 'A', Quantity = 10, Color = "#FFB7CE" }
            };

            WarehouseTotal = Warehouse.CalculateTotalWarehouseValue(_products);
            productsListBox.ItemsSource = _products;
        }

        private void ProductsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedProduct = productsListBox.SelectedItem as Product;
            productDetailsPanel.DataContext = _selectedProduct;
            LoadProductIntoEditor();
            selectedProductGroupBox.IsEnabled = _selectedProduct is not null;
            saveButton.IsEnabled = _selectedProduct is not null;
            producerTextBox.IsEnabled = _selectedProduct is Parts or Service;
            colorTextBox.IsEnabled = _selectedProduct is Accessory;
        }

        private void LoadProductIntoEditor()
        {
            if (_selectedProduct is null)
            {
                categoryComboBox.SelectedItem = null;
                feedbackLabel.Text = string.Empty;
                return;
            }

            categoryComboBox.SelectedValue = _selectedProduct.Category.ToString();
            feedbackLabel.Text = string.Empty;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProduct is null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                SetFeedback("Enter a name.", isError: true);
                return;
            }

            if (categoryComboBox.SelectedValue is not string category)
            {
                SetFeedback("Select a category.", isError: true);
                return;
            }

            if (!double.TryParse(priceTextBox.Text, out var price) || price < 0)
            {
                SetFeedback("Enter a valid, non-negative price.", isError: true);
                return;
            }

            if (!uint.TryParse(quantityTextBox.Text, out var quantity))
            {
                SetFeedback("Enter a valid, non-negative quantity.", isError: true);
                return;
            }

            try
            {
                _selectedProduct.Category = category[0];
                UpdateEditorBindingSource(nameTextBox);
                UpdateEditorBindingSource(priceTextBox);
                UpdateEditorBindingSource(quantityTextBox);

                if (_selectedProduct is Parts or Service)
                {
                    UpdateEditorBindingSource(producerTextBox);
                }
                else if (_selectedProduct is Accessory)
                {
                    UpdateEditorBindingSource(colorTextBox);
                }

                productsListBox.Items.Refresh();
                LoadProductIntoEditor();
                SetFeedback("Product saved successfully.", isError: false);
            }
            catch (ArgumentException ex)
            {
                SetFeedback(ex.Message, isError: true);
            }
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            string type = newTypeComboBox.SelectedItem as string;
            string name = newNameTextBox.Text.Trim();
            double price = double.TryParse(newPriceTextBox.Text, out var p) ? p : -1;
            uint quantity = uint.TryParse(newQuantityTextBox.Text, out var q) ? q : 0;

            var newProduct = new Product { Name = name, Price = price, Category = type[0], Quantity = quantity };
            _products.Add(newProduct);
            productsListBox.SelectedItem = newProduct;
        }

        private static void UpdateEditorBindingSource(TextBox textBox)
        {
            textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
        }

        private void SetFeedback(string message, bool isError)
        {
            feedbackLabel.Text = message;
            feedbackLabel.Foreground = isError ? Brushes.Firebrick : Brushes.ForestGreen;
        }
    }
}