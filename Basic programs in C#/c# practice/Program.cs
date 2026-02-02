using System;
using System.Collections.Concurrent;
using System.ComponentModel.Design;
using System.Linq;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Enter name: ");
                var name = Console.ReadLine();
                Console.Write("Enter your age: ");
                var age = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine($"Your name is {name} and you are {age} years old.");
                Console.WriteLine(name.GetType());

                switch (age)
                {
                    case 19:

                        break;
                }
                
            }
            catch (Exception) 
            {
                Console.WriteLine("Sorry, not convertible!");
            }

            Console.ReadKey();
        }
    }
    
}