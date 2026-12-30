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

            Container<int> intContainer = new Container<int>();
            intContainer.Add(55);
            int retrievedInt = intContainer.Get();
            Console.WriteLine(retrievedInt);

            #endregion
        }
    }
}
