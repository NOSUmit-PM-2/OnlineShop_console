using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop
{
    public class Catalog : IEnumerable<Product>, IComparable<Catalog>
    {
        List<Product> listProducts = new List<Product>();

        private bool sortNameDownToUp = true;
        private bool sortPriceDownToUp = true;

        public Product this[int index]
        {
            get
            {
                index--;
                if (index >= 0 && index < listProducts.Count)
                    return listProducts[index]; 
                throw new IndexOutOfRangeException();    
            }
        }

        public void Add(Product product)
        { 
            listProducts.Add(product);
        }

        public Product[] getAll()
        {
            return listProducts.ToArray();
        }

        public IEnumerator<Product> GetEnumerator()
        {
            return listProducts.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public int CompareTo(Catalog other)
        {
            if (other == null) return 1;
            return this.listProducts.Count.CompareTo(other.listProducts.Count);
        }

        public void SortByName()
        {
            if (sortNameDownToUp)
            {
                listProducts.Sort();
            }
            else
            {
                listProducts.Sort((p1, p2) => p2.CompareTo(p1));
            }
            sortNameDownToUp = !sortNameDownToUp;
        }

        public void SortByPrice()
        {
            if (sortPriceDownToUp)
            {
                listProducts.Sort((p1, p2) => p1.Price.CompareTo(p2.Price)); 
            }
            else
            {
                listProducts.Sort((p1, p2) => p2.Price.CompareTo(p1.Price)); 
            }

            sortPriceDownToUp = !sortPriceDownToUp;
        }

    }
}
