using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;
using Demo2.Models;
using Demo2.Services;

namespace Demo2.ViewModels
{
    public class CatalogViewModel : ObservableObject
    {
        private string searchText;
        private string selectedCategory = "Все категории";
        private string selectedSort = "По названию";
        private Order currentOrder;
        public ObservableCollection<Product> Products { get; private set; }
        public ICollectionView FilteredProducts { get; private set; }
        public ObservableCollection<string> Categories { get; private set; }
        public ObservableCollection<string> SortOptions { get; private set; }
        public string SearchText { get { return searchText; } set { searchText = value; OnPropertyChanged(); Refresh(); } }
        public string SelectedCategory { get { return selectedCategory; } set { selectedCategory = value; OnPropertyChanged(); Refresh(); } }
        public string SelectedSort { get { return selectedSort; } set { selectedSort = value; OnPropertyChanged(); Refresh(); } }
        public bool IsGuest { get { return AppServices.Session.IsGuest; } }
        public bool CanOrder { get { return !IsGuest; } }
        public Order CurrentOrder
        {
            get { return currentOrder; }
            private set
            {
                currentOrder = value;
                OnPropertyChanged();
                if (SubmitOrderCommand != null) SubmitOrderCommand.RaiseCanExecuteChanged();
                if (RemoveFromOrderCommand != null) RemoveFromOrderCommand.RaiseCanExecuteChanged();
            }
        }
        public RelayCommand AddToOrderCommand { get; private set; }
        public RelayCommand RemoveFromOrderCommand { get; private set; }
        public RelayCommand OpenOrdersCommand { get; private set; }
        public RelayCommand SubmitOrderCommand { get; private set; }
        public Action OpenOrders { get; set; }

        public CatalogViewModel()
        {
            Products = new ObservableCollection<Product>(AppServices.Store.Products);
            Categories = new ObservableCollection<string>(new[] { "Все категории" }.Concat(Products.Select(p => p.Category).Distinct()));
            SortOptions = new ObservableCollection<string>(new[] { "По названию", "По цене ↑", "По цене ↓" });
            FilteredProducts = CollectionViewSource.GetDefaultView(Products);
            AddToOrderCommand = new RelayCommand(AddToOrder, p => CanOrder && p is Product);
            RemoveFromOrderCommand = new RelayCommand(RemoveFromOrder, p => CurrentOrder != null && p is OrderItem);
            OpenOrdersCommand = new RelayCommand(p => { if (OpenOrders != null) OpenOrders(); }, p => !IsGuest);
            SubmitOrderCommand = new RelayCommand(SubmitOrder, p => CurrentOrder != null && CurrentOrder.Items.Count > 0);
            Refresh();
        }

        private void Refresh()
        {
            if (FilteredProducts == null) return;
            FilteredProducts.Filter = p =>
            {
                var product = p as Product;
                var text = SearchText ?? string.Empty;
                return (string.IsNullOrWhiteSpace(text) || product.Name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 || product.Description.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
                    && (IsGuest || SelectedCategory == "Все категории" || product.Category == SelectedCategory);
            };
            using (FilteredProducts.DeferRefresh())
            {
                FilteredProducts.SortDescriptions.Clear();
                if (SelectedSort == "По цене ↑") FilteredProducts.SortDescriptions.Add(new SortDescription("Price", ListSortDirection.Ascending));
                else if (SelectedSort == "По цене ↓") FilteredProducts.SortDescriptions.Add(new SortDescription("Price", ListSortDirection.Descending));
                else FilteredProducts.SortDescriptions.Add(new SortDescription("Name", ListSortDirection.Ascending));
            }
        }

        private void AddToOrder(object parameter)
        {
            var product = parameter as Product;
            if (product == null || product.Quantity <= 0) return;
            var selectedSize = product.SelectedSize;
            if (selectedSize <= 0 || product.Sizes == null || !product.Sizes.Contains(selectedSize)) return;
            if (CurrentOrder == null) CurrentOrder = new Order { Date = DateTime.Now, CustomerLogin = AppServices.Session.CurrentUser.Login, CustomerFullName = AppServices.Session.CurrentUser.FullName };
            var item = CurrentOrder.Items.FirstOrDefault(i => i.Product.Id == product.Id && i.Size == selectedSize);
            if (item == null) CurrentOrder.Items.Add(new OrderItem { Product = product, Size = selectedSize, Quantity = 1 });
            else if (item.Quantity < product.Quantity) item.Quantity++;
            CurrentOrder.RefreshTotal();
            SubmitOrderCommand.RaiseCanExecuteChanged();
        }

        private void SubmitOrder(object parameter)
        {
            if (CurrentOrder == null || CurrentOrder.Items.Count == 0) return;
            CurrentOrder.Id = AppServices.Store.Orders.Count + 1;
            AppServices.Store.SaveOrder(CurrentOrder);
            CurrentOrder = null;
        }

        private void RemoveFromOrder(object parameter)
        {
            var item = parameter as OrderItem;
            if (item == null || CurrentOrder == null) return;
            CurrentOrder.Items.Remove(item);
            CurrentOrder.RefreshTotal();
            SubmitOrderCommand.RaiseCanExecuteChanged();
            RemoveFromOrderCommand.RaiseCanExecuteChanged();
        }
    }
}
