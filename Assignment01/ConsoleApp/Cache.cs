using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class Cache <T1,T2>
    {
       
        Dictionary<T1,T2> dictionary=new();
        DateTime expirationTime = DateTime.Now;
        public void Add(T1 key,T2 value)
        {
            dictionary[key]=value;
        }
        public T2 Get(T1 key)
        {
            return dictionary[key];
        }
        public void Remove(T1 key)
        {
            dictionary.Remove(key);
        }

        public bool Contains(T1 key) 
        {
            return (dictionary.ContainsKey(key));
        }

        public bool ExpirationTime(T1 key)
        {
            return (DateTime.Now > expirationTime);
        }

        public void SetExpireDate()
        {
             expirationTime = DateTime.Now.AddMinutes(10);
        }
    }
}
