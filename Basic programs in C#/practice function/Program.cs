using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace functionWorld
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("==> FUNCTION PROTOTYPE IN C# <==");
            Console.WriteLine("Please select your choice: ");
            Console.WriteLine("1. Displaying a string and a number");
            Console.WriteLine("2. Displaying a random number"); ;
            Console.WriteLine("3. Using List format");
            Console.Write("Enter choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    basicDisplay();
                    break;
                case 2:
                    randomNumber();
                    break;
                case 3:
                    listFormat();
                    break;
                default:
                    Console.WriteLine("Please select choice above!");
                    break;
            }

            Console.ReadKey();
        }

        static void basicDisplay()
        {
            Console.WriteLine("\n Welcome to Displaying a string and a number Function");
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();
            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("---OUTPUT---");
            Console.WriteLine($"Hello {name}! You are already {age} years old. Nice!");

            Console.ReadKey();
        }

        static void randomNumber()
        {
            Console.WriteLine("\n Welcome to Displaying a random number Function!");
            Console.WriteLine("Generating a random number...");
            Random number = new Random();
            int randNum = number.Next(0, 200);

            Console.Write("Guess the number: ");
            int guess = Convert.ToInt32(Console.ReadLine());

            if (guess == randNum)
                Console.WriteLine("You got it right!");
            else if (guess > randNum)
                Console.WriteLine("Number is too huge.");
            else
                Console.WriteLine("Number is too low.");

            Console.WriteLine($"Right number: {randNum}");
        }

        static void listFormat()
        {
            Console.WriteLine("\nWelcome to List format Function!");
            Console.WriteLine("What do you want to input: strings or numbers?");
            string inputType = Console.ReadLine(); 
            string lInputType = inputType.ToLower();

            if (lInputType != "strings" && lInputType != "numbers")
            {
                Console.WriteLine("Please input either 'strings' or 'numbers'!");
                return;
            }

            try
            {
                if (lInputType == "strings")
                {
                    Console.WriteLine("How many strings to input: ");
                    int ctr = Convert.ToInt32(Console.ReadLine());

                    List<string> message = new List<string>();
                    string cmess;

                    for (int a = 0; a < ctr; a++)
                    {
                        Console.Write(a + 1 + ". Enter a string: ");
                        cmess = Console.ReadLine();
                        message.Add(cmess);
                    }

                    Console.WriteLine("Displaying entered strings: ");

                    foreach (string nctr in message)
                    {
                        Console.WriteLine(nctr);
                    }
                }
                else if (lInputType == "numbers")
                {
                    Console.WriteLine("How many numbers to input: ");
                    int ctr = Convert.ToInt32(Console.ReadLine());

                    List<int> number = new List<int>();
                    int nmess;

                    for (int a = 0; a < ctr; a++)
                    {
                        Console.Write(a + 1 + ". Enter a number: ");
                        nmess = Convert.ToInt32(Console.ReadLine());
                        number.Add(nmess);
                    }

                    Console.WriteLine("Displaying entered numbers: ");
                    foreach (int nctr in number)
                    {
                        Console.WriteLine(nctr);
                    }
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Make sure to input choices in plural form!");
            }
            
        }
    }
}