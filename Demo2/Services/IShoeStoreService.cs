using System.Collections.Generic;
using Demo2.Models;

namespace Demo2.Services
{
    public interface IShoeStoreService
    {
        IList<User> Users { get; }
        IList<Product> Products { get; }
        IList<Order> Orders { get; }
        User Authenticate(string login);
        void SaveOrder(Order order);
        void DeleteOrder(Order order);
    }
}
