using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class Box<T> where T : struct, INumber<T> ,IPrintable<T>
    {
        public T add(T num1, T num2)
        {
            return num1 + num2;
        }


    }
}   
