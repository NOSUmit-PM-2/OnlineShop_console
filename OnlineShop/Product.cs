using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace OnlineShop
{
    public class Product
    {
        //static int article = 0;
        //public int Id { get; }
        Guid Id { get; }
        public decimal Price { get; }
        public string Name { get; }
        public string Description { get; }

        public Product(string name, decimal price, string description)
        {
            //Id = article++;
            Id = Guid.NewGuid();
            Price = price;
            Name = name;
            Description = description;
        }

        public override string ToString()
        {
            return $"{Name} ({Description} - {Price})";
        }
    }
    public class ProductNameComparer : IComparer<Product>
    {
        public int Compare(Product x, Product y)
        {
            return string.Compare(x.Name, y.Name);
        }
    }

    public class ProductPriceComparer: IComparer<Product>
    {
        public int Compare(Product x, Product y)
        {
           return x.Price.CompareTo(y.Price);
        }
    }

    public class ReverseProductComparer<T>: IComparer<T>
    {
        private IComparer<T> comparer;

        public ReverseProductComparer(IComparer<T> comparer)
        {
            this.comparer = comparer;
        }

        public int Compare(T x, T y)
        {
            return comparer.Compare(y, x);
        }
    }

}
