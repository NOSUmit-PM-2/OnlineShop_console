using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop
{
    public class Catalog: IEnumerable
    {
        List<Product> listProducts = new List<Product>();
        int article;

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
                index--;
                if (index >= 0 && index < listProducts.Count)
                    return listProducts[index]; 
                throw new IndexOutOfRangeException();    
            }

            //set { ... }
        }

        public void Add(Product product)
        { 
            article++;
            listProducts.Add(product);
        }

        public Product[] getAll()
        {
            return listProducts.ToArray();
        }

        public IEnumerator GetEnumerator()
        {
            return new CatalogIEnumerator(listProducts);
        }
    }

    public class CatalogIEnumerator : IEnumerator
    {
        private List<Product> listProducts;
        private int index = -1;

        public CatalogIEnumerator(List<Product> listProducts)
        {
            this.listProducts = listProducts;
        }

        public object Current
        {
            get
            {
                return listProducts[index];
            }
        }

        public bool MoveNext()
        {
            index++;
            if (index >= listProducts.Count)
                return false;

            return true;
        }

        public void Reset()
        {
            throw new NotImplementedException();
        }
    }
}
