using System;
using System.Collections.ObjectModel;
using System.Linq;
using Demo2.Models;
using Demo2.Services;

namespace Demo2.ViewModels
{
    public class OrdersViewModel : ObservableObject
    {
        private Order selectedOrder;
        public ObservableCollection<Order> Orders { get; private set; }
        public Order SelectedOrder
        {
            get { return selectedOrder; }
            set
            {
                selectedOrder = value;
                OnPropertyChanged();
                if (SaveCommand != null) SaveCommand.RaiseCanExecuteChanged();
                if (DeleteCommand != null) DeleteCommand.RaiseCanExecuteChanged();
            }
        }
        public bool CanEdit { get { return AppServices.Session.CanEditAnyOrder || IsOwnOrder(SelectedOrder); } }
        public RelayCommand SaveCommand { get; private set; }
        public RelayCommand DeleteCommand { get; private set; }
        public RelayCommand RemoveItemCommand { get; private set; }
        public RelayCommand AddCommand { get; private set; }
        public RelayCommand BackToCatalogCommand { get; private set; }
        public Action Back { get; set; }

        public OrdersViewModel()
        {
            var source = AppServices.Session.CanManageOrders ? AppServices.Store.Orders : AppServices.Store.Orders.Where(o => o.CustomerLogin == AppServices.Session.CurrentUser.Login).ToList();
            Orders = new ObservableCollection<Order>(source);
            SaveCommand = new RelayCommand(p => { if (SelectedOrder != null) AppServices.Store.SaveOrder(SelectedOrder); }, p => CanEdit && SelectedOrder != null);
            DeleteCommand = new RelayCommand(p => DeleteSelected(), p => (AppServices.Session.CanManageOrders || IsOwnOrder(SelectedOrder)) && SelectedOrder != null);
            RemoveItemCommand = new RelayCommand(p => RemoveItem(p as OrderItem), p => CanEdit && p is OrderItem && SelectedOrder != null && SelectedOrder.Items.Contains(p as OrderItem));
            AddCommand = new RelayCommand(p => AddOrder(), p => AppServices.Session.CanManageOrders);
            BackToCatalogCommand = new RelayCommand(p => { if (Back != null) Back(); });
        }

        private void AddOrder()
        {
            var user = AppServices.Session.CurrentUser;
            var order = new Order { Id = Orders.Count + 1, Date = DateTime.Now, CustomerLogin = user.Login, CustomerFullName = user.FullName };
            Orders.Add(order);
            SelectedOrder = order;
            AppServices.Store.SaveOrder(order);
        }

        private void DeleteSelected()
        {
            if (SelectedOrder == null) return;
            AppServices.Store.DeleteOrder(SelectedOrder);
            Orders.Remove(SelectedOrder);
            SelectedOrder = null;
        }

        private void RemoveItem(OrderItem item)
        {
            if (item == null || SelectedOrder == null) return;
            SelectedOrder.Items.Remove(item);
            SelectedOrder.RefreshTotal();
            SaveCommand.RaiseCanExecuteChanged();
            RemoveItemCommand.RaiseCanExecuteChanged();
        }

        private bool IsOwnOrder(Order order)
        {
            return order != null && AppServices.Session.CurrentUser != null && order.CustomerLogin == AppServices.Session.CurrentUser.Login;
        }
    }
}
