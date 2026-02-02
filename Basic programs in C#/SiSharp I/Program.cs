using System;

namespace Testing
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("PRACTICE PROGRAMS ONLY");
            Console.Write("Enter a message: ");
            string word = Console.ReadLine();
            Console.Write("Enter times to iterate: ");
            double numIterate = double.Parse(Console.ReadLine());


            try
            {
                for (int a = 1; a <= numIterate; a++)
                {
                    Console.WriteLine(word);
                }
            }
            catch
            {
                Console.Write("Make sure everything is right.");
            }

        }
    }
}
