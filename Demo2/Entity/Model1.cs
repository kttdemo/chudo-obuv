using System;
using System.Collections.Generic;

namespace Demo2.Entity
{
    public partial class Categories
    {
        public Categories() { Subcategories = new HashSet<Subcategories>(); }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public virtual ICollection<Subcategories> Subcategories { get; set; }
    }

    public partial class Subcategories
    {
        public Subcategories() { Products = new HashSet<Products>(); }
        public int SubcategoryID { get; set; }
        public string SubcategoryName { get; set; }
        public int CategoryID { get; set; }
        public virtual Categories Categories { get; set; }
        public virtual ICollection<Products> Products { get; set; }
    }

    public partial class Products
    {
        public Products() { ProductPositions = new HashSet<ProductPositions>(); }
        public int ProductID { get; set; }
        public int SubcategoryID { get; set; }
        public string Manufacturer { get; set; }
        public string ProductName { get; set; }
        public byte[] Image { get; set; }
        public string Composition { get; set; }
        public string Description { get; set; }
        public string SizeRange { get; set; }
        public decimal Price { get; set; }
        public virtual ICollection<ProductPositions> ProductPositions { get; set; }
        public virtual Subcategories Subcategories { get; set; }
    }

    public partial class ProductPositions
    {
        public ProductPositions() { OrderLines = new HashSet<OrderLines>(); }
        public int PositionID { get; set; }
        public int ProductID { get; set; }
        public string Model { get; set; }
        public string Size { get; set; }
        public int QuantityInStock { get; set; }
        public virtual ICollection<OrderLines> OrderLines { get; set; }
        public virtual Products Products { get; set; }
    }

    public partial class Roles
    {
        public Roles() { Users = new HashSet<Users>(); }
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public virtual ICollection<Users> Users { get; set; }
    }

    public partial class Users
    {
        public Users() { Orders = new HashSet<Orders>(); }
        public int UserID { get; set; }
        public string Login { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }
        public int RoleID { get; set; }
        public virtual ICollection<Orders> Orders { get; set; }
        public virtual Roles Roles { get; set; }
    }

    public partial class Orders
    {
        public Orders() { OrderLines = new HashSet<OrderLines>(); }
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public int UserID { get; set; }
        public decimal TotalAmount { get; set; }
        public virtual ICollection<OrderLines> OrderLines { get; set; }
        public virtual Users Users { get; set; }
    }

    public partial class OrderLines
    {
        public int OrderLineID { get; set; }
        public int OrderID { get; set; }
        public int PositionID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public virtual Orders Orders { get; set; }
        public virtual ProductPositions ProductPositions { get; set; }
    }
}
