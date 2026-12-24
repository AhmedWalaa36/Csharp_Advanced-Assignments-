using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class Person<T> where T : class
    {
        private T name;
        public void AddName(T value)
        {
           name =  value;
        }
    }
}
