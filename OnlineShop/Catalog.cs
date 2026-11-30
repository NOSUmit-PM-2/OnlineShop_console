using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop
{
    public class CatalogEnumerator : IEnumerator
    {
        List<Product> listProducts;

        public CatalogEnumerator(List<Product> listProducts)
        {
            this.listProducts = listProducts;
        }
        public object Current
        {
            get { return listProducts[CurIndex]; }
        }
        int CurIndex = -1;

        public bool MoveNext()
        {
            CurIndex++;

            if (CurIndex >= listProducts.Count)
            {
                return false;
            }

            return true;
        }

        public void Reset()
        {
            CurIndex = 0;
        }
    }
    public class Catalog:IEnumerable
    {
        List<Product> listProducts = new List<Product>();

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
        public List<Product> ToList()
        {
            return new List<Product>(listProducts);
        }
        public int Count() 
        {  return listProducts.Count; }
        public void RemoveAt(int index)
        { listProducts.RemoveAt(index); }

        public IEnumerator GetEnumerator()
        {
            return new CatalogEnumerator(listProducts);
        }

        public void NameSort()
        {
            listProducts.Sort();
        }

        public void NameSortReverse()
        {
            listProducts.Reverse();
        }

        public void PriceSort()
        {
            listProducts.Sort(ComparePrices);
        }

        public void PriceSortReverse()
        { 
            listProducts.Reverse(); 
        }

        private int ComparePrices(Product first, Product second)
        {
            if (first.Price > second.Price)
                return 1;
            if (first.Price < second.Price)
                return -1;
            return 0;
        }
    }
}
