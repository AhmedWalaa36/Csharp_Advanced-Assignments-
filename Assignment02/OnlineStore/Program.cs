using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;

namespace OnlineStore
{
    internal class Program
    {
        public static void PrintList(List<Product>product)
        {
            foreach (Product item in product)
            {
                Console.WriteLine($"{item.Name} - ${item.Price} - stock:{item.Stock}");
            }

        }
        static void Main(string[] args)
        {
            List<Product> catalog = new()
            {
                new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
                new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
                new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
                new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
                new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
                new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
                new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
                new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
                new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
                new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 },
            };

            #region Task 01 : Smart Product Search

            //List<Product> result = new List<Product>();

            //Console.WriteLine(" All Electronics products");
            //result =  Product.SearchProducts(catalog, Product => Product.Category == "Electronics");
            //PrintList(result);

            //Console.WriteLine(" Products cheaper than $50  ");
            //result = Product.SearchProducts(catalog, Product => Product.Price < 50);
            //PrintList(result);

            //Console.WriteLine(" Products that are in stock (Stock > 0)  ");
            //result = Product.SearchProducts(catalog, Product => Product.Stock > 0);
            //PrintList(result);

            //Console.WriteLine("  Clothing products under $100");
            //result = Product.SearchProducts(catalog, Product => Product.Category == "Clothing" && Product.Price < 100);
            //PrintList(result);
            #endregion

            #region Task 03 : Custom Report Generator

            //Console.WriteLine("Short Report");
            //Product.PrintReport(catalog, Product => Console.WriteLine($"{Product.Name} - ${Product.Price}"));

            //Console.WriteLine("Detailed Report");
            //Product.PrintReport(catalog, Product => Console.WriteLine($"[{Product.Category}]{Product.Name}|{Product.Price}$|{Product.Stock}"));
            #endregion

            #region 3.2. Transform Products  
            //List<string> newList = new();
            //Console.WriteLine("---summary list---");
            //newList = Product.TransformProducts(catalog, product => $"{product.Name} (${product.Price})");
            //foreach (string item in newList)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine("---price labels---");
            //newList = Product.TransformProducts(catalog, product =>  (product.Price > 100) ? $"{product.Name} : Expensive": $"{product.Name} :Affordable");
            //foreach (string item in newList)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 3.3. Filter Products 
            //List<Product> newList = Product.FilterProducts(catalog,product => product.Stock < 20);
            //foreach (Product item in newList)
            //{
            //    Console.WriteLine($"[LOW STOCK] {item.Name}: only {item.Stock} left!");
            //}
            #endregion
        }
    }
}
