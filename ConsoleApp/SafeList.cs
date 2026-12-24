using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class SafeList<T>
    {
        List<T> list = new();

        public void AddToList(T item)
        {
            list.Add(item);
        }
        public T ReturnIndex(int index)
        {
            if (index < 0 || index >= list.Count)
            {
                return default;
            }

            return list[index];
        }
    }
}
