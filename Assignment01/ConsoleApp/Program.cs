using System.Diagnostics;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;

namespace ConsoleApp
{
    internal class Program
    {

        static void Main(string[] args)
        {
            #region Q1 - Introduction to Generics
            // Q1: What is a generic class? Why use generics?
            // a class can take any type of data . beacause its gives us more usability

            #endregion

            #region Q2 - Generic Class
            // Q2: Write a generic class Container<T> with Add and Get methods.
            //Container<int> container = new();
            //container.Add(10);
            //Console.WriteLine(container.Get());
            #endregion

            #region Q3 - Multiple Type Parameters
            // Q3: What are multiple type parameters?
            //its a function can take multiple type parameters are generics
            // Write Pair<TKey, TValue>.
            //Container<int> container = new();
            //container.Pairs("ahmed", 15);
            #endregion

            #region Q4 - Generic Method
            // Q4: What is a generic method?
            // its a methos can take and return any type
            // Write Swap<T> method.
            //int var1=5, var2=2;
            //Container<int>container = new();
            //container.swap(ref var1, ref var2);
            //Console.WriteLine($"{var1},{var2}");
            #endregion

            #region Q5 - Generic Method - FindMax
            // Q5: Write a generic method FindMax<T> that finds maximum value.
            //List<int> list = new() { 1, 2, 3, 4, 5, 6 };
            //Container<int> container = new();
            //Console.WriteLine(container.FindMax(list));
            #endregion

            #region Q6 - Generic Interface
            // Q6: What is a generic interface?
            // it take a generic value that can applay interface to many data types 
            // Write IRepository<T>.
            #endregion

            #region Q7 - Struct Constraint
            // Q7: What is the 'struct' constraint?
            //its a constraints that T can represent any data type of value type (not nullable data types)
            // Write an example.
            //Box<int> box = new();
            //Box<string>box2= new();---> not correct
            //box.add(4, 5);

            #endregion

            #region Q8 - Class Constraint
            // Q8: What is the 'class' constraint?
            // its a constraints that T can represent any data type of ref type (nullable data types)
            // Write an example. 
            //Person<string> person = new();
            //Person<int> person2 = new(); ----> not correct
            //person.AddName("ali");
            #endregion

            #region Q9 - New Constraint
            // Q9: What is the 'new()' constraint?
            // its a prameterless constructor constraint the T type must have parameterless constructor
            // Write an example.
            //Animal<Dog> dog = new();
            //dog.CreateAnimal();
            #endregion

            #region Q10 - Interface Constraint
            // Q10: What is the interface constraint?
            // a T type must implement an interface to use any thing inside interface
            // Write an example.
            //Market<Product> market = new();
            //Product product = new();
            //product.Print();
            #endregion

            #region Q11 - Base Class Constraint
            // Q11: What is the base class constraint?
            // the T type must inherit from a specific class
            // Write an example.
            //Car<Vehicle> car = new();
            #endregion

            #region Q12 - Multiple Constraints
            // Q12: How do you apply multiple constraints?
            // by ordering them 1 primary constraints 2 secondary constraints 3  parameterless constructor constraints
            // Write an example.
            //internal class Car<T> where T : Vehicle, INumber<T>, new()
            //{
            //public Car() { }
            //}
            #endregion

            #region Q13 - Default Keyword
            // Q13: What does the 'default' keyword do in generics?
            //return default value for type T
            #endregion

            #region Q14 - SafeList
            // Q14: Write a SafeList<T> that returns default
            // when the index is invalid.
            //SafeList<int> SafeList = new();
            //SafeList.AddToList(10);
            //SafeList.AddToList(20);
            //SafeList.AddToList(30);
            //Console.WriteLine(SafeList.ReturnIndex(5)); //return 0 that is the default value of int
            #endregion

            #region Q15 - Covariance
            // Q15: What is covariance?
            //  allows assigning a generic type of a child to a generic type of its parent
            // Explain the 'out' keyword.
            //<out T> thats mean generic type can produce values (return)
            #endregion

            #region Q16 - Contravariance
            // Q16: What is contravariance?
            //  allows assigning a generic type of a parent to a generic type of its child
            // Explain the 'in' keyword.
            //<in T> can consume  values (receive)
            #endregion

            #region Q17 - Covariance vs Contravariance
            // Q17: What is the difference between covariance and contravariance?
            //covariance --> allows assigning a generic type of a child to a generic type of its parent
            //contravariance --> allows assigning a generic type of a parent to a generic type of its child
            #endregion

            #region Q18 - Static Members in Generic Types
            // Q18: How do static members work in generic types?
            // Each generic type has its own separate copy of static members
            #endregion

            #region Q19 - Generic Inheritance
            // Q19: How can you inherit from a generic class?
            //1 parent generic child not 
            //2 parent and child are generics
            //3 parent not generic and child generic
            #endregion

            #region Q20 - Generic Cache Exercise
            // Q20: Create a generic Cache<TKey, TValue> with:
            // Add, Get, Remove, Contains, and expiration support.
            //Cache<int ,string> dictionary = new();
            //dictionary.Add(1, "burger");
            //dictionary.Add(2, "beef");
            //dictionary.Add(3, "bread");
            //dictionary.SetExpireDate();
            //Console.WriteLine(dictionary.Get(1));
            //Console.WriteLine(dictionary.Get(2));
            //Console.WriteLine(dictionary.Get(3));
            //dictionary.Remove(1);
           
            //Console.WriteLine(dictionary.Get(2));
            //Console.WriteLine(dictionary.Get(3));
            //if (dictionary.Contains(2))
            //{
            //    Console.WriteLine("value exist");
            //}
            //else 
            //{
            //    Console.WriteLine("value not exist");
            //}
            
            // if (dictionary.ExpirationTime(3))
            //{
            //    Console.WriteLine("value expired");
            //}
            //else
            //{
            //    Console.WriteLine("value not expired");
            //}
           
            //Console.WriteLine(dictionary.Get(2));
            //Console.WriteLine(dictionary.Get(3));
            #endregion


        }
    }
}
