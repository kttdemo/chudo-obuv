using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Demo2.Services;
using Demo2.ViewModels;

namespace Demo2
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ShowLogin();
        }

        private void ShowLogin()
        {
            var login = new LoginViewModel();
            login.LoggedIn = p => ShowCatalog();
            DataContext = login;
        }

        private void ShowCatalog()
        {
            var catalog = new CatalogViewModel();
            catalog.OpenOrders = ShowOrders;
            DataContext = catalog;
        }

        private void ShowOrders()
        {
            var orders = new OrdersViewModel();
            orders.Back = ShowCatalog;
            DataContext = orders;
        }
    }
}
