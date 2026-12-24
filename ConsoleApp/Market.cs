using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class Market <T> where T : IPrintable<T>
    {
        public void PrintValues(T sum)
        {
            sum.Print();
        }
    }
}
