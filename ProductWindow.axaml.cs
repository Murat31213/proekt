using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using mur.Context;
using mur.Models;
using mur.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace mur
{
    public partial class ProductsWindow : Window
    {
        private readonly User _currentUser;
        private List<ProductViewModel> _allProducts;
        private ObservableCollection<ProductViewModel> _displayedProducts;

        private string _searchText = "";
        private string _sortMode = "None";

        public ProductsWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            UserInfoTextBlock.Text = _currentUser?.Fullname ?? "Гость";

            _displayedProducts = new ObservableCollection<ProductViewModel>();
            ProductsListBox.ItemsSource = _displayedProducts;

            LoadProducts();
        }

        private async void LoadProducts()
        {
            using var context = new SozarukovContext();
            var products = await context.Products
                .Include(p => p.Category)
                .Include(p => p.Manufacturer)
                .Include(p => p.Supplier)
                .ToListAsync();

            _allProducts = products.Select(p => new ProductViewModel
            {
                ProductId = p.Productid,
                Article = p.Article,
                ProductName = p.Productname,
                CategoryName = p.Category?.Categoryname ?? "",
                Description = p.Description ?? "",
                ManufacturerName = p.Manufacturer?.Manufacturername ?? "",
                SupplierName = p.Supplier?.Suppliername ?? "",
                Price = p.Price,
                Unit = p.Unit,
                StockQuantity = p.Stockquantity ?? 0,
                Discount = p.Discount
            }).ToList();

            ApplyFiltersAndSort();
        }

        private void ApplyFiltersAndSort()
        {
            var query = _allProducts.AsQueryable();

            // Поиск по всем текстовым полям
            if (!string.IsNullOrWhiteSpace(_searchText))
            {
                query = query.Where(p =>
                    p.ProductName.Contains(_searchText, StringComparison.OrdinalIgnoreCase) ||
                    (p.Description != null && p.Description.Contains(_searchText, StringComparison.OrdinalIgnoreCase)) ||
                    p.CategoryName.Contains(_searchText, StringComparison.OrdinalIgnoreCase) ||
                    p.ManufacturerName.Contains(_searchText, StringComparison.OrdinalIgnoreCase) ||
                    p.SupplierName.Contains(_searchText, StringComparison.OrdinalIgnoreCase) ||
                    p.Article.Contains(_searchText, StringComparison.OrdinalIgnoreCase)
                );
            }

            // Сортировка по количеству
            query = _sortMode switch
            {
                "Asc" => query.OrderBy(p => p.StockQuantity),
                "Desc" => query.OrderByDescending(p => p.StockQuantity),
                _ => query
            };

            // Обновляем отображаемую коллекцию
            _displayedProducts.Clear();
            foreach (var item in query)
                _displayedProducts.Add(item);

            // Применяем классы подсветки после обновления
            foreach (var item in ProductsListBox.Items)
            {
                var container = ProductsListBox.ContainerFromItem(item) as ListBoxItem;
                if (container != null && item is ProductViewModel vm)
                {
                    container.Classes.Clear();
                    if (vm.IsHighDiscount)
                        container.Classes.Add("highDiscount");
                    else if (vm.IsOutOfStock)
                        container.Classes.Add("outOfStock");
                }
            }
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            _searchText = SearchBox.Text;
            ApplyFiltersAndSort();
        }

        private void OnSortChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SortCombo.SelectedItem is ComboBoxItem selected && selected.Tag is string tag)
                _sortMode = tag;
            else
                _sortMode = "None";
            ApplyFiltersAndSort();
        }

        private void OnLogoutClick(object sender, RoutedEventArgs e)
        {
            var loginWindow = new MainWindow();
            loginWindow.Show();
            Close();
        }
    }
}