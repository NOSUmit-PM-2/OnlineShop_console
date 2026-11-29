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
        int CurIndex = -1;

        public CatalogEnumerator(List<Product> listProducts)
        {
            this.listProducts = listProducts;
        }

        public object Current
        {
            get { return listProducts[CurIndex]; }
        }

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
            CurIndex = -1; 
        }
    }


    public class Catalog: IEnumerable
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

        public IEnumerator GetEnumerator()
        {
            return new CatalogEnumerator(listProducts);
        }

        public void SortByName(bool ascending)
        {
            listProducts.Sort();
            if(!ascending)
            {
                listProducts.Reverse();
            }
        }

        public void SortByPrice(bool  ascending)
        {
            listProducts.Sort(CompareProductsByPrice);
            if (!ascending)
            {
                listProducts.Reverse();
            }
        }

        private int CompareProductsByPrice(Product first, Product second)
        {
            if (first.Price > second.Price)
                return 1;
            if(first.Price < second.Price)
                return -1;
            return 0;
        }
    }
}
