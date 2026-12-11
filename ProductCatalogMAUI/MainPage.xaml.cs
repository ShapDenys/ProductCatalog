using Microsoft.Maui.Controls;
using ProductCatalog;
using System.Collections.ObjectModel;

namespace ProductCatalogMAUI
{
    public partial class MainPage : ContentPage
    {
        private bool _isLoaded = false;
        private readonly List<Product> allProducts = new();

        public ObservableCollection<Product> VisibleProducts { get; set; } = new();
        public ObservableCollection<Product> Products => VisibleProducts;

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;

            ProductSearchBar.Text = Preferences.Default.Get("LastSearch", string.Empty);

            if (ProductCategoryPicker is not null && ProductCategoryPicker.Items.Count > 0)
            {
                ProductCategoryPicker.SelectedIndex = 0;
            }

        }

        /// <summary>
        /// Loads and refreshes the product catalog when the page appears.
        /// </summary>
        /// <remarks>Stored products are loaded only when the page has not already been loaded.</remarks>
        protected async override void OnAppearing()
        {
            base.OnAppearing();
            if(!_isLoaded)
            {
                allProducts.Clear();
                allProducts.AddRange(await FileStorage.LoadAsync());
                _isLoaded = true;
            }

            RefreshView();
        }

        private void RefreshView()
        {
            VisibleProducts.Clear();

            string criteria = ProductSearchBar?.Text ?? string.Empty;
            IEnumerable<Product> foundProducts = ProductSearch.Search(allProducts, criteria);
            foreach (var p in foundProducts)
            {
                VisibleProducts.Add(p);
            }

            ProductsCollectionView.ItemsSource = null;
            ProductsCollectionView.ItemsSource = VisibleProducts;

            if (ItemsCounterLabel is not null)
            {
                ItemsCounterLabel.Text = $"Matching products: {VisibleProducts.Count}";
            }

        }

        private void OnSearchBarTextChanged(object? sender, TextChangedEventArgs e)
        {
            Preferences.Default.Set("LastSearch", ProductSearchBar?.Text ?? string.Empty);
            RefreshView();
        }

        private async void OnClickAddProduct(object? sender, EventArgs e)
        {
            string newProductName = ProductNameEntry?.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(newProductName))
            {
                ShowError("Product name cannot be empty.");
                return;
            }

            if (!double.TryParse(ProductPriceEntry?.Text, out double newProductPrice) || newProductPrice < 0)
            {
                ShowError("Please enter a valid non-negative price.");
                return;
            }

            if (ProductCategoryPicker?.SelectedItem is null ||
                !char.TryParse(ProductCategoryPicker.SelectedItem.ToString(), out char newProductCategory))
            {
                ShowError("Please select a valid category.");
                return;
            }

            if (!uint.TryParse(ProductQuantityEntry?.Text, out uint newProductQuantity))
            {
                ShowError("Please enter a valid quantity (positive integer).");
                return;
            }

            HideError();

            var newProduct = new Product
            {
                Name = newProductName,
                Price = newProductPrice,
                Category = newProductCategory,
                Quantity = newProductQuantity
            };

            allProducts.Add(newProduct);
            await FileStorage.SaveAsync(allProducts);

            if (ProductNameEntry is not null) ProductNameEntry.Text = string.Empty;
            if (ProductPriceEntry is not null) ProductPriceEntry.Text = string.Empty;
            if (ProductQuantityEntry is not null) ProductQuantityEntry.Text = string.Empty;

            RefreshView();
        }

        private async void OnClickRemoveProduct(object? sender, EventArgs e)
        {
            if (ProductsCollectionView?.SelectedItem is Product selectedProduct)
            {
                bool confirmed = await DisplayAlertAsync(
                    "Remove product",
                    $"Are you sure you want to remove '{selectedProduct.Name}'?",
                    "Remove",
                    "Cancel");

                if (!confirmed)
                {
                    return;
                }

                allProducts.Remove(selectedProduct);
                ProductsCollectionView.SelectedItem = null;
                HideError();
                await FileStorage.SaveAsync(allProducts);
                RefreshView();
            }
            else
            {
                ShowError("Please select a product from the list to remove.");
            }
        }

        private void ShowError(string message)
        {
            if (ErrorMessageLabel is not null)
            {
                ErrorMessageLabel.Text = message;
                ErrorMessageLabel.IsVisible = true;
            }
        }

        private void HideError()
        {
            if (ErrorMessageLabel is not null)
            {
                ErrorMessageLabel.IsVisible = false;
            }
        }

        private async void OnClickDetails(object sender, EventArgs e)
        {
            if (ProductsCollectionView?.SelectedItem is Product selectedProduct)
            {
                await Shell.Current.GoToAsync(nameof(DetailsPage), new Dictionary<string, object>
                {
                    ["product"] = selectedProduct,
                    ["products"] = allProducts
                });
            }
        }
    }
}