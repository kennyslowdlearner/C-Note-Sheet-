using System;

namespace pseudorandomsNumbers
{
    class Program
    {
        static void Main(string[] args)
        {
            Random rand = new Random();

            Console.WriteLine("Enter a number: ");
            int num = int.Parse(Console.ReadLine());
            double numb = rand.Next(1, 100);

            Console.WriteLine("Number: " + numb);

            if (num == numb)
                Console.WriteLine("You are right!");
           else if (num < numb)
                Console.WriteLine("Number too low!");
            else
                Console.WriteLine("Number too high!");

                Console.ReadKey();
        }
    }
}