using System;
using System.Reflection.Metadata;

namespace PracticeCsharp
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Welcome to the C# program! PROTOTYPE PURPOSES ONLY");
            Console.Write("\nEnter your name:");
            string name = Console.ReadLine();

            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter your current address: ");
            string address = Console.ReadLine();

            Console.Write("Input your phone number: ");
            double phoneNumber = Convert.ToInt32(Console.ReadLine());

            Console.Write("Kindly enter your official email address: ");
            string ema = Console.ReadLine();

            Console.WriteLine("\nPrinting your details: ");
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Age: " + age);
            Console.WriteLine("Current address: " + address);
            Console.WriteLine("Phone number: " + phoneNumber);

            Console.ReadKey();
        }
    }
}
