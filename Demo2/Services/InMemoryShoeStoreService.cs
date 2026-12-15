using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Demo2.Entity;
using Demo2.Models;

namespace Demo2.Services
{
    public class DatabaseShoeStoreService : IShoeStoreService
    {
        private readonly List<User> users;
        private readonly List<Product> products;
        private readonly List<Order> orders;

        public IList<User> Users { get { return users; } }
        public IList<Product> Products { get { return products; } }
        public IList<Order> Orders { get { return orders; } }

        public DatabaseShoeStoreService()
        {
            using (var db = new ChudoObuvEntities())
            {
                users = db.Users.Include(u => u.Roles).ToList().Select(MapUser).ToList();
                products = db.Products.Include(p => p.Subcategories.Categories).Include(p => p.ProductPositions).ToList().Select(MapProduct).ToList();
                orders = db.Orders.Include(o => o.Users).Include(o => o.OrderLines.Select(l => l.ProductPositions.Products)).ToList().Select(MapOrder).ToList();
            }
        }

        public User Authenticate(string login)
        {
            if (string.IsNullOrWhiteSpace(login)) return null;
            return users.FirstOrDefault(u => string.Equals(u.Login, login.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public void SaveOrder(Order order)
        {
            if (order == null) return;
            using (var db = new ChudoObuvEntities())
            {
                var user = db.Users.FirstOrDefault(u => u.Login == order.CustomerLogin);
                if (user == null) throw new InvalidOperationException("Клиент не найден в базе данных.");
                var entity = order.Id > 0 ? db.Orders.Include(o => o.OrderLines).FirstOrDefault(o => o.OrderID == order.Id) : null;
                if (entity == null)
                {
                    entity = new Orders { OrderDate = order.Date == default(DateTime) ? DateTime.Now : order.Date, UserID = user.UserID };
                    db.Orders.Add(entity);
                }
                else
                {
                    entity.OrderDate = order.Date;
                    db.OrderLines.RemoveRange(entity.OrderLines.ToList());
                }
                entity.UserID = user.UserID;
                entity.TotalAmount = order.Total;
                foreach (var item in order.Items)
                {
                    var position = db.ProductPositions.FirstOrDefault(p => p.ProductID == item.Product.Id && p.Size == item.Size.ToString());
                    if (position == null) throw new InvalidOperationException("Размер товара отсутствует в базе данных.");
                    entity.OrderLines.Add(new OrderLines { PositionID = position.PositionID, Quantity = item.Quantity, UnitPrice = item.UnitPrice });
                }
                db.SaveChanges();
                order.Id = entity.OrderID;
                if (!orders.Contains(order)) orders.Add(order);
            }
        }

        public void DeleteOrder(Order order)
        {
            if (order == null) return;
            using (var db = new ChudoObuvEntities())
            {
                var entity = db.Orders.Include(o => o.OrderLines).FirstOrDefault(o => o.OrderID == order.Id);
                if (entity != null)
                {
                    db.OrderLines.RemoveRange(entity.OrderLines.ToList());
                    db.Orders.Remove(entity);
                    db.SaveChanges();
                }
            }
            orders.Remove(order);
        }

        private static User MapUser(Users user)
        {
            return new User { Login = user.Login, LastName = user.LastName, FirstName = user.FirstName, Patronymic = user.Patronymic, Role = MapRole(user.Roles == null ? null : user.Roles.RoleName) };
        }

        private static Role MapRole(string role)
        {
            if (string.Equals(role, "Администратор", StringComparison.OrdinalIgnoreCase) || string.Equals(role, "Administrator", StringComparison.OrdinalIgnoreCase)) return Role.Administrator;
            if (string.Equals(role, "Менеджер", StringComparison.OrdinalIgnoreCase) || string.Equals(role, "Manager", StringComparison.OrdinalIgnoreCase)) return Role.Manager;
            return Role.User;
        }

        private static Product MapProduct(Products product)
        {
            var sizes = product.ProductPositions == null ? new List<int>() : product.ProductPositions.Select(p => ParseSize(p.Size)).Where(s => s > 0).ToList();
            return new Product
            {
                Id = product.ProductID,
                Category = product.Subcategories == null || product.Subcategories.Categories == null ? string.Empty : product.Subcategories.Categories.CategoryName,
                Subcategory = product.Subcategories == null ? string.Empty : product.Subcategories.SubcategoryName,
                Manufacturer = product.Manufacturer,
                Name = product.ProductName,
                Composition = product.Composition,
                Description = product.Description,
                Sizes = sizes,
                SelectedSize = sizes.FirstOrDefault(),
                Quantity = product.ProductPositions == null ? 0 : product.ProductPositions.Sum(p => p.QuantityInStock),
                Price = product.Price
            };
        }

        private static Order MapOrder(Orders order)
        {
            var result = new Order { Id = order.OrderID, Date = order.OrderDate, CustomerLogin = order.Users == null ? string.Empty : order.Users.Login, CustomerFullName = order.Users == null ? string.Empty : order.Users.LastName + " " + order.Users.FirstName + " " + order.Users.Patronymic };
            if (order.OrderLines != null)
            {
                foreach (var line in order.OrderLines)
                {
                    var product = line.ProductPositions == null ? null : line.ProductPositions.Products;
                    if (product == null) continue;
                    result.Items.Add(new OrderItem { Product = MapProduct(product), Size = ParseSize(line.ProductPositions.Size), Quantity = line.Quantity });
                }
            }
            result.RefreshTotal();
            return result;
        }

        private static int ParseSize(string value)
        {
            int size;
            return int.TryParse(value, out size) ? size : 0;
        }
    }
}
