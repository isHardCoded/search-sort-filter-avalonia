using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Linq;
using searchSortFilterAvalonia.Models;
using System.Collections.Generic;
using System.Diagnostics;

namespace searchSortFilterAvalonia.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private List<Product> _allProducts;
        public ObservableCollection<Product> Products { get; } = new();

        [ObservableProperty]
        private string _selectedCategory;

        [ObservableProperty]
        private string _selectedSort;

        [ObservableProperty]
        private string _searchText;

        public List<string> Categories { get; } = new()
        {
            "All",
            "Electronics",
            "Furniture"
        };

        public List<string> SortOptions { get; } = new()
        {
            "Reset",
            "Name ↑",
            "Name ↓",
            "Price ↑",
            "Price ↓"
        };

        private void LoadProducts()
        {
            _allProducts = new List<Product>
            {
                new Product { Name = "Laptop", Category = "Electronics", Price = 999.99m },
                new Product { Name = "Smartphone", Category = "Electronics", Price = 499.99m },
                new Product { Name = "Table", Category = "Furniture", Price = 199.99m },
                new Product { Name = "Chair", Category = "Furniture", Price = 89.99m },
                new Product { Name = "Headphones", Category = "Electronics", Price = 199.99m },
                new Product { Name = "Sofa", Category = "Furniture", Price = 899.99m }
            };
        }

        public MainWindowViewModel()
        {
            LoadProducts();
            SelectedCategory = "All";
            SelectedSort = "Reset";
            ApplyFilters();
        }

        partial void OnSelectedCategoryChanged(string value)
        {
            ApplyFilters();
        }

        partial void OnSelectedSortChanged(string value)
        {
            ApplyFilters();
        }

        partial void OnSearchTextChanged(string value)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var query = _allProducts.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                query = query.Where(p => p.Name.ToLower().Contains(SearchText.ToLower()));
            }

            if (SelectedCategory != "All")
            {
                query = query.Where(p => p.Category == SelectedCategory);
            }

            query = SelectedSort switch
            {
                "Name ↑" => query.OrderBy(p => p.Name),
                "Name ↓" => query.OrderByDescending(p => p.Name),
                "Price ↑" => query.OrderBy(p => p.Price),
                "Price ↓" => query.OrderByDescending(p => p.Price),
                _ => query
            };

            Debug.WriteLine(query.ToString());

            Products.Clear();

            foreach (var item in query)
            {
                Products.Add(item);
            }
        }
    }
}
