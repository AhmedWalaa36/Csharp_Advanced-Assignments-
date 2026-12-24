using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class Container <T> where T: INumber<T>
    {
        private T value;
        public T Get()
        {
            return value ;
        }
        public void Add(T item)
        {
           value = item ;   
        }
        public void swap(ref T var1, ref T var2)
        {
            T temp;
            temp = var1;
            var1 = var2;
            var2 = temp;
        }

        public void Pairs <T1, T2> (T1 name , T2 id)
        {
            Console.WriteLine($"{name}");
            Console.WriteLine($"{id}");
        }
        public T FindMax(List <T> list)
        {
            T max = list[0];
            foreach (T item in list)
            {
                if (item > max)
                {
                    max = item;
                }
            }
            return max;
        }
    }
}
