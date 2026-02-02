using System;
using System.Collections.Generic;

namespace containers
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==> USING LIST <===");

            List<string> numbers = new List<string>(); // using List<T> like vector in C++

            Console.Write("Enter numbers to iterate: ");
            int ctr = Convert.ToInt32(Console.ReadLine());

            for (int a = 0; a < ctr; a++)
            {
                Console.Write(a + 1 + ". Enter names: ");
                numbers.Add(Console.ReadLine());
            }

            Console.WriteLine("\nDisplaying names entered: ");

            foreach (string nums in numbers) // foreach loop to iterate through the list
            {
                Console.WriteLine(nums);
            }
            Console.WriteLine("Total names: " + numbers.Count);

            Console.ReadKey();
        }
    }
}