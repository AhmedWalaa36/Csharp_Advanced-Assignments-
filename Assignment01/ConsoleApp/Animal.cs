using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class Animal<T> where T : new()
    {
        public T CreateAnimal()
        {
            return new T();
        }
    }
}
