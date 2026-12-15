using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Demo2.Models
{
    public class OrderItem : INotifyPropertyChanged
    {
        private int quantity;

        public Product Product { get; set; }
        public int Size { get; set; }
        public decimal UnitPrice { get { return Product == null ? 0m : Product.Price; } }
        public int Quantity
        {
            get { return quantity; }
            set
            {
                var newValue = value < 1 ? 1 : value;
                if (quantity == newValue) return;
                quantity = newValue;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Total));
            }
        }
        public decimal Total { get { return UnitPrice * Quantity; } }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            var handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(name));
        }
    }

    public class Order : INotifyPropertyChanged
    {
        private DateTime date;
        private string customerFullName;

        public int Id { get; set; }
        public DateTime Date { get { return date; } set { date = value; OnPropertyChanged(); } }
        public string CustomerLogin { get; set; }
        public string CustomerFullName { get { return customerFullName; } set { customerFullName = value; OnPropertyChanged(); } }
        public ObservableCollection<OrderItem> Items { get; private set; }
        public decimal Total { get { return Items.Sum(i => i.Total); } }

        public Order()
        {
            Items = new ObservableCollection<OrderItem>();
            Items.CollectionChanged += (s, e) => OnPropertyChanged(nameof(Total));
        }

        public void RefreshTotal()
        {
            OnPropertyChanged(nameof(Total));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            var handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(name));
        }
    }
}
