using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Security.Cryptography.X509Certificates;
using ADV01Task.Classes;
using ADV01Task.Generic_Class;
namespace ADV01Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //What is a generic class? Why use generics?

            // Answer: A generic class is a class that is defined with type parameters,
            // allowing it to operate on different data types while providing type safety.
            // Generics enable code reusability and reduce the need for multiple implementations
            // of the same functionality for different data types.

            #endregion
            #region Q2
            //Write a generic class Container<T> with Add and Get
            //methods.

            //Container<int> intContainer = new Container<int>();
            //intContainer.Add(55);
            //int retrievedInt = intContainer.Get();
            //Console.WriteLine(retrievedInt);

            #endregion
            #region Q3
            // What are multiple type parameters? Write Pair<TKey,TValue >
            // Answer: Multiple type parameters allow a generic class or method to accept more than one type argument.
            // This enables the creation of classes or methods that can work with multiple types simultaneously.
            //Pair<string, string> pair = new Pair<string, string>("Name", "Yassin");
            //Console.WriteLine($"Key: {pair.Key}, Value: {pair.Value}");
            #endregion
            #region Q4
            // What is a generic method? Write Swap<T> method.
            // Answer: A generic method is a method that is defined with type parameters,
            //// allowing it to operate on different data types while providing type safety.
            //int x =10 , y = 20;
            //Console.WriteLine($"Before Swap : {x}, {y}"); 
            //Swap<int>(ref x, ref y);
            //Console.WriteLine($"After Swap : {x}, {y}");    
            #endregion
            #region Q5
            //Write a generic method FindMax < T > that finds maximum value.
            //Console.WriteLine(FindMax<int>(10, 20));
            #endregion
            #region Q6
            // What is a generic interface? Write IRepository<T>.
            // Answer: A generic interface is an interface that is defined with type parameters.
            #endregion
            #region Q7
            //What is the 'struct' constraint? Write an example.
            // Answer: The 'struct' constraint is a generic type constraint that restricts the type parameter to value types (structs).

            #endregion
            #region Q8
            //What is the 'class' constraint? Write an example.
            // Answer: The 'class' constraint is a generic type constraint that restricts the type parameter to reference types (classes).
            #endregion
            #region Q9
            //What is the 'new()' constraint? Write an example.
            // Answer: The 'new()' constraint is a generic type constraint that restricts the type parameter
            // to types that have a public parameterless constructor.
            #endregion
            #region Q10
            //What is the interface constraint? Write an example
            // Answer: The interface constraint is a generic type constraint that restricts the type parameter
            // to types that implement a specific interface.

            //Printing<Student> printing = new Printing<Student>();
            //Student s = new Student() { 
            //    Name = "Yassin", 
            //    Age = 20
            //};

            //printing.Print(s);

            #endregion
            #region Q11
            //What is the base class constraint? Write an example.
            //// Answer: The base class constraint is a generic type constraint that restricts the type parameter.
            //Tst<Dog> tst = new Tst<Dog>();
            //Dog dog = new Dog();
            //tst.Display(dog);
            #endregion
            #region Q12
            //How do you apply multiple constraints? Write an example.
            // Answer: Multiple constraints can be applied to a generic type parameter by separating them with commas.

            #endregion
            #region Q13
            //What does the 'default' keyword do in generics?
            // Answer: The 'default' keyword in generics is used to obtain the default value of a type parameter.
            #endregion
            #region Q14
            //Q14: Write a SafeList<T> that returns default when the index is
            //invalid.
            //SafeList<int> list = new SafeList<int>();
            //list.Add(10);
            //Console.WriteLine(list.Get(0));  // 10
            //Console.WriteLine(list.Get(5));  // 0

            #endregion
            #region Q18
            //How do static members work in generic types?
            // Answer: Static members in generic types are shared among all instances of the same closed constructed type.
            //Generic_Class.Counter<int>.Count++;
            //Generic_Class.Counter<int>.Count++;
            //Generic_Class.Counter<string>.Count++;

            //Console.WriteLine(Generic_Class.Counter<int>.Count);     // 2
            //Console.WriteLine(Generic_Class.Counter<string>.Count);  // 1 

            //  انا مش فاهم يا هندسه الجزء ده بس دوست( CTRL + . ) جابلي الحل ده   
            #endregion
            #region Q19
            //How can you inherit from a generic class?
            // Answer: You can inherit from a generic class by specifying the type argument(s) when defining the derived class.
            #endregion
            #region Q20
            // Complete Exercise - Create a generic Cache<TKey,TValue > with Add, Get, Remove, Contains, and expiration support.
            Cache<string, string> cache = new Cache<string, string>();
            cache.Add("name", "Ali", 60);   
            Console.WriteLine(cache.Get("name"));       // Ali
            cache.Remove("name");
            Console.WriteLine(cache.Contains("name"));  // False
            #endregion
        }
        #region Q4 Method
        //Write Swap<T> method.
        //public static void Swap<T>(ref T x, ref T y)
        //{
        //    (x, y) = (y, x);

        //}


        #endregion
        #region Q5 Method
        //Write a generic method FindMax<T> that finds maximum value.
        //public static T FindMax<T>(T x, T y) where T : IComparable<T>
        //{
        //    return x.CompareTo(y) > 0 ? x : y;
        //}
        #endregion
    }
}
