using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore
{
    internal class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; } // "Electronics", "Clothing", "Food", "Books"
        public double Price { get; set; }
        public int Stock { get; set; }

        public static List<Product> SearchProducts(List<Product> product,Func<Product, bool> filter)
        {
            List<Product> finalList = new();
            foreach (Product item in product)
            {
                if (filter(item))
                {
                    finalList.Add(item);
                }
            }
            return finalList;
        }
        public static void PrintReport(List<Product> product, Action<Product> print)
        {
            foreach(Product item in product)
            {
                print(item);
            }
        }

        public static List<string> TransformProducts(List<Product> product , Func<Product,string> transform)
        {
            List<string> finalList = new();

            foreach (Product item in product)
            {
                finalList.Add(transform(item));
            }
            return finalList;
        }

        public static List<Product> FilterProducts(List<Product> product, Predicate<Product> filter)
        {
            List<Product> newList = new();
            foreach (Product item in product)
            {
                if (filter(item))
                {
                    newList.Add(item);
                }
            }
            return newList;
        }
    }
}
