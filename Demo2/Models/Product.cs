using System.Collections.Generic;
using System.Linq;

namespace Demo2.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Category { get; set; }
        public string Subcategory { get; set; }
        public string Manufacturer { get; set; }
        public string Name { get; set; }
        public string ImagePath { get; set; }
        public string Composition { get; set; }
        public string Description { get; set; }
        public List<int> Sizes { get; set; }
        public int SelectedSize { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public string AvailableSizes
        {
            get { return Sizes == null ? string.Empty : string.Join(", ", Sizes.OrderBy(s => s)); }
        }
    }
}
