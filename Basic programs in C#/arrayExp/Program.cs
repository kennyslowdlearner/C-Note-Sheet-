using System;

namespace ArrayExp
{
    class Program
    {
        static void Main()
        {
            string[] names;

            Console.WriteLine("ARRAY SAMPLES ONLY");
            Console.Write("Enter number of names: ");
            int numNames = Convert.ToInt32(Console.ReadLine());

            names = new string[numNames];

            for (int a = 0; a < names.Length; a++)
            {
                Console.Write($"Enter name no. {a+1}: ");
                names[a] = Console.ReadLine();
            }

            Console.WriteLine("\nPRINTING ENTER NAMES: ");

            foreach (string meow in names)
            {
                Console.WriteLine(meow);
            }

            Console.ReadKey();
        }
    }
               
}