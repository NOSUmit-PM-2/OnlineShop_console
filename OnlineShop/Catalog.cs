using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop
{
    public class Catalog:IEnumerable, IEnumerator
    {
        List<Product> listProducts = new List<Product>();

        int ind = -1;

        public Product this[int index]
        {
            //get 
            //{
            //    index--;
            //    if (index >= 0 && index < listProducts.Count)
            //        return listProducts[index]; 
            //    return null;
            //}

            get
            {
                if (index >= 0 && index < listProducts.Count)
                    return listProducts[index]; 
                //index--;
                throw new IndexOutOfRangeException();    
            }

            //set { ... }
        }

        public object Current => listProducts[ind];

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
            Reset();
            return this;
        }

        public bool MoveNext()
        {
            ind++;

            if(ind >= listProducts.Count)
                return false;
            return true;
        }

        public void Reset()
        {
            ind = -1;
        }

        public void SortByName(bool isSortedByName)
        {
            if (!isSortedByName)
                listProducts.Sort();
            else
                listProducts.Reverse();
        }

        public void SortByPrice(bool isSortedByPrice)
        {
            if (!isSortedByPrice)
            {
                listProducts.Sort((item1, item2) => item1.Price.CompareTo(item2.Price));
            }
            else
                listProducts.Reverse();
        }
    }
}
