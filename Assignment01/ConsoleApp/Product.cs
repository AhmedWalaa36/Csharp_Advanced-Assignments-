using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class Product :IPrintable<Product> 
    {
        public void Print() 
        {
            Console.WriteLine("product");
        }
    }
}
