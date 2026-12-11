using ProductCatalog;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;


namespace ProductCatalogWPF
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private Product? _selectedProduct;
        private ObservableCollection<Product> _products;
        public int ProductCount => _products.Count;
        public double WarehouseTotal => Warehouse.CalculateTotalWarehouseValue(_products);

        public event PropertyChangedEventHandler? PropertyChanged;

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

            ApplyCategoryFilter();
        }

        private void CategoryFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_products is not null)
            {
                ApplyCategoryFilter();
            }
        }

        private void ApplyCategoryFilter()
        {
            string? category = categoryFilterComboBox.SelectedItem is ComboBoxItem item
                ? item.Content?.ToString()
                : null;
            Product? selectedProduct = productsListBox.SelectedItem as Product;
            List<Product> filteredProducts = CategoryFilter.ByCategory(_products, category);

            productsListBox.ItemsSource = filteredProducts;
            if (selectedProduct is not null && filteredProducts.Contains(selectedProduct))
            {
                productsListBox.SelectedItem = selectedProduct;
            }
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

        /// <summary>
        /// Loads the selected product's category into the editor and clears feedback.
        /// </summary>
        /// <remarks>Clears the category selection and feedback when no product is selected.</remarks>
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
                SetFeedback(feedbackLabel, "Enter a name.", isError: true);
                return;
            }

            if (categoryComboBox.SelectedValue is not string category)
            {
                SetFeedback(feedbackLabel, "Select a category.", isError: true);
                return;
            }

            if (!double.TryParse(priceTextBox.Text, out var price) || price < 0)
            {
                SetFeedback(feedbackLabel, "Enter a valid, non-negative price.", isError: true);
                return;
            }

            if (!uint.TryParse(quantityTextBox.Text, out var quantity))
            {
                SetFeedback(feedbackLabel, "Enter a valid, non-negative quantity.", isError: true);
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

                ApplyCategoryFilter();
                LoadProductIntoEditor();
                RefreshSummary();
                SetFeedback(feedbackLabel, "Product saved successfully.", isError: false);
            }
            catch (ArgumentException ex)
            {
                SetFeedback(feedbackLabel, ex.Message, isError: true);
            }
        }

        private void NewTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ClearNewProductInputs();

            if (newTypeComboBox.SelectedItem is not ComboBoxItem selectedItem ||
                selectedItem.Content is not string selectedType)
            {
                SetNewProductInputsEnabled(commonEnabled: false, producerEnabled: false, colorEnabled: false);
                return;
            }

            bool isProducerType = selectedType is "Part" or "Service"; 
            bool isAccessory = selectedType == "Accessory";
            SetNewProductInputsEnabled(
                commonEnabled: true,
                producerEnabled: isProducerType,
                colorEnabled: isAccessory);
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (newTypeComboBox.SelectedItem is not ComboBoxItem typeItem ||
                typeItem.Content is not string type)
            {
                SetFeedback(newFeedbackLabel, "Select a product type.", isError: true);
                return;
            }

            string name = newNameTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                SetFeedback(newFeedbackLabel, "Enter a name.", isError: true);
                return;
            }

            if (!double.TryParse(newPriceTextBox.Text, out var price) || price < 0)
            {
                SetFeedback(newFeedbackLabel, "Enter a valid, non-negative price.", isError: true);
                return;
            }

            if (newCategoryComboBox.SelectedValue is not string category || category.Length == 0)
            {
                SetFeedback(newFeedbackLabel, "Select a category.", isError: true);
                return;
            }

            if (!uint.TryParse(newQuantityTextBox.Text, out var quantity))
            {
                SetFeedback(newFeedbackLabel, "Enter a valid, non-negative quantity.", isError: true);
                return;
            }

            try
            {
                Product newProduct = type switch
                {
                    "Product" => new Product
                    {
                        Name = name,
                        Price = price,
                        Category = category[0],
                        Quantity = quantity
                    },
                    "Part" => new Parts
                    {
                        Name = name,
                        Price = price,
                        Category = category[0],
                        Quantity = quantity,
                        Producer = newProducerTextBox.Text.Trim()
                    },
                    "Service" => new Service
                    {
                        Name = name,
                        Price = price,
                        Category = category[0],
                        Quantity = quantity,
                        Producer = newProducerTextBox.Text.Trim()
                    },
                    "Accessory" => new Accessory
                    {
                        Name = name,
                        Price = price,
                        Category = category[0],
                        Quantity = quantity,
                        Color = newColorTextBox.Text.Trim()
                    },
                    _ => throw new ArgumentException($"Unsupported product type: {type}")
                };

                _products.Add(newProduct);
                ApplyCategoryFilter();
                RefreshSummary();
                ClearNewProductInputs();
                SetFeedback(newFeedbackLabel, "Product added successfully.", isError: false);
            }
            catch (ArgumentException ex)
            {
                SetFeedback(newFeedbackLabel, ex.Message, isError: true);
            }
        }

        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button { DataContext: Product product })
            {
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete \"{product.Name}\"?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            if (_selectedProduct == product)
            {
                productsListBox.SelectedItem = null;
            }

            _products.Remove(product);
            ApplyCategoryFilter();
            RefreshSummary();
        }

        private void ClearNewProductInputs()
        {
            newNameTextBox.Clear();
            newPriceTextBox.Clear();
            newCategoryComboBox.SelectedIndex = -1; // Clear the selection of the ComboBox
            newQuantityTextBox.Clear();
            newProducerTextBox.Clear();
            newColorTextBox.Clear();
            newFeedbackLabel.Text = string.Empty;
        }

        /// <summary>
        /// Sets the enabled state of the new product input controls.
        /// </summary>
        /// <param name="commonEnabled">Whether the common product input controls and the add button are enabled.</param>
        /// <param name="producerEnabled">Whether the producer input is enabled.</param>
        /// <param name="colorEnabled">Whether the color input is enabled.</param>

        private void SetNewProductInputsEnabled(bool commonEnabled, bool producerEnabled, bool colorEnabled)
        {
            newNameTextBox.IsEnabled = commonEnabled;
            newPriceTextBox.IsEnabled = commonEnabled;
            newCategoryComboBox.IsEnabled = commonEnabled;
            newQuantityTextBox.IsEnabled = commonEnabled;
            newProducerTextBox.IsEnabled = producerEnabled;
            newColorTextBox.IsEnabled = colorEnabled;
            newAddButton.IsEnabled = commonEnabled;
        }

        /// <summary>
        /// Updates the binding source from the text box's current text value.
        /// Pushes the current values into the selected product
        /// </summary>
        /// <param name="textBox">The text box whose binding source is updated.</param>

        private static void UpdateEditorBindingSource(TextBox textBox)
        {
            textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
        }

        private static void SetFeedback(TextBlock label, string message, bool isError)
        {
            label.Text = message;
            label.Foreground = isError ? Brushes.Firebrick : Brushes.ForestGreen;
        }

        /// <summary>
        /// Raises the property changed notification for the specified property.
        /// </summary>
        /// <param name="propertyName">The name of the property that changed.</param>

        private void RefreshSummary()
        {
            OnPropertyChanged(nameof(ProductCount));
            OnPropertyChanged(nameof(WarehouseTotal));
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}