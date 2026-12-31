using Microsoft.VisualBasic;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Reflection.Metadata;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1 - Student Grade Manager
            ////1. Create a Collection with these grades: 85, 92, 78, 95, 88, 70, 100, 65 
            //List<float> list = new List<float>() { 85, 92, 78, 95, 88, 70, 100, 65 };
            ////2. Print the collection, Count, first and last grade
            //Console.WriteLine(list.Count);
            //Console.WriteLine(list[list.Count - 1]); // or ---> list.Last()
            ////3. Sort the grades ascending, then print
            //list.Sort(); //ascending
            //foreach (float item in list)
            //{
            //    Console.Write($"{item}  ");
            //}
            //Console.WriteLine("");
            ////4. Get the first grade above 90 
            //Console.WriteLine(list.Find(a => a > 90));
            ////5. Get all grades below 75(failing grades)
            //List<float> grades = list.FindAll(a => a < 75);
            //Console.WriteLine(string.Join(" ", grades));
            ////6. Remove all failing grades (below 75)  
            //list.RemoveAll(a => a < 70);
            //foreach (float item in list)
            //{
            //    Console.Write($"{item}  ");
            //}
            //Console.WriteLine("");
            ////7. Check if any grade equals 100
            //Console.WriteLine(list.Contains(100));
            ////8. Create a List<string> where each grade becomes "Grade: X"
            //List<string> listString = list.Select(a => $"Grade:{a}").ToList();
            //foreach (string item in listString)
            //{
            //    Console.WriteLine($"{item}  ");
            //}
            //Console.WriteLine("");
            //foreach (float item in list)
            //{
            //    listString.Add($"Grade:{item}");
            //}
            //foreach (string item in listString)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Exercise 2 - Leaderboard

            ////1. Add: 500="Ahmed", 200="Sara", 800="Ali", 350="Mona" 
            //SortedDictionary<int, string> dict = new() { { 500, "Ahmed" }, { 200, "Sara" }, { 800, "Ali" }, { 350, "Mona" } };
            ////2. Print all entries (they should be sorted by score automatically)
            //foreach (var item in dict)
            //{
            //    Console.WriteLine(item);
            //}
            ////3. Access the first key and first value 
            //Console.WriteLine(dict.Keys.First());
            //Console.WriteLine(dict.Values.First());
            ////4. Check if score 500 exists 
            //Console.WriteLine(dict.ContainsKey(500));
            ////5. Safely get the player with score 999
            //dict.TryGetValue(999, out string player);
            //Console.WriteLine(player);
            ////6.Remove the player with score 200 and print the updated list
            //dict.Remove(200);
            //foreach (var item in dict)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Exercise 3 - Phone Book

            ////1.Create a Collection  with 4 contacts(name → phone number)
            //Dictionary<string,string> dict = new() { {"Ahmed","155"},{"Ali","011"},{"Mona","199"},{"tamer","144"} };
            ////2.Add a new contact using [] syntax (add or update) 
            //dict["sara"]="177";
            ////3. Try adding a duplicate using .Add() — catch the exception and print the error 
            //try
            //{
            //    dict.Add("Ahmed", "155");
            //}
            //catch (Exception ex)
            //{

            //    Console.WriteLine(ex.Message);
            //}
            ////4.Try adding a duplicate using .TryAdd() — print whether it succeeded
            // Console.WriteLine(dict.TryAdd("Ahmed", "155")); //false
            ////5. Search for a contact that doesn’t exist
            //Console.WriteLine(dict.Values.Contains("111"));
            //#endregion
            ////6. Get a contact with a fallback of "Not Found"
            //Console.WriteLine(dict.GetValueOrDefault("Ahmed","Not Found"));
            //// or 
            //if (dict.ContainsKey("ali"))
            //{
            //    Console.WriteLine(dict["ali"]);
            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}
            ////7. Print all Keys on one line, then all Values on another line
            //foreach (var item in dict)
            //{
            //    Console.Write($"{item.Key}  ");
            //}
            //Console.WriteLine();
            //foreach (var item in dict)
            //{
            //    Console.Write($"{item.Value}  ");
            //}
            #endregion

            #region Exercise 4 - Unique Email Validator

            ////1. Create a HashSet<string> with a case-insensitive comparer: new 
            ////   HashSet<string>(StringComparer.OrdinalIgnoreCase)
            //HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            ////2. Add these emails: "ahmed@test.com", "AHMED@test.com", "sara@test.com", 
            ////   "Sara@Test.Com"
            //set.Add("ahmed@test.com");
            //set.Add("AHMED@test.com");  //not added
            //set.Add("sara@test.com");
            //set.Add("Sara@Test.Com");  //not added
            ////3. Print Count — how many are actually stored? Explain why.
            //Console.WriteLine(set.Count); //because its ignored case sensetive
            ////4. Create two sets: Set A = {1,2,3,4,5} and Set B = {4,5,6,7,8}
            //HashSet<int> A = new HashSet<int>() {1,2,3,4,5};
            //HashSet<int> B = new HashSet<int>() { 4, 5, 6, 7, 8};
            ////5. Print the result of: UnionWith, IntersectWith, ExceptWith
            //A.UnionWith(B);
            //Console.WriteLine(string.Join(" ",A));
            //A.IntersectWith(B);
            //Console.WriteLine(string.Join(" ", A));
            //A.ExceptWith(B);
            //Console.WriteLine(string.Join(" ", A));
            //// or 
            //HashSet<int> union = new HashSet<int>(A);
            //union.UnionWith(B);
            //Console.WriteLine($"Union: {string.Join(", ", union)}");

            //HashSet<int> intersect = new HashSet<int>(A);
            //intersect.IntersectWith(B);
            //Console.WriteLine($"Intersection: {string.Join(", ", intersect)}");

            //HashSet<int> except = new HashSet<int>(A);
            //except.ExceptWith(B);
            //Console.WriteLine($"Except: {string.Join(", ", except)}");

            //6. Use IsSubsetOf to check if {1,2} is a subset of Set A
            //HashSet<int> C = new HashSet<int>() { 1,2 };
            //Console.WriteLine(C.IsSubsetOf(A));
            #endregion

            #region Exercise 5 - Print Queue Simulator

            ////1.Print the queue contents and Count
            //Queue<string> queue = new Queue<string>();
            //queue.Enqueue("Report.pdf");
            //queue.Enqueue("Invoice.pdf");
            //queue.Enqueue("Letter.docx");
            //queue.Enqueue("Resume.pdf");
            //queue.Enqueue("Photo.jpg");
            ////foreach (var item in queue)
            ////{
            ////    Console.WriteLine(item);
            ////}
            ////2.Use Peek to see which document will print next(without removing)
            //Console.WriteLine(queue.Peek()); //"Report.pdf"
            ////3. Process the queue: Dequeue each document and print "Printing: [name]" 
            //Console.WriteLine($"Printing: {queue.Dequeue()}");
            //Console.WriteLine($"Printing: {queue.Dequeue()}");
            //Console.WriteLine($"Printing: {queue.Dequeue()}");
            //Console.WriteLine($"Printing: {queue.Dequeue()}");
            //Console.WriteLine($"Printing: {queue.Dequeue()}");
            ////4. Try TryDequeue on the now-empty queue — what happens? 
            //Console.WriteLine(queue.TryDequeue(out string res));  //false
            #endregion

            #region Exercise 6 - Browser History (Undo)
            ////1. Push 5 URLs: "google.com", "github.com", "stackoverflow.com", "youtube.com","claude.ai"
            //Stack<string> stack = new Stack<string>();
            //stack.Push("google.com");
            //stack.Push("github.com");
            //stack.Push("stackoverflow.com");
            //stack.Push("youtube.com");
            //stack.Push("claude.ai");
            ////2. Use Peek to see the current page (top of stack)
            //Console.WriteLine(stack.Peek()); //"claude.ai"
            ////3. Press "back" 3 times using Pop — print each page you leave
            //Console.WriteLine(stack.Pop());
            //Console.WriteLine(stack.Pop());
            //Console.WriteLine(stack.Pop());

            ////4.Print the current page after going back
            //Console.WriteLine(stack.Peek());//"github.com"
            ////5.Try TryPop on an empty stack — what happens? 
            //Console.WriteLine(stack.Pop());
            //Console.WriteLine(stack.Pop());
            //Console.WriteLine(stack.TryPop(out string res)); //false
            #endregion
        }
    }
}
